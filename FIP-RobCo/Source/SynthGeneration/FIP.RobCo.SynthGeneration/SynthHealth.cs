using HarmonyLib;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn), "HealthScale", MethodType.Getter)]
public static class SynthHealth
{
	private static void Postfix(Pawn __instance, ref float __result)
	{
		if (SynthRules.Synthetic(__instance))
		{
			__result *= (SynthRules.Has(__instance, "RobCo_Gene_Courser") ? 1.75f : 1.1f);
		}
	}
}
