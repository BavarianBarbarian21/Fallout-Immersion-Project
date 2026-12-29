using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Verse;

namespace FIP.RobCo;

internal static class RobCoDefSettingsApplier
{
	private static readonly string[] CivilWorkbenchRecipeDefNames = new string[9]
	{
		"ResurrectLightMech",
		"RobCo_Eyebot_Recipe",
		"RobCo_EyebotDuraframe_Recipe",
		"RobCo_Constructron_Recipe",
		"RobCo_Factotron_Recipe",
		"RobCo_Utilitron_Recipe",
		"RobCo_Collectron_Recipe",
		"RobCo_Protectron_Recipe",
		"RobCo_Liberator_Recipe"
	};
	private static readonly string[] MilitaryWorkbenchRecipeDefNames = new string[]
	{
		"ResurrectMediumMech",
		"ResurrectHeavyMech",
		"ResurrectUltraheavyMech",
		"RobCo_MisterFarmhand_Recipe",
		"RobCo_MisterHandy_Recipe",
		"RobCo_MisterGutsy_Recipe",
		"RobCo_MissNanny_Recipe",
		"RobCo_Assaultron_Recipe",
		"RobCo_Cyberdog_Recipe",
		"RobCo_Robobrain_Recipe",
		"RobCo_Gen1Synth_Recipe",
		"RobCo_SecuritronMkI_Recipe",
		"RobCo_SecuritronMkII_Recipe",
		"RobCo_Scurrybot_Recipe",
		"RobCo_RoboScorpion_Recipe",
		"RobCo_SentrybotSiegebreaker_Recipe",
		"RobCo_SentrybotPestcontrol_Recipe",
		"RobCo_SentrybotAnnihilator_Recipe",
		"RobCo_AssaultronDominator_Recipe"
	};
	private static readonly Dictionary<string, List<RecipeDef>> OriginalRecipesByThingDef = new Dictionary<string, List<RecipeDef>>();
	private static readonly Dictionary<RecipeDef, List<ThingDef>> OriginalMechRecipeUsers = new Dictionary<RecipeDef, List<ThingDef>>();
	private static readonly FieldInfo AllRecipesCache = typeof(ThingDef).GetField("allRecipesCached", BindingFlags.Instance | BindingFlags.NonPublic);
	private static readonly Dictionary<string, (bool isFighter, bool allowInMechClusters)> OriginalPawnKindFlagsByDefName = new Dictionary<string, (bool, bool)>();
	private static bool initialized;
	public static void Initialize()
	{
		if (initialized || DefDatabase<PawnKindDef>.AllDefsListForReading.Count == 0)
		{
			return;
		}

		CaptureRecipes("MechGestator");
		CaptureRecipes("LargeMechGestator");
		foreach (var recipe in DefDatabase<RecipeDef>.AllDefsListForReading)
		{
			if (recipe.modContentPack?.PackageId?.StartsWith("ludeon.", StringComparison.OrdinalIgnoreCase) == true && recipe.recipeUsers != null && recipe.products?.Any(p => p.thingDef.race?.IsMechanoid == true) == true)
				OriginalMechRecipeUsers[recipe] = recipe.recipeUsers.ToList();
		}

		foreach (PawnKindDef item in DefDatabase<PawnKindDef>.AllDefsListForReading)
		{
			if (item?.race != null && item.RaceProps.IsMechanoid && !item.defName.NullOrEmpty() && !item.defName.StartsWith("RobCo_"))
			{
				string text = item.modContentPack?.PackageId;
				if (text != null && text.StartsWith("ludeon.", StringComparison.OrdinalIgnoreCase))
				{
					OriginalPawnKindFlagsByDefName[item.defName] = (item.isFighter, item.allowInMechClusters);
				}
			}
		}

		initialized = true;
	}

	public static void Apply(bool removeVanillaMechanoids)
	{
		if (!initialized)
		{
			Initialize();
		}

		if (!initialized)
		{
			return;
		}

		ApplyRecipes("MechGestator", removeVanillaMechanoids ? CivilWorkbenchRecipeDefNames : null);
		ApplyRecipes("LargeMechGestator", removeVanillaMechanoids ? MilitaryWorkbenchRecipeDefNames : null);
		foreach (var pair in OriginalMechRecipeUsers)
			pair.Key.recipeUsers = removeVanillaMechanoids ? pair.Value.Where(b => b.defName != "MechGestator" && b.defName != "LargeMechGestator").ToList() : pair.Value.ToList();
		foreach (string bench in new[]
		{
			"MechGestator",
			"LargeMechGestator"
		}

		)
			AllRecipesCache?.SetValue(DefDatabase<ThingDef>.GetNamedSilentFail(bench), null);
		foreach (KeyValuePair<string, (bool, bool)> item in OriginalPawnKindFlagsByDefName)
		{
			item.Deconstruct(out var key, out var value);
			string defName = key;
			(bool, bool) tuple = value;
			PawnKindDef namedSilentFail = DefDatabase<PawnKindDef>.GetNamedSilentFail(defName);
			if (namedSilentFail != null)
			{
				if (removeVanillaMechanoids)
				{
					namedSilentFail.isFighter = false;
					namedSilentFail.allowInMechClusters = false;
					continue;
				}

				PawnKindDef pawnKindDef = namedSilentFail;
				value = tuple;
				(pawnKindDef.isFighter, namedSilentFail.allowInMechClusters) = value;
			}
		}
	}

	private static void CaptureRecipes(string thingDefName)
	{
		ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail(thingDefName);
		if (namedSilentFail?.recipes != null)
		{
			OriginalRecipesByThingDef[thingDefName] = namedSilentFail.recipes.ToList();
		}
	}

	private static void ApplyRecipes(string thingDefName, string[] recipeDefNames)
	{
		ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail(thingDefName);
		if (namedSilentFail == null || !OriginalRecipesByThingDef.TryGetValue(thingDefName, out var value))
		{
			return;
		}

		if (recipeDefNames == null)
		{
			namedSilentFail.recipes = value.ToList();
			AllRecipesCache?.SetValue(namedSilentFail, null);
			return;
		}

		List<RecipeDef> list = new List<RecipeDef>(recipeDefNames.Length);
		for (int i = 0; i < recipeDefNames.Length; i++)
		{
			RecipeDef namedSilentFail2 = DefDatabase<RecipeDef>.GetNamedSilentFail(recipeDefNames[i]);
			if (namedSilentFail2 != null)
			{
				list.Add(namedSilentFail2);
			}
		}

		namedSilentFail.recipes = list;
		AllRecipesCache?.SetValue(namedSilentFail, null);
	}
}
