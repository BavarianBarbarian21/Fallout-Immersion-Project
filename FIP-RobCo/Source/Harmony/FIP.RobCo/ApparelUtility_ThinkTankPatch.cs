using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(ApparelUtility), "HasPartsToWear")]
internal static class ApparelUtility_ThinkTankPatch
{
	private static void Postfix(Pawn p, ref bool __result)
	{
		if (__result && SyntheticPawnUtility.IsThinkTank(p))
		{
			__result = false;
		}
	}
}
