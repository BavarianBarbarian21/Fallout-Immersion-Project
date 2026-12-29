using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.PrewarRelics;

[StaticConstructorOnStartup]
public static class PrewarRelicsBootstrap
{
	static PrewarRelicsBootstrap() => LongEventHandler.ExecuteWhenFinished(() => LongEventHandler.ExecuteWhenFinished(() => LongEventHandler.ExecuteWhenFinished(Configure)));
	public static List<ThingDef> StonecuttingStations()
	{
		var stations = new HashSet<ThingDef>();
		foreach (var recipe in DefDatabase<RecipeDef>.AllDefs)
		{
			bool blocks = recipe.specialProducts?.Contains(SpecialProductType.StoneBlocks) == true || (recipe.ingredients.Any(i => i.filter.AllowedThingDefs.Any(d => d.thingCategories?.Contains(ThingCategoryDefOf.StoneChunks) == true)) && recipe.products.Any(p => p.thingDef.thingCategories?.Contains(ThingCategoryDefOf.StoneBlocks) == true));
			if (blocks && recipe.recipeUsers != null)
				foreach (var station in recipe.recipeUsers)
					if (typeof(Building_WorkTable).IsAssignableFrom(station.thingClass))
						stations.Add(station);
		}

		foreach (var station in DefDatabase<ThingDef>.AllDefs.Where(d => typeof(Building_WorkTable).IsAssignableFrom(d.thingClass)))
			if (station.recipes?.Any(r => r.specialProducts?.Contains(SpecialProductType.StoneBlocks) == true) == true)
				stations.Add(station);
		return stations.OrderBy(d => d.defName).ToList();
	}

	public static void Configure()
	{
		var recipe = DefDatabase<RecipeDef>.GetNamed("FIP_SearchPileOfRubble");
		recipe.recipeUsers = StonecuttingStations();
		foreach (var station in recipe.recipeUsers)
			AccessTools.Field(typeof(ThingDef), "allRecipesCached")?.SetValue(station, null);
		var granite = DefDatabase<ThingDef>.GetNamed("Granite");
		PrewarRelicsDefOf.FIP_RubbleBlock.building.mineableDropChance = Math.Min(1f, 2f * granite.building.mineableDropChance);
		var smooth = DefDatabase<ThingDef>.GetNamed("FIP_SmoothedRubble");
		smooth.building.mineableDropChance = Math.Min(1f, 2f * (granite.building.smoothedThing ?? granite).building.mineableDropChance);
		Log.Message("[FIP Rubble] Search: 6% snow globe, 15% bobblehead, no ordinary empty result. Stonecutters: " + string.Join(", ", recipe.recipeUsers.Select(d => d.defName)) + ". Rock drop chance: " + PrewarRelicsDefOf.FIP_RubbleBlock.building.mineableDropChance);
	}
}
