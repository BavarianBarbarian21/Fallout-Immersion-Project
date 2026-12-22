using System;
using HarmonyLib;
using Verse;

namespace FIP.Progression.ProductionTree;

[HarmonyPatch(typeof(BackCompatibility), "BackCompatibleDefName")]
internal static class ConsolidatedResearchNames
{
	private static void Postfix(Type defType, ref string __result)
	{
		if (defType == typeof(ResearchProjectDef))
		{
			__result = ConsolidatedResearchSave.Alias(__result);
		}
	}
}
