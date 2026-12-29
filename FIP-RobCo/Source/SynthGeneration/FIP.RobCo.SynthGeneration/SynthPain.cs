using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn_GeneTracker), "PainFactor", MethodType.Getter)]
public static class SynthPain
{
	private static void Postfix(Pawn ___pawn, ref float __result)
	{
		float num = (SynthRules.Has(___pawn, "RobCo_Gene_Courser") ? 0.75f : (SynthRules.Synthetic(___pawn) ? 0.25f : 0f));
		if (SynthRules.Has(___pawn, "RobCo_Gene_DreadfullyDistinct"))
		{
			num += 0.25f;
		}

		if (num > 0f)
		{
			__result *= Math.Max(0f, 1f - num);
		}
	}
}
