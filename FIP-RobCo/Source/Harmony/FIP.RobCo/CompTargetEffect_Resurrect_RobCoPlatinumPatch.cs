using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(CompTargetEffect_Resurrect), "DoEffectOn")]
internal static class CompTargetEffect_Resurrect_RobCoPlatinumPatch
{
	private static bool Prefix(Thing target)
	{
		if (!RobCoPlatinumRestorationUtility.RequiresPlatinumRestoration(target))
		{
			return true;
		}
		RobCoPlatinumRestorationUtility.RejectAlternativeResurrection(target);
		return false;
	}
}
