using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(CompAbilityEffect_Resurrect), "Valid")]
internal static class CompAbilityEffect_Resurrect_RobCoPlatinumPatch
{
	private static void Postfix(LocalTargetInfo target, bool throwMessages, ref bool __result)
	{
		if (__result && RobCoPlatinumRestorationUtility.RequiresPlatinumRestoration(target.Thing))
		{
			__result = false;
			if (throwMessages)
			{
				RobCoPlatinumRestorationUtility.RejectAlternativeResurrection(target.Thing);
			}
		}
	}
}
