using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProgressionAgriculture;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

internal static class CropProgression
{
	private sealed class Family
	{
		internal string Label;
		internal string Parent;
		internal TechLevel Age;
		internal readonly List<ThingDef> Plants = new List<ThingDef>();
	}

	private static readonly Dictionary<string, Family> Families = new Dictionary<string, Family>();
	private static readonly Dictionary<string, string> Assigned = new Dictionary<string, string>();
	private static readonly Dictionary<string, string> Before = new Dictionary<string, string>();
	private static readonly Dictionary<string, string> Changes = new Dictionary<string, string>();
	private const string Catalogue = "\nNeolithic|Wasteland Field Crops|FCP_Research_Basic_Agriculture|FCP_Plant_Tato Plant_Rice Plant_Potato Plant_Corn VCE_Tomato\nNeolithic|Pasture and Fibre Crops|VFET_Cultivation|Plant_Haygrass Plant_Cotton Plant_Fibercorn VCE_Grass VCE_TallGrass\nNeolithic|Tribal Herb Gardens|VFET_Medicine|Plant_Healroot Plant_Tinctoria VCE_Agave VCE_Garlic VCE_Onion\nMedieval|Culinary Herb Beds|Tribal Herb Gardens|VBE_MintPlant VCE_Allspice\nIndustrial|Soft Fruit Beds|Kitchen Garden Beds|Plant_Strawberry VCE_Blueberry VCE_Pineapple\nMedieval|Kitchen Garden Beds|Wasteland Field Crops|VCE_Peas VCE_Beans VCE_Cabbage VCE_Lettuce VCE_Carrot VCE_Radish\nMedieval|Root Cellar Crops|Kitchen Garden Beds|VCE_Beet VCE_SweetPotato VCE_Cassava VCE_BrusselsSprout Plant_Toxipotato\nMedieval|Dryland Market Gardens|Kitchen Garden Beds|VCE_Chickpea VCE_Peanut VCE_Okra VCE_Sunflower VCE_Canola VCE_Soybean\nMedieval|Brewing and Smoking Crops|Brewing|Plant_Hops Plant_Smokeleaf Plant_Psychoid VBE_Plant_Tobacco\nMedieval|Alternative Grain Farming|Root Cellar Crops|VCE_Barley VCE_Sorghum VCE_Rye VCE_Oats VCE_Buckwheat VCE_Wheat\nIndustrial|Market Garden Produce|Root Cellar Crops|VCE_Pumpkin VCE_ButternutSquash VCE_Melon VCE_Cucumber VCE_Eggplant VCE_Celery\nIndustrial|Specialty Pepper Cultivation|Market Garden Produce|VCE_Pepper VCE_BellPepper\nIndustrial|Irrigated Specialty Crops|Market Garden Produce|VCE_Taro VCE_Watercress VCE_Lotus VCE_WaterChestnut VCE_NoriSeaweed VCE_Wasabi\nIndustrial|Desert Medicinal Cultivation|Kitchen Garden Beds|VCE_AloeVera VCE_Healshroom VPE_Plant_Healtruffle Plant_Chemroot\nMedieval|Culinary Mushroom Farming|Wasteland Field Crops|VCE_Moss VCE_Tinctshroom VPE_Plant_Stinker VEE_Plant_MysticCap Plant_Nutrifungus\nMedieval|Fungal Timber Farming|Pasture and Fibre Crops|VPE_Plant_Timbercap\nSpacer|Reclaimed Luxury Crops|TreeSowing|VCE_ChocolateBush VBE_Plant_Coffee VBE_Plant_Tea VCE_Sugarcane\nIndustrial|Mutant Textile Cultivation|Desert Medicinal Cultivation|VPE_Plant_MycothreadMushroom\nIndustrial|Mutant Drug Cultivation|Desert Medicinal Cultivation|VPE_Plant_Blisscap VPE_Plant_Lullabloom VPE_Plant_Bileceps\nMedieval|Domestic Fungal Gardens|VPEF_Horticulture|VPE_Plant_Redcap VPE_Plant_Thermoregulus VPE_Plant_Foampuffer\nNeolithic|Tribal Wildflower Gardens|VFET_Cultivation|Plant_Rose Plant_Daylily Plant_Dandelion VEE_ButtercupFlower VEE_ForgetMeNot\nNeolithic|Hardy Succulent Gardens|VFET_Cultivation|VCE_Plant_AloeVera VCE_Plant_BunnyEarsCactus VCE_Plant_PincushionPlant\nMedieval|Settled Succulent Gardens|VCE_SucculentSowing|VCE_Plant_Echeveria VCE_Plant_FairyWashboard VCE_Plant_JadePlant VCE_Plant_SnakePlant\nIndustrial|Conservatory Succulents|Settled Succulent Gardens|VCE_Plant_PeyotePlant VCE_Plant_Schlumbergera VCE_Plant_SweetheartPlant\nMedieval|Village Flower Beds|VPEF_Horticulture|VPEF_Plant_Tulip VPEF_Plant_Pansy VPEF_Plant_Marigold VPEF_Plant_Crocus VPEF_Plant_Daffodil VCE_Tulip\nIndustrial|Settlement Flower Gardens|Village Flower Beds|VPEF_Plant_Hydrangea VPEF_Plant_Lilac VPEF_Plant_Hiacynth VPEF_Plant_Peony VPEF_Plant_Lily VPEF_Plant_BeardedIris\nIndustrial|Autumn Flower Gardens|Settlement Flower Gardens|VPEF_Plant_Chrysanthemum VPEF_Plant_Aster VPEF_Plant_Sedum VPEF_Plant_PampasGrass VPEF_Plant_PraireFire\nIndustrial|Fragrant Flower Gardens|Settlement Flower Gardens|VCE_Lavender VCE_FragrantbloomRose VCE_Hyacinth VCE_Jasmine VCE_Lily VCE_Violet\nSpacer|Reclaimed Conservatories|Settlement Flower Gardens|VPEF_Plant_Amaryllis VPEF_Plant_Hibiscus VPEF_Plant_Strelitzia VPEF_Plant_Plumeria VPEF_Plant_Saintpaulia VPEF_Plant_FlameAzalea\nSpacer|Exotic Conservatory Flowers|Reclaimed Conservatories|VPEF_Plant_Bloomaris VPEF_Plant_PinkCyclamen VCE_Orchid VCE_Plumeria VCE_Vanilla VCE_YlangYlang\nMedieval|Meadow Flower Borders|VPEF_Horticulture|VEE_Plant_Bluebell VEE_Plant_Gardenia VEE_Plant_Gentian VEE_Plant_Petunia\nSpacer|Temperate Reforestation|TreeSowing|Plant_TreeWillow Plant_TreeCypress Plant_TreeMaple Plant_TreeBirch Plant_TreePoplar\nSpacer|Tropical Reforestation|Temperate Reforestation|Plant_TreeTeak Plant_TreeCecropia Plant_TreePalm Plant_TreeBamboo Plant_TreeDrago Plant_RatPalm\nSpacer|Reclaimed Orchard Cultivation|TreeSowing|VCE_AppleTree VCE_PeachTree VCE_CherryTree VCE_PlumTree VCE_PearTree VCE_BearBerryBush\nSpacer|Citrus and Tropical Orchards|Reclaimed Orchard Cultivation|VCE_BananaTree VCE_OrangeTree VBE_LemonTree VCE_TreeMango VCE_CoconutPalm\nSpacer|Oil and Nut Orchards|Reclaimed Orchard Cultivation|VCE_TreeAvocado VCE_TreeOlive VCE_TreeAlmond VEE_Plant_DatePalm\nSpacer|Desert Reforestation|TreeSowing|Plant_SaguaroCactus Plant_PebbleCactus VCE_Opuntia VEE_Plant_BarrelCactus VEE_Plant_BeavertailCactus VEE_Plant_HedgehogCactus\nSpacer|Wasteland Cactus Nurseries|Desert Reforestation|VEE_Plant_OrganPipeCactus VEE_Plant_ChollaCactus VEE_Plant_HoodiaCactus\nSpacer|Autumn Woodland Restoration|Temperate Reforestation|VEE_Plant_TreeOak_Auburn VEE_Plant_TreePoplar_Auburn VEE_Plant_TreeBirch_Auburn VEE_Plant_TreeMaple_Auburn\nSpacer|Wasteland Woodland Restoration|TreeSowing|Plant_TreeGrayPine Plant_Witchwood Plant_TreeSnagroot VEE_Plant_GnarledPine VEE_Plant_Firewood\nSpacer|Coastal Woodland Restoration|Tropical Reforestation|VEE_Plant_ScrewPine VEE_Plant_Laurel VEE_Mangrove\nSpacer|Anima Nursery Cultivation|Wasteland Woodland Restoration|VEE_Plant_YoungAnimaTree VEE_Plant_FakeAnimaTree VEE_Plant_AnimaHusk\nSpacer|Bonsai Cultivation|Temperate Reforestation|Plant_TreeBonsai";
	internal static void Apply(Func<ThingDef, TechLevel, string, ResearchProjectDef> createCrop, Func<RecipeDef, ResearchProjectDef> createCoffee)
	{
		foreach (string item2 in
			from x in "\nNeolithic|Wasteland Field Crops|FCP_Research_Basic_Agriculture|FCP_Plant_Tato Plant_Rice Plant_Potato Plant_Corn VCE_Tomato\nNeolithic|Pasture and Fibre Crops|VFET_Cultivation|Plant_Haygrass Plant_Cotton Plant_Fibercorn VCE_Grass VCE_TallGrass\nNeolithic|Tribal Herb Gardens|VFET_Medicine|Plant_Healroot Plant_Tinctoria VCE_Agave VCE_Garlic VCE_Onion\nMedieval|Culinary Herb Beds|Tribal Herb Gardens|VBE_MintPlant VCE_Allspice\nIndustrial|Soft Fruit Beds|Kitchen Garden Beds|Plant_Strawberry VCE_Blueberry VCE_Pineapple\nMedieval|Kitchen Garden Beds|Wasteland Field Crops|VCE_Peas VCE_Beans VCE_Cabbage VCE_Lettuce VCE_Carrot VCE_Radish\nMedieval|Root Cellar Crops|Kitchen Garden Beds|VCE_Beet VCE_SweetPotato VCE_Cassava VCE_BrusselsSprout Plant_Toxipotato\nMedieval|Dryland Market Gardens|Kitchen Garden Beds|VCE_Chickpea VCE_Peanut VCE_Okra VCE_Sunflower VCE_Canola VCE_Soybean\nMedieval|Brewing and Smoking Crops|Brewing|Plant_Hops Plant_Smokeleaf Plant_Psychoid VBE_Plant_Tobacco\nMedieval|Alternative Grain Farming|Root Cellar Crops|VCE_Barley VCE_Sorghum VCE_Rye VCE_Oats VCE_Buckwheat VCE_Wheat\nIndustrial|Market Garden Produce|Root Cellar Crops|VCE_Pumpkin VCE_ButternutSquash VCE_Melon VCE_Cucumber VCE_Eggplant VCE_Celery\nIndustrial|Specialty Pepper Cultivation|Market Garden Produce|VCE_Pepper VCE_BellPepper\nIndustrial|Irrigated Specialty Crops|Market Garden Produce|VCE_Taro VCE_Watercress VCE_Lotus VCE_WaterChestnut VCE_NoriSeaweed VCE_Wasabi\nIndustrial|Desert Medicinal Cultivation|Kitchen Garden Beds|VCE_AloeVera VCE_Healshroom VPE_Plant_Healtruffle Plant_Chemroot\nMedieval|Culinary Mushroom Farming|Wasteland Field Crops|VCE_Moss VCE_Tinctshroom VPE_Plant_Stinker VEE_Plant_MysticCap Plant_Nutrifungus\nMedieval|Fungal Timber Farming|Pasture and Fibre Crops|VPE_Plant_Timbercap\nSpacer|Reclaimed Luxury Crops|TreeSowing|VCE_ChocolateBush VBE_Plant_Coffee VBE_Plant_Tea VCE_Sugarcane\nIndustrial|Mutant Textile Cultivation|Desert Medicinal Cultivation|VPE_Plant_MycothreadMushroom\nIndustrial|Mutant Drug Cultivation|Desert Medicinal Cultivation|VPE_Plant_Blisscap VPE_Plant_Lullabloom VPE_Plant_Bileceps\nMedieval|Domestic Fungal Gardens|VPEF_Horticulture|VPE_Plant_Redcap VPE_Plant_Thermoregulus VPE_Plant_Foampuffer\nNeolithic|Tribal Wildflower Gardens|VFET_Cultivation|Plant_Rose Plant_Daylily Plant_Dandelion VEE_ButtercupFlower VEE_ForgetMeNot\nNeolithic|Hardy Succulent Gardens|VFET_Cultivation|VCE_Plant_AloeVera VCE_Plant_BunnyEarsCactus VCE_Plant_PincushionPlant\nMedieval|Settled Succulent Gardens|VCE_SucculentSowing|VCE_Plant_Echeveria VCE_Plant_FairyWashboard VCE_Plant_JadePlant VCE_Plant_SnakePlant\nIndustrial|Conservatory Succulents|Settled Succulent Gardens|VCE_Plant_PeyotePlant VCE_Plant_Schlumbergera VCE_Plant_SweetheartPlant\nMedieval|Village Flower Beds|VPEF_Horticulture|VPEF_Plant_Tulip VPEF_Plant_Pansy VPEF_Plant_Marigold VPEF_Plant_Crocus VPEF_Plant_Daffodil VCE_Tulip\nIndustrial|Settlement Flower Gardens|Village Flower Beds|VPEF_Plant_Hydrangea VPEF_Plant_Lilac VPEF_Plant_Hiacynth VPEF_Plant_Peony VPEF_Plant_Lily VPEF_Plant_BeardedIris\nIndustrial|Autumn Flower Gardens|Settlement Flower Gardens|VPEF_Plant_Chrysanthemum VPEF_Plant_Aster VPEF_Plant_Sedum VPEF_Plant_PampasGrass VPEF_Plant_PraireFire\nIndustrial|Fragrant Flower Gardens|Settlement Flower Gardens|VCE_Lavender VCE_FragrantbloomRose VCE_Hyacinth VCE_Jasmine VCE_Lily VCE_Violet\nSpacer|Reclaimed Conservatories|Settlement Flower Gardens|VPEF_Plant_Amaryllis VPEF_Plant_Hibiscus VPEF_Plant_Strelitzia VPEF_Plant_Plumeria VPEF_Plant_Saintpaulia VPEF_Plant_FlameAzalea\nSpacer|Exotic Conservatory Flowers|Reclaimed Conservatories|VPEF_Plant_Bloomaris VPEF_Plant_PinkCyclamen VCE_Orchid VCE_Plumeria VCE_Vanilla VCE_YlangYlang\nMedieval|Meadow Flower Borders|VPEF_Horticulture|VEE_Plant_Bluebell VEE_Plant_Gardenia VEE_Plant_Gentian VEE_Plant_Petunia\nSpacer|Temperate Reforestation|TreeSowing|Plant_TreeWillow Plant_TreeCypress Plant_TreeMaple Plant_TreeBirch Plant_TreePoplar\nSpacer|Tropical Reforestation|Temperate Reforestation|Plant_TreeTeak Plant_TreeCecropia Plant_TreePalm Plant_TreeBamboo Plant_TreeDrago Plant_RatPalm\nSpacer|Reclaimed Orchard Cultivation|TreeSowing|VCE_AppleTree VCE_PeachTree VCE_CherryTree VCE_PlumTree VCE_PearTree VCE_BearBerryBush\nSpacer|Citrus and Tropical Orchards|Reclaimed Orchard Cultivation|VCE_BananaTree VCE_OrangeTree VBE_LemonTree VCE_TreeMango VCE_CoconutPalm\nSpacer|Oil and Nut Orchards|Reclaimed Orchard Cultivation|VCE_TreeAvocado VCE_TreeOlive VCE_TreeAlmond VEE_Plant_DatePalm\nSpacer|Desert Reforestation|TreeSowing|Plant_SaguaroCactus Plant_PebbleCactus VCE_Opuntia VEE_Plant_BarrelCactus VEE_Plant_BeavertailCactus VEE_Plant_HedgehogCactus\nSpacer|Wasteland Cactus Nurseries|Desert Reforestation|VEE_Plant_OrganPipeCactus VEE_Plant_ChollaCactus VEE_Plant_HoodiaCactus\nSpacer|Autumn Woodland Restoration|Temperate Reforestation|VEE_Plant_TreeOak_Auburn VEE_Plant_TreePoplar_Auburn VEE_Plant_TreeBirch_Auburn VEE_Plant_TreeMaple_Auburn\nSpacer|Wasteland Woodland Restoration|TreeSowing|Plant_TreeGrayPine Plant_Witchwood Plant_TreeSnagroot VEE_Plant_GnarledPine VEE_Plant_Firewood\nSpacer|Coastal Woodland Restoration|Tropical Reforestation|VEE_Plant_ScrewPine VEE_Plant_Laurel VEE_Mangrove\nSpacer|Anima Nursery Cultivation|Wasteland Woodland Restoration|VEE_Plant_YoungAnimaTree VEE_Plant_FakeAnimaTree VEE_Plant_AnimaHusk\nSpacer|Bonsai Cultivation|Temperate Reforestation|Plant_TreeBonsai".Split('\n')select x.Trim()into x
				where x.Length > 0
				select x)
		{
			string[] array = item2.Split('|');
			Families[array[1]] = new Family
			{
				Age = (TechLevel)Enum.Parse(typeof(TechLevel), array[0]),
				Label = array[1],
				Parent = array[2]
			};
			string[] array2 = array[3].Split(' ');
			foreach (string key in array2)
			{
				Assigned[key] = array[1];
			}
		}

		ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("TreeSowing");
		if (namedSilentFail != null)
		{
			namedSilentFail.techLevel = TechLevel.Spacer;
			ResearchProjectDef namedSilentFail2 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("FCP_Research_Advanced_Agriculture");
			if (namedSilentFail2 != null && namedSilentFail2.techLevel == TechLevel.Industrial)
			{
				namedSilentFail.prerequisites = new List<ResearchProjectDef>
				{
					namedSilentFail2
				};
			}
		}

		ResearchProjectDef namedSilentFail3 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("FCP_Research_Basic_Agriculture");
		ResearchProjectDef namedSilentFail4 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("VFET_Cultivation");
		if (namedSilentFail3 != null)
		{
			namedSilentFail3.techLevel = TechLevel.Neolithic;
			if (namedSilentFail4 != null)
			{
				namedSilentFail3.prerequisites = new List<ResearchProjectDef>
				{
					namedSilentFail4
				};
			}
		}

		ResearchProjectDef namedSilentFail5 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("VPEF_Horticulture");
		if (namedSilentFail5 != null)
		{
			namedSilentFail5.techLevel = TechLevel.Medieval;
		}

		ResearchProjectDef namedSilentFail6 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("VCE_SucculentSowing");
		if (namedSilentFail6 != null)
		{
			namedSilentFail6.techLevel = TechLevel.Neolithic;
		}

		Dictionary<string, ResearchProjectDef> dictionary = new Dictionary<string, ResearchProjectDef>();
		foreach (ThingDef item3 in
			from x in DefDatabase<ThingDef>.AllDefs
			where x.plant != null
			orderby x.defName
			select x)
		{
			List<ResearchProjectDef> list = (item3.plant.sowResearchPrerequisites ?? new List<ResearchProjectDef>()).Distinct().ToList();
			Before[item3.defName] = string.Join(";", list.Select((ResearchProjectDef x) => x.defName));
			if (!item3.plant.Sowable)
			{
				item3.plant.sowResearchPrerequisites = new List<ResearchProjectDef>();
				Changes[item3.defName] = "Not sowable; no research unlock";
				continue;
			}

			if (new string[3]
			{
				"VBE_Plant_Coffee",
				"VBE_Plant_Tea",
				"VCE_Sugarcane"
			}.Contains(item3.defName))
			{
				list.Clear();
			}

			if (item3.defName.StartsWith("FCP_") && list.Count == 0 && namedSilentFail3 != null)
			{
				list.Add(namedSilentFail3);
			}

			List<ResearchProjectDef> list2 = list.Where((ResearchProjectDef x) => !x.defName.StartsWith("VFET_") && x.defName != "TreeSowing" && x.defName != "VPEF_Horticulture" && x.defName != "VCE_SucculentSowing").ToList();
			if (list2.Count > 0)
			{
				string text = (item3.defName + " " + item3.label).ToLowerInvariant();
				TechLevel minimum = EraProgression.MinimumAge(item3);
				if (minimum == TechLevel.Undefined && (text.Contains("coffee") || text.Contains("mesquite") || text.Contains("devilstrand")))
				{
					minimum = TechLevel.Industrial;
				}

				foreach (ResearchProjectDef item4 in list2.Where((ResearchProjectDef x) => !x.defName.StartsWith("FCP_") && (int)x.techLevel < (int)minimum))
				{
					item4.techLevel = minimum;
				}

				if (item3.plant.IsTree)
				{
					foreach (ResearchProjectDef item5 in list2.Where((ResearchProjectDef x) => !x.defName.StartsWith("FCP_") && (int)x.techLevel < 5))
					{
						item5.techLevel = TechLevel.Spacer;
					}
				}

				item3.plant.sowResearchPrerequisites = list2;
				Changes[item3.defName] = "Original specialist research retained";
			}
			else if (namedSilentFail != null && new string[3]
			{
				"Plant_TreeOak",
				"Plant_TreePine",
				"Plant_Timbershroom"
			}.Contains(item3.defName))
			{
				item3.plant.sowResearchPrerequisites = new List<ResearchProjectDef>
				{
					namedSilentFail
				};
				Changes[item3.defName] = "Old World forestry foundation";
			}
			else if (namedSilentFail5 != null && new string[3]
			{
				"VPEF_Plant_RedRoseBush",
				"VPEF_Plant_Daisy",
				"VPEF_Plant_Lavender"
			}.Contains(item3.defName))
			{
				item3.plant.sowResearchPrerequisites = new List<ResearchProjectDef>
				{
					namedSilentFail5
				};
				Changes[item3.defName] = "Raider horticulture foundation";
			}
			else if (namedSilentFail6 != null && new string[3]
			{
				"VCE_Plant_AloeVera",
				"VCE_Plant_BunnyEarsCactus",
				"VCE_Plant_PincushionPlant"
			}.Contains(item3.defName))
			{
				item3.plant.sowResearchPrerequisites = new List<ResearchProjectDef>
				{
					namedSilentFail6
				};
				Changes[item3.defName] = "Tribal succulent foundation";
			}
			else
			{
				if (!Assigned.TryGetValue(item3.defName, out var value))
				{
					value = item3.LabelCap + " Cultivation";
					Families[value] = new Family
					{
						Label = value,
						Age = (item3.plant.IsTree ? TechLevel.Spacer : TechLevel.Industrial)
					};
				}

				Family family = Families[value];
				ResearchProjectDef item = (dictionary[value] = createCrop(item3, family.Age, value));
				family.Plants.Add(item3);
				item3.plant.sowResearchPrerequisites = new List<ResearchProjectDef>
				{
					item
				};
				Changes[item3.defName] = "Grouped cultivation: " + value;
			}
		}

		foreach (KeyValuePair<string, ResearchProjectDef> item6 in dictionary)
		{
			Family family2 = Families[item6.Key];
			ResearchProjectDef value2 = null;
			string text2 = family2.Parent;
			HashSet<string> hashSet = new HashSet<string>();
			while (!string.IsNullOrEmpty(text2) && hashSet.Add(text2) && !dictionary.TryGetValue(text2, out value2))
			{
				value2 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text2);
				if (value2 != null)
				{
					break;
				}

				text2 = (Families.TryGetValue(text2, out var value3) ? value3.Parent : null);
			}

			if (value2 != null && Math.Abs((int)(item6.Value.techLevel - value2.techLevel)) > 1)
			{
				value2 = null;
			}

			if (value2 == null && family2.Age == TechLevel.Industrial)
			{
				value2 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail("FCP_Research_Advanced_Agriculture");
			}

			if (value2 != null && Math.Abs((int)(item6.Value.techLevel - value2.techLevel)) <= 1)
			{
				item6.Value.prerequisites = new List<ResearchProjectDef>
				{
					value2
				};
			}

			item6.Value.baseCost = ((family2.Age == TechLevel.Neolithic) ? 200f : ((family2.Age == TechLevel.Medieval) ? 400f : ((family2.Age == TechLevel.Industrial) ? 750f : 1200f))) + (float)Math.Max(0, family2.Plants.Count - 3) * 50f;
			item6.Value.description = "Establish " + family2.Label.ToLowerInvariant() + ". Cultivation methods for: " + string.Join(", ", family2.Plants.Select((ThingDef x) => x.label)) + ". Useful crops also require a discovered seed variety.";
		}

		foreach (RecipeDef allDef in DefDatabase<RecipeDef>.AllDefs)
		{
			CompProperties_UnlockCrop compProperties_UnlockCrop = allDef.ProducedThingDef?.GetCompProperties<CompProperties_UnlockCrop>();
			if (compProperties_UnlockCrop?.cropDef?.plant != null && compProperties_UnlockCrop.cropDef.plant.Sowable)
			{
				allDef.researchPrerequisites = allDef.researchPrerequisites ?? new List<ResearchProjectDef>();
				foreach (ResearchProjectDef item7 in compProperties_UnlockCrop.cropDef.plant.sowResearchPrerequisites ?? new List<ResearchProjectDef>())
				{
					if (allDef.researchPrerequisite != item7 && !allDef.researchPrerequisites.Contains(item7))
					{
						allDef.researchPrerequisites.Add(item7);
					}
				}
			}

			if (allDef.defName.IndexOf("Coffee", StringComparison.OrdinalIgnoreCase) < 0 || allDef.IsSurgery || allDef.defName.StartsWith("Administer_"))
			{
				continue;
			}

			List<ThingDefCountClass> products = allDef.products;
			if (products != null && products.Count > 0 && compProperties_UnlockCrop == null)
			{
				ResearchProjectDef researchProjectDef2 = createCoffee(allDef);
				allDef.researchPrerequisites = allDef.researchPrerequisites ?? new List<ResearchProjectDef>();
				if (allDef.researchPrerequisite != researchProjectDef2 && !allDef.researchPrerequisites.Contains(researchProjectDef2))
				{
					allDef.researchPrerequisites.Add(researchProjectDef2);
				}
			}
		}
	}

	internal static void Export()
	{
		List<string> list = new List<string>
		{
			"DefName\tLabel\tSource\tSowable\tIsTree\tHarvestDef\tHarvestLabel\tResearch\tAge\tOriginalResearch\tChange\tSeedBundle"
		};
		foreach (ThingDef item in
			from x in DefDatabase<ThingDef>.AllDefs
			where x.plant != null
			orderby x.defName
			select x)
		{
			List<ResearchProjectDef> source = item.plant.sowResearchPrerequisites ?? new List<ResearchProjectDef>();
			Before.TryGetValue(item.defName, out var value);
			Changes.TryGetValue(item.defName, out var value2);
			list.Add(string.Join("\t", new string[12] { item.defName, item.label, item.modContentPack?.PackageId, item.plant.Sowable.ToString(), IsForestry(item).ToString(), item.plant.harvestedThingDef?.defName, item.plant.harvestedThingDef?.label, string.Join(";", source.Select((ResearchProjectDef x) => x.defName)), string.Join(";", source.Select((ResearchProjectDef x) => x.techLevel.ToString()).Distinct()), value, value2, (DefDatabase<ThingDef>.GetNamedSilentFail(item.defName + "_SeedBundle") == null) ? "No" : "Yes" }.Select((string x) => (x ?? "").Replace("\t", " ").Replace("\n", " ").Replace("\r", " "))));
		}

		string auditFolder = FIPTechTreeMod.AuditFolder;
		Directory.CreateDirectory(auditFolder);
		File.WriteAllLines(Path.Combine(auditFolder, "Crops.tsv"), list);
	}

	internal static void Validate()
	{
		using (IEnumerator<Family> enumerator = Families.Values.Where((Family x) => x.Plants.Count > 6).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Family current = enumerator.Current;
				throw new InvalidOperationException("Oversized cultivation family: " + current.Label);
			}
		}

		string[] array = new string[2]
		{
			"VCE_Plant_Echeveria",
			"VCE_Plant_SweetheartPlant"
		};
		foreach (string text in array)
		{
			ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail(text);
			TechLevel techLevel = ((text == "VCE_Plant_Echeveria") ? TechLevel.Medieval : TechLevel.Industrial);
			if (namedSilentFail?.plant?.Sowable == true && namedSilentFail.plant.sowResearchPrerequisites.Max((ResearchProjectDef x) => x.techLevel) != techLevel)
			{
				throw new InvalidOperationException("Succulent progression did not split: " + text);
			}
		}

		foreach (ThingDef crop in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.plant != null))
		{
			if (!crop.plant.Sowable && !crop.plant.sowResearchPrerequisites.NullOrEmpty())
			{
				throw new InvalidOperationException("Excluded crop still displayed as research unlock: " + crop.defName);
			}

			if (crop.plant.Sowable && crop.plant.sowResearchPrerequisites.NullOrEmpty())
			{
				throw new InvalidOperationException("Active crop without research: " + crop.defName);
			}

			if (crop.plant.Sowable && !crop.plant.sowResearchPrerequisites.All((ResearchProjectDef x) => x.UnlockedDefs.Contains(crop)))
			{
				throw new InvalidOperationException("Cultivation project does not display its plant: " + crop.defName);
			}

			if (crop.plant.Sowable && IsForestry(crop) && crop.plant.sowResearchPrerequisites.Any((ResearchProjectDef x) => (int)x.techLevel < 5 && !x.defName.StartsWith("FCP_")))
			{
				throw new InvalidOperationException("Tree cultivation before Old World: " + crop.defName);
			}
		}
	}

	private static bool IsForestry(ThingDef crop)
	{
		if (crop.defName == "Plant_Fibercorn" || crop.defName == "VPE_Plant_Timbercap")
		{
			return false;
		}

		Before.TryGetValue(crop.defName, out var value);
		if (!crop.plant.IsTree && (value == null || !value.Split(';').Contains("TreeSowing")) && crop.defName.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return crop.defName == "VEE_Plant_DatePalm";
		}

		return true;
	}
}
