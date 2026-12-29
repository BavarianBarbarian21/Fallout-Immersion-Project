using HarmonyLib;
using RimWorld;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(SkillRecord), "Learn")]
public static class Gen1NoLearning
{
	private static bool Prefix(SkillRecord __instance)
	{
		return !SynthRules.Gen1(__instance.Pawn);
	}
}
