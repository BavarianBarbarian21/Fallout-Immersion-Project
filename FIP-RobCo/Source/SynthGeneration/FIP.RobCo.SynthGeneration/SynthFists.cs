using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn_MeleeVerbs), "GetUpdatedAvailableVerbsList")]
public static class SynthFists
{
	[HarmonyPriority(0)]
	private static void Postfix(Pawn ___pawn, List<VerbEntry> __result)
	{
		if (SynthRules.Synthetic(___pawn))
		{
			__result.RemoveAll((VerbEntry v) => (v.verb.DirectOwner is Pawn || v.verb.HediffCompSource != null) && v.verb.tool != null && v.verb.tool.linkedBodyPartsGroup?.defName != "LeftHand" && v.verb.tool.linkedBodyPartsGroup?.defName != "RightHand");
		}
	}
}
