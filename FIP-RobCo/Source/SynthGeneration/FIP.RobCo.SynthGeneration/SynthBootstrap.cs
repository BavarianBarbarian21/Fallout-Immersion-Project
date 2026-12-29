using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[StaticConstructorOnStartup]
public static class SynthBootstrap
{
	static SynthBootstrap()
	{
		Harmony harmony = new Harmony("FIP.RobCo.Gen1SynthGeneration");
		harmony.PatchAll(typeof(SynthBootstrap).Assembly);
		MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("FIP.RobCo.Gene_WestTekSynthComponents"), "Tick");
		if (methodInfo != null)
		{
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(SynthBootstrap), "StopLegacyDecay"));
		}

		MethodInfo methodInfo2 = AccessTools.Method(AccessTools.TypeByName("FIP.RobCo.Bill_RestoreCourser"), "CreateProducts");
		if (methodInfo2 != null)
		{
			harmony.Patch(methodInfo2, null, new HarmonyMethod(typeof(SynthBootstrap), "RestoredCourser"));
		}

		ThingDef named = DefDatabase<ThingDef>.GetNamed("RobCo_Gen1Synth");
		named.race.mechEnabledWorkTypes = DefDatabase<WorkTypeDef>.AllDefs.Where((WorkTypeDef w) => !SynthRules.Intellectual(w)).ToList();
		named.race.mechFixedSkillLevel = 10;
		BackstoryDef factory = DefDatabase<BackstoryDef>.GetNamed("RobCo_FactorySettings");
		factory.spawnCategories = (
			from category in factory.spawnCategories.Concat(DefDatabase<BackstoryDef>.AllDefs.Where((BackstoryDef b) => b != factory && b.slot == BackstorySlot.Childhood && b.shuffleable).SelectMany((BackstoryDef b) => b.spawnCategories ?? new List<string>()))
			where category != "Child"
			select category).Distinct().ToList();
		MethodInfo methodInfo3 = AccessTools.Method(AccessTools.TypeByName("FIP.RobCo.RobCoDefSettingsApplier"), "Apply");
		if (methodInfo3 != null)
		{
			harmony.Patch(methodInfo3, null, new HarmonyMethod(typeof(SynthBootstrap), "EnsureRecipes"));
		}

		EnsureRecipes();
	}

	public static void EnsureRecipes()
	{
		string[] array = new string[2]
		{
			"LargeMechGestator",
			"RobCo_UndergroundMechanicLair"
		};
		foreach (string defName in array)
		{
			ThingDef bench = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
			if (bench == null)
			{
				continue;
			}

			ThingDef thingDef = bench;
			if (thingDef.recipes == null)
			{
				thingDef.recipes = new List<RecipeDef>();
			}

			foreach (RecipeDef item in DefDatabase<RecipeDef>.AllDefs.Where((RecipeDef r) => r.defName.StartsWith("RobCo_FabricateGen") && !bench.AllRecipes.Contains(r)))
			{
				bench.recipes.Add(item);
			}

			AccessTools.Field(typeof(ThingDef), "allRecipesCached")?.SetValue(bench, null);
		}
	}

	public static bool StopLegacyDecay()
	{
		return false;
	}

	public static void RestoredCourser(Thing __result)
	{
		if (__result is Pawn p)
		{
			SynthRules.ReconditionCourser(p);
		}
	}
}
