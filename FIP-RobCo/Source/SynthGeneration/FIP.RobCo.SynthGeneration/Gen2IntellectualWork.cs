using HarmonyLib;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn), "WorkTypeIsDisabled")]
public static class Gen2IntellectualWork
{
	private static void Postfix(Pawn __instance, WorkTypeDef w, ref bool __result)
	{
		if (SynthRules.Has(__instance, "RobCo_Gene_ArtificialIntelligence") && SynthRules.Intellectual(w))
		{
			__result = true;
		}
	}
}
