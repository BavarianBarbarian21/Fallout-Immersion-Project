using HarmonyLib;
using Verse;

namespace FIP.WestTek
{
	internal static class BehemothWeaponBinding
	{
		internal static bool Bound(Pawn pawn, Thing weapon) => pawn?.def.defName == "WestTek_SuperMutantBehemoth" && weapon?.def.defName == "WestTek_BehemothFireHydrantClub";
	}

	[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.TryDropEquipment))]
	internal static class BehemothPreventDrop
	{
		private static bool Prefix(Pawn_EquipmentTracker __instance, ThingWithComps eq, ref ThingWithComps resultingEq, ref bool __result)
		{
			if (!BehemothWeaponBinding.Bound(__instance.pawn, eq))
				return true;
			resultingEq = null;
			__result = false;
			return false;
		}
	}

	[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.TryTransferEquipmentToContainer))]
	internal static class BehemothPreventTransfer
	{
		private static bool Prefix(Pawn_EquipmentTracker __instance, ThingWithComps eq, ref bool __result)
		{
			if (!BehemothWeaponBinding.Bound(__instance.pawn, eq))
				return true;
			__result = false;
			return false;
		}
	}

	[HarmonyPatch(typeof(Pawn_EquipmentTracker), nameof(Pawn_EquipmentTracker.Remove))]
	internal static class BehemothPreventRemoval
	{
		private static bool Prefix(Pawn_EquipmentTracker __instance, ThingWithComps eq) => __instance.pawn.Dead || !BehemothWeaponBinding.Bound(__instance.pawn, eq);
	}

	[HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill))]
	internal static class BehemothDestroyDeadWeapon
	{
		private static void Postfix(Pawn __instance)
		{
			var weapon = __instance.equipment?.Primary;
			if (__instance.Dead && BehemothWeaponBinding.Bound(__instance, weapon))
				__instance.equipment.DestroyEquipment(weapon);
		}
	}
}
