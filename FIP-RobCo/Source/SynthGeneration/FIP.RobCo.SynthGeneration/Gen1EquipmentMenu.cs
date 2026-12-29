using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(FloatMenuOptionProvider), "SelectedPawnValid")]
public static class Gen1EquipmentMenu
{
	private static void Postfix(FloatMenuOptionProvider __instance, Pawn pawn, ref bool __result)
	{
		if (!__result && SynthRules.Gen1(pawn) && (__instance is FloatMenuOptionProvider_Equip || __instance is FloatMenuOptionProvider_Wear) && !pawn.Dead && !pawn.Downed)
		{
			__result = true;
		}
	}
}
