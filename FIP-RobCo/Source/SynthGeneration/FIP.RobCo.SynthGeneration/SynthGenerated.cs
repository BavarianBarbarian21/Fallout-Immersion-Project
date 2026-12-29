using HarmonyLib;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(PawnGenerator), "GenerateNewPawnInternal")]
public static class SynthGenerated
{
	private static void Postfix(Pawn __result)
	{
		SynthRules.NewPawn(__result);
	}
}
