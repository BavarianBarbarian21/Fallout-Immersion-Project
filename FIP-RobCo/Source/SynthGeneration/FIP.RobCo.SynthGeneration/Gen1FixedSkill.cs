using HarmonyLib;
using RimWorld;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(SkillRecord), "GetLevel")]
public static class Gen1FixedSkill
{
	private static bool Prefix(SkillRecord __instance, ref int __result)
	{
		if (!SynthRules.Gen1(__instance.Pawn))
		{
			return true;
		}

		__result = __instance.Pawn.RaceProps.mechFixedSkillLevel;
		return false;
	}
}
