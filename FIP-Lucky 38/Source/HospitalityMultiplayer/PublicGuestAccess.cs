using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;
using RimworldMultiplayer.Api;

namespace FIP.Lucky38;

[StaticConstructorOnStartup]
public static class PublicGuestAccess
{
    private static readonly string[] Businesses =
        { "Hospitality", "HospitalityCasino", "HospitalitySpa", "VendingMachines", "Gastronomy", "CashRegister", "Storefront" };

    static PublicGuestAccess() => new Harmony("FIP.Lucky38.PublicGuests").Patch(
        AccessTools.Method(typeof(FactionUtility), nameof(FactionUtility.IsPoliticallyProper)),
        postfix: new HarmonyMethod(typeof(PublicGuestAccess), nameof(Allow)));

    private static void Allow(Thing thing, Pawn pawn, ref bool __result)
    {
        if (__result || !Multiplayer.InSession || thing is not Building building || pawn == null
            || !pawn.Spawned || pawn.Map != thing.Map || pawn.IsPrisoner || pawn.IsSlave
            || pawn.Faction?.IsPlayer != false || pawn.HostFaction?.IsPlayer != true || thing.Faction?.IsPlayer != true
            || pawn.GetLord()?.LordJob is not Hospitality.LordJob_VisitColony) return;
        __result = !pawn.HostFaction.HostileTo(thing.Faction) && !pawn.Faction.HostileTo(thing.Faction)
            && (Businesses.Contains(building.GetType().Assembly.GetName().Name)
                || building.AllComps.Any(c => Businesses.Contains(c.GetType().Assembly.GetName().Name)));
    }
}
