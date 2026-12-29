using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ProgressionAgriculture;

[HarmonyPatch(typeof(DefGenerator), "GenerateImpliedDefs_PreResolve")]
public static class DefGenerator_GenerateImpliedDefs_PreResolve_Patch
{
	public static HashSet<ThingDef> sowableCrops = new HashSet<ThingDef>();
	public static HashSet<ThingDef> generatedBundles = new HashSet<ThingDef>();
	public static void Postfix(bool hotReload = false)
	{
		FIP.Progression.ProductionTree.UtilityRecipeUnlocks.Invalidate();
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.plant != null && x.plant.Sowable && x.plant.harvestedThingDef != null && ((!x.plant.IsTree && !x.HasModExtension<ExcludeFromAgriculture>()) || x.HasModExtension<IncludeToAgriculture>())).ToList())
		{
			if (sowableCrops.Contains(item))
			{
				continue;
			}

			if (ModsConfig.IsActive("kentington.saveourship2"))
			{
				PlantProperties plant = item.plant;
				if (plant != null && plant.sowResearchPrerequisites?.Any((ResearchProjectDef researchDef) => researchDef.defName == "ArchotechPlants") == true)
				{
					continue;
				}
			}

			sowableCrops.Add(item);
			ThingDef thingDef = GenerateSeedBundleDefForCrop(item, hotReload);
			if (thingDef == null)
			{
				continue;
			}

			generatedBundles.Add(thingDef);
			DefGenerator.AddImpliedDef(thingDef, hotReload);
			if (item.plant.harvestedThingDef != null)
			{
				RecipeDef recipeDef = GenerateRecipeDefForCrop(item, thingDef, doubleCost: false);
				if (recipeDef != null)
				{
					DefGenerator.AddImpliedDef(recipeDef, hotReload);
				}

				RecipeDef recipeDef2 = GenerateRecipeDefForCrop(item, thingDef, doubleCost: true);
				if (recipeDef2 != null)
				{
					DefGenerator.AddImpliedDef(recipeDef2, hotReload);
				}
			}
		}
	}

	private static RecipeDef GenerateRecipeDefForCrop(ThingDef cropDef, ThingDef seedBundleDef, bool doubleCost)
	{
		RecipeDef recipeDef = new RecipeDef();
		recipeDef.defName = "Make" + cropDef.defName + "SeedBundle";
		if (doubleCost)
		{
			recipeDef.defName += "DoubleCost";
		}

		recipeDef.label = "PA.RecipeLabelMakeSeedBundle".Translate(cropDef.label);
		recipeDef.description = "PA.RecipeDescriptionCraftSeedBundleFrom".Translate(cropDef.label, doubleCost ? 20 : 10, cropDef.plant.harvestedThingDef.label);
		recipeDef.jobString = "PA.RecipeJobStringPackingSeeds".Translate(cropDef.label);
		recipeDef.workAmount = 100f;
		recipeDef.workerClass = typeof(RecipeWorker_Seed);
		recipeDef.ingredients = new List<IngredientCount>
		{
			new IngredientCount
			{
				filter = new ThingFilter
				{
					thingDefs = new List<ThingDef>
					{
						cropDef.plant.harvestedThingDef
					}
				},
				count = 10f
			}
		};
		recipeDef.products = new List<ThingDefCountClass>
		{
			new ThingDefCountClass(seedBundleDef, 1)
		};
		recipeDef.recipeUsers = (doubleCost ? new List<ThingDef>
		{
			PA_DefOf.SeedPackingCraftingSpot
		}

		: new List<ThingDef>
		{
			PA_DefOf.SeedPackingBench
		}

		);
		recipeDef.ingredients = new List<IngredientCount>
		{
			new IngredientCount
			{
				filter = new ThingFilter
				{
					thingDefs = new List<ThingDef>
					{
						cropDef.plant.harvestedThingDef
					}
				},
				count = (doubleCost ? 20 : 10)
			}
		};
		return recipeDef;
	}

	private static ThingDef GenerateSeedBundleDefForCrop(ThingDef cropDef, bool hotReload)
	{
		return new ThingDef
		{
			defName = cropDef.defName + "_SeedBundle",
			label = "PA.SeedBundleLabelSeedBundle".Translate(cropDef.label),
			description = "PA.SeedBundleDescriptionBundleOfSeedsForCrop".Translate(cropDef.label),
			thingClass = typeof(ThingWithComps),
			graphicData = new GraphicData
			{
				texPath = "FIP-Progression/Progression_SeedBundle",
				graphicClass = typeof(Graphic_Single),
				shaderType = ShaderTypeDefOf.Cutout
			},
			thingCategories = new List<ThingCategoryDef>
			{
				PA_DefOf.SeedBundles
			},
			stackLimit = 1,
			tradeability = Tradeability.All,
			tradeTags = new List<string>
			{
				"Seeds"
			},
			selectable = true,
			thingSetMakerTags = new List<string>
			{
				"RewardStandardLowFreq"
			},
			descriptionHyperlinks = new List<DefHyperlink>
			{
				new DefHyperlink(cropDef)
			},
			useHitPoints = false,
			alwaysHaulable = true,
			category = ThingCategory.Item,
			altitudeLayer = AltitudeLayer.Item,
			tickerType = TickerType.Never,
			rotatable = false,
			pathCost = 14,
			drawGUIOverlay = true,
			statBases = new List<StatModifier>(4)
			{
				new StatModifier
				{
					stat = StatDefOf.MaxHitPoints,
					value = 100f
				},
				new StatModifier
				{
					stat = StatDefOf.MarketValue,
					value = 300f
				},
				new StatModifier
				{
					stat = StatDefOf.Mass,
					value = 0.02f
				},
				new StatModifier
				{
					stat = StatDefOf.SellPriceFactor,
					value = 0.04f
				}
			},
			techLevel = TechLevel.Neolithic,
			scatterableOnMapGen = false,
			resourceReadoutPriority = ResourceCountPriority.Middle,
			comps =
			{
				(CompProperties)new CompProperties_UnlockCrop
				{
					cropDef = cropDef
				},
				(CompProperties)new CompProperties_Forbiddable()
			}
		};
	}
}
