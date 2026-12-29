using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ProgressionAgriculture;

[HarmonyPatch(typeof(ThingSetMaker), "Generate", new Type[] { typeof(ThingSetMakerParams) })]
public static class ThingSetMaker_Generate_Patch
{
	public static void Postfix(ThingSetMakerParams parms, ref List<Thing> __result)
	{
		if (SymbolResolver_LootScatter_Resolve_Patch.isLootGenerationGoingOn)
		{
			SymbolResolver_LootScatter_Resolve_Patch.isLootGenerationGoingOn = false;
			if (__result == null || DefGenerator_GenerateImpliedDefs_PreResolve_Patch.generatedBundles.Count == 0)
				return;
			int num = Rand.RangeInclusive(1, 3);
			for (int i = 0; i < num; i++)
			{
				ThingDef def = DefGenerator_GenerateImpliedDefs_PreResolve_Patch.generatedBundles.RandomElement();
				__result.Add(ThingMaker.MakeThing(def));
			}
		}
	}
}
