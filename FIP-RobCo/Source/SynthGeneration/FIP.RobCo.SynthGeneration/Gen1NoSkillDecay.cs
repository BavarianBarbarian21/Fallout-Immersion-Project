using HarmonyLib;
using RimWorld;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(SkillRecord), "Interval")]
public static class Gen1NoSkillDecay
{
	private static bool Prefix(SkillRecord __instance)
	{
		return !SynthRules.Gen1(__instance.Pawn);
	}
}
