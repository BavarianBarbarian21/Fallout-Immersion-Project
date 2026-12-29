using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(CompAbilityEffect_ResurrectMech), "CanApplyOn")]
internal static class CompAbilityEffect_ResurrectMech_RobCoPrototypePatch
{
	private static void Postfix(LocalTargetInfo target, ref bool __result)
	{
		if (__result && RobCoPlatinumRestorationUtility.IsUniquePrototypeMechCorpse(target.Thing))
		{
			__result = false;
		}
	}
}
