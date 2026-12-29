using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Lucky38;

[StaticConstructorOnStartup]
public static class HospitalityPayments
{
    private static readonly ThingDef Caps = DefDatabase<ThingDef>.GetNamed("FCP_Currency_Caps");
    private static readonly FieldInfo SilverField = AccessTools.Field(typeof(ThingDefOf), nameof(ThingDefOf.Silver));
    private static readonly FieldInfo CapsField = AccessTools.Field(typeof(HospitalityPayments), nameof(Caps));
    private static readonly MethodInfo Formatter = AccessTools.Method(typeof(HospitalityPayments), nameof(Money));
    private static readonly string[] Assemblies = { "Hospitality", "HospitalityCasino", "HospitalitySpa",
        "VendingMachines", "Gastronomy", "CashRegister", "Storefront" };
    private static readonly Dictionary<string, string> Texts = new()
    {
        ["AlertCantClaimBedDesc"] = "Lucky38_CapsCantClaimBed",
        ["AlertHasNoFoodDesc"] = "Lucky38_CapsNoFood",
        ["SilverMultiplier"] = "Lucky38_CapsMultiplier",
        ["SilverMultiplierDesc"] = "Lucky38_CapsMultiplierDesc",
        ["GuestBoughtItem"] = "Lucky38_CapsGuestBoughtItem"
    };

    static HospitalityPayments() => LongEventHandler.ExecuteWhenFinished(Install);

    private static void Install()
    {
        var harmony = new Harmony("FIP.Lucky38.Payments");
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var method in AppDomain.CurrentDomain.GetAssemblies().Where(a => Assemblies.Contains(a.GetName().Name))
            .SelectMany(a => a.GetTypes()).SelectMany(t => t.GetMembers(flags).OfType<MethodBase>())
            .Where(m => !m.ContainsGenericParameters && m.GetMethodBody() != null))
        {
            if (PatchProcessor.GetOriginalInstructions(method).Any(i => Replacement(method, i) != null))
                harmony.Patch(method, transpiler: new HarmonyMethod(typeof(HospitalityPayments), nameof(Rewrite)));
        }
        Patch("HospitalityCasino.VendingMachineJobHelper", "InsertCoin", nameof(CanPay));
        Patch("HospitalityCasino.VendingMachineJobHelper", "GiveRewardToPawn", nameof(PayWinnings));
        Patch("Storefront.Selling.Toils_Selling", "SellThing", nameof(Affordable));
        void Patch(string type, string name, string hook)
        {
            var found = AccessTools.TypeByName(type);
            var target = found == null ? null : AccessTools.DeclaredMethod(found, name);
            if (target != null) harmony.Patch(target, prefix: new HarmonyMethod(typeof(HospitalityPayments), hook));
        }
    }

    private static object Replacement(MethodBase owner, CodeInstruction i)
    {
        if (i.LoadsField(SilverField)) return CapsField;
        if (i.opcode == OpCodes.Ldstr && i.operand is string text && Texts.TryGetValue(text, out var key)) return key;
        if (i.operand is MethodInfo m && m.DeclaringType == typeof(GenText) && m.Name == "ToStringMoney") return Formatter;
        if (owner.DeclaringType.FullName == "Storefront.Selling.Toils_Selling" && owner.Name == "SellThing"
            && i.operand is MethodInfo transfer && transfer.Name == "TryTransferToContainer"
            && typeof(ThingOwner).IsAssignableFrom(transfer.DeclaringType) && transfer.GetParameters().Length == 4)
            return AccessTools.Method(typeof(HospitalityPayments), nameof(Transfer));
        return null;
    }

    private static IEnumerable<CodeInstruction> Rewrite(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        foreach (var original in instructions)
        {
            var instruction = new CodeInstruction(original);
            var replacement = Replacement(__originalMethod, instruction);
            if (replacement != null)
            {
                instruction.operand = replacement;
                if (replacement is MethodInfo) instruction.opcode = OpCodes.Call;
            }
            yield return instruction;
        }
    }

    private static string Money(float value, string format = null) => "Lucky38_CapsMoneyFormat".Translate(
        value.ToString(format ?? (value >= 10 || value == 0 ? "F0" : "F2")));

    // RimWorld 1.7 can return zero after a successful transfer merged into an existing stack.
    private static int Transfer(ThingOwner from, Thing item, ThingOwner to, int count, bool merge)
    {
        int before = to.TotalStackCountOfDef(item.def);
        from.TryTransferToContainer(item, to, count, merge);
        return to.TotalStackCountOfDef(item.def) - before;
    }

    private static bool Affordable(Pawn salesperson, Pawn customer, Thing item)
    {
        var price = AccessTools.Method(AccessTools.TypeByName("Storefront.Utilities.StorefrontUtility"), "GetPurchasingCost");
        return (int)Math.Ceiling((float)price.Invoke(null, new object[] { item, customer, salesperson }) * customer.CurJob.count)
            <= (customer.inventory.innerContainer.FirstOrDefault(t => t.def == Caps)?.stackCount ?? 0);
    }
    private static bool CanPay(Pawn pawn, Thing vendingMachineParent, ref bool __result)
    {
        if (pawn.Faction == vendingMachineParent.Faction) return true;
        var comp = ((ThingWithComps)vendingMachineParent).AllComps.First(c => c.GetType().FullName == "HospitalityCasino.CompVendingMachine");
        float price = (float)AccessTools.Method(comp.GetType(), "GetSingleItemPrice").Invoke(comp, new object[] { null });
        __result = false;
        return price <= (pawn.inventory.innerContainer.FirstOrDefault(t => t.def == Caps)?.stackCount ?? 0);
    }

    // Pay existing Bottlecaps from the till, then the original home/storage reserves.
    private static bool PayWinnings(Pawn pawn, int amount, IThingHolder vendingMachine)
    {
        var bank = vendingMachine.GetDirectlyHeldThings();
        var recipient = pawn.inventory.innerContainer;
        var map = pawn.Map;
        var reserves = map.listerThings.ThingsOfDef(Caps).Where(t => !t.Position.Fogged(map)
            && (map.areaManager.Home[t.Position] || t.IsInAnyStorage())).ToList();
        foreach (var t in bank.Where(t => t.def == Caps).ToList().Concat(reserves))
        {
            if (amount <= 0) break;
            int count = Math.Min(amount, t.stackCount);
            int paid;
            if (t.holdingOwner == bank)
            {
                paid = Transfer(bank, t, recipient, count, true);
                if (paid > 0) AccessTools.Method(vendingMachine.GetType(), "Payout").Invoke(vendingMachine, new object[] { paid });
            }
            else
            {
                var cash = t.SplitOff(count);
                paid = recipient.TryAdd(cash) ? count : 0;
                if (paid == 0) GenPlace.TryPlaceThing(cash, pawn.Position, map, ThingPlaceMode.Near);
            }
            amount -= paid;
        }
        return false;
    }
}
