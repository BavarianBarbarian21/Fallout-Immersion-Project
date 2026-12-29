using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using ProgressionAgriculture;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

internal static class CropUseAudit
{
	private static string Row(params object[] cells)
	{
		return string.Join("\t", cells.Select((object x) => (x?.ToString() ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ')));
	}

	internal static void Export()
	{
		List<string> list = new List<string>
		{
			"Recipe\tRecipeLabel\tSource\tIngredientIndex\tInput\tInputLabel\tMatch\tAlternatives\tStations"
		};
		List<string> list2 = new List<string>
		{
			"Recipe\tOutput\tOutputLabel\tCount"
		};
		List<string> list3 = new List<string>
		{
			"DefName\tLabel\tSource\tDescription\tIsPlant\tIsStuff\tIsDrug\tIsMedicine\tCategories\tComps\tStats\tPlantMechanics"
		};
		List<ThingDef> list4 = DefDatabase<ThingDef>.AllDefs.ToList();
		Dictionary<RecipeDef, List<string>> dictionary = new Dictionary<RecipeDef, List<string>>();
		foreach (ThingDef item in list4.Where((ThingDef x) => x.category == ThingCategory.Building && x.BuildableByPlayer && !(x.building?.neverBuildable ?? false)))
		{
			IEnumerable<RecipeDef> allRecipes = item.AllRecipes;
			foreach (RecipeDef item2 in allRecipes ?? Enumerable.Empty<RecipeDef>())
			{
				if (!dictionary.ContainsKey(item2))
				{
					dictionary[item2] = new List<string>();
				}

				dictionary[item2].Add(item.defName + " (" + item.label + ")");
			}
		}

		foreach (RecipeDef recipe in DefDatabase<RecipeDef>.AllDefs)
		{
			if (recipe.ProducedThingDef?.GetCompProperties<CompProperties_UnlockCrop>() != null)
			{
				continue;
			}

			dictionary.TryGetValue(recipe, out var value);
			int num = 0;
			foreach (IngredientCount item3 in recipe.ingredients ?? new List<IngredientCount>())
			{
				IEnumerable<ThingDef> enumerable = AccessTools.Field(typeof(ThingFilter), "thingDefs")?.GetValue(item3.filter) as IEnumerable<ThingDef>;
				HashSet<ThingDef> hashSet = new HashSet<ThingDef>(enumerable ?? Enumerable.Empty<ThingDef>());
				List<ThingDef> list5 = item3.filter.AllowedThingDefs.Where((ThingDef x) => recipe.fixedIngredientFilter == null || recipe.fixedIngredientFilter.Allows(x)).ToList();
				foreach (ThingDef item4 in list5)
				{
					list.Add(Row(recipe.defName, recipe.label, recipe.modContentPack?.PackageId, num, item4.defName, item4.label, (list5.Count == 1) ? "Exact" : (hashSet.Contains(item4) ? "Named alternative" : "Generic category"), list5.Count, string.Join("; ", value ?? new List<string>())));
				}

				num++;
			}

			foreach (ThingDefCountClass item5 in recipe.products ?? new List<ThingDefCountClass>())
			{
				list2.Add(Row(recipe.defName, item5.thingDef.defName, item5.thingDef.label, item5.count));
			}
		}

		foreach (ThingDef thing in list4)
		{
			string text = ((thing.plant == null) ? "" : string.Join("; ", from f in thing.plant.GetType().GetFields()
				where f.FieldType.IsPrimitive || f.FieldType.IsEnum
				select f.Name + "=" + f.GetValue(thing.plant)));
			list3.Add(Row(thing.defName, thing.label, thing.modContentPack?.PackageId, thing.description, thing.plant != null, thing.IsStuff, thing.IsDrug, thing.IsMedicine, string.Join(";", thing.thingCategories?.Select((ThingCategoryDef x) => x.defName) ?? Enumerable.Empty<string>()), string.Join(";", thing.comps?.Select((CompProperties x) => x.compClass?.FullName) ?? Enumerable.Empty<string>()), string.Join(";", thing.statBases?.Select((StatModifier x) => x.stat.defName + "=" + x.value) ?? Enumerable.Empty<string>()), text));
		}

		List<string> list6 = new List<string>
		{
			"Product\tProductLabel\tSource\tInput\tInputLabel\tCount"
		};
		foreach (ThingDef item6 in list4)
		{
			foreach (ThingDefCountClass item7 in item6.costList ?? new List<ThingDefCountClass>())
			{
				list6.Add(Row(item6.defName, item6.label, item6.modContentPack?.PackageId, item7.thingDef.defName, item7.thingDef.label, item7.count));
			}
		}

		string auditFolder = FIPTechTreeMod.AuditFolder;
		File.WriteAllLines(Path.Combine(auditFolder, "CropRecipeInputs.tsv"), list);
		File.WriteAllLines(Path.Combine(auditFolder, "CropRecipeOutputs.tsv"), list2);
		File.WriteAllLines(Path.Combine(auditFolder, "CropThingTraits.tsv"), list3);
		File.WriteAllLines(Path.Combine(auditFolder, "CropConstructionInputs.tsv"), list6);
		Log.Message("[FIP Crop Uses] Exported resolved ingredient filters, production chains and plant mechanics.");
	}
}
