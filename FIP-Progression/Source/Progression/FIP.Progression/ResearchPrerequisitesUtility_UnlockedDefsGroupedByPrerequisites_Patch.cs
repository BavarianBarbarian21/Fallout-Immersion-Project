using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression;

[HarmonyPatch(typeof(ResearchPrerequisitesUtility), "UnlockedDefsGroupedByPrerequisites")]
public static class ResearchPrerequisitesUtility_UnlockedDefsGroupedByPrerequisites_Patch
{
	public static void Postfix(ref List<Pair<ResearchPrerequisitesUtility.UnlockedHeader, List<Def>>> __result)
	{
		if (MainTabWindow_FIPProgression.SuppressUnlockedWithGroups && __result != null)
		{
			__result = __result.Where((Pair<ResearchPrerequisitesUtility.UnlockedHeader, List<Def>> group) => group.First.unlockedBy.NullOrEmpty()).ToList();
		}
	}
}
