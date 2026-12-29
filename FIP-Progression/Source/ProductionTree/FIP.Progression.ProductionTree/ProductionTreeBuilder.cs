using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

internal static class ProductionTreeBuilder
{
	private static readonly Dictionary<string, string> BranchParents = new Dictionary<string, string>();
	private static readonly List<string> BranchChanges = new List<string>();
	private static readonly TechLevel[] Ages = new TechLevel[6]
	{
		TechLevel.Neolithic,
		TechLevel.Medieval,
		TechLevel.Industrial,
		TechLevel.Spacer,
		TechLevel.Ultra,
		TechLevel.Archotech
	};
	private static readonly string[] Domains = new string[20]
	{
		"Power",
		"Construction",
		"Furniture",
		"Agriculture",
		"Cooking",
		"Butchery",
		"Brewing",
		"Sanitation",
		"Medicine",
		"Genetics",
		"Chemistry",
		"Resources",
		"Crafting",
		"Tailoring",
		"Weapons",
		"Defense",
		"Robotics",
		"Transport",
		"Culture",
		"General"
	};
	private static readonly Dictionary<ResearchProjectDef, List<ResearchProjectDef>> OriginalParents = new Dictionary<ResearchProjectDef, List<ResearchProjectDef>>();
	private static readonly Dictionary<ResearchProjectDef, List<Def>> Unlocks = new Dictionary<ResearchProjectDef, List<Def>>();
	private static readonly Dictionary<string, ResearchProjectDef> Created = new Dictionary<string, ResearchProjectDef>();
	private static readonly Dictionary<ResearchProjectDef, string> Roles = new Dictionary<ResearchProjectDef, string>();
	private static readonly Dictionary<ResearchProjectDef, string> OriginalIdentity = new Dictionary<ResearchProjectDef, string>();
	private static readonly List<string> Review = new List<string>();
	private static readonly List<string> Mapping = new List<string>();
	private static HashSet<string> protectedIds;
	private static readonly HashSet<string> HiddenBuildings = new HashSet<string>();
	private static bool applied;
	private static readonly bool DevelopmentAuditEnabled = GenCommandLine.CommandLineArgPassed("fipProductionAudit");
	internal static readonly Dictionary<string, string> ResearchAliases = new Dictionary<string, string>();
	private static void AliasAsset(Def asset, ResearchProjectDef gate)
	{
		string text = "FIP_Production_" + asset.defName;
		if (text != gate.defName)
		{
			ResearchAliases[text] = gate.defName;
		}
	}

	private static void GateBuilding(ThingDef asset, ResearchProjectDef gate)
	{
		if (asset != null && gate != null && !QuestContent(asset))
		{
			asset.researchPrerequisites = new List<ResearchProjectDef>
			{
				gate
			};
			AliasAsset(asset, gate);
			Register(asset, new ResearchProjectDef[1] { gate });
		}
	}

	private static void GateRecipe(RecipeDef asset, ResearchProjectDef gate, bool preserve = false)
	{
		if (asset != null && gate != null && !QuestContent(asset))
		{
			List<ResearchProjectDef> source = (preserve ? Requirements(asset) : new List<ResearchProjectDef>());
			asset.researchPrerequisite = gate;
			asset.researchPrerequisites = source.Where((ResearchProjectDef x) => x != gate).ToList();
			AliasAsset(asset, gate);
			Register(asset, new ResearchProjectDef[1] { gate });
		}
	}

	private static ResearchProjectDef Family(string label, TechLevel age, string role, string parent, params string[] ids)
	{
		List<Def> list = (
			from id in ids
			select (Def)(((object)DefDatabase<ThingDef>.GetNamedSilentFail(id)) ?? ((object)DefDatabase<RecipeDef>.GetNamedSilentFail(id)))into x
				where x != null
				select x).ToList();
		if (list.Count == 0)
		{
			return null;
		}

		ResearchProjectDef researchProjectDef = Create("BranchFamily|" + label, label, age, role, list[0]);
		BranchParents[researchProjectDef.defName] = parent;
		foreach (Def item in list)
		{
			if (item is ThingDef asset)
			{
				GateBuilding(asset, researchProjectDef);
			}
			else
			{
				GateRecipe((RecipeDef)item, researchProjectDef);
			}
		}

		return researchProjectDef;
	}

	private static void ConfigureGroupedBranches(List<ThingDef> buildings, List<RecipeDef> recipes)
	{
		SetSemanticRoles();
		TechLevel age = TechLevel.Neolithic;
		TechLevel age2 = TechLevel.Industrial;
		TechLevel age3 = TechLevel.Spacer;
		Family("Earthen Walls", age, "Construction", "FIP_Production_Make_Clay", "DV_BasicClayWall", "DV_CobbClayWall");
		Family("Tribal Ritual Flooring", age, "Culture", "VFET_Culture", "AnimalistSlab_Broad", "AnimalistSlab_Medium", "TotemicSlab_Broad", "TotemicSlab_Medium", "MorbidSlab_Broad", "MorbidSlab_Medium");
		Family("Sacred Wasteland Sites", age, "Culture", "FIP_Production_AnimalistSlab_Broad", "Dryad_GauranlenShrine_Large", "Dryad_GauranlenShrine_Small", "NatureShrine_Large", "NatureShrine_Small", "Dryad_VikingShrine");
		Family("Funeral Rites", age, "Culture", "VFET_Culture", "BurnPit", "Grave", "CremateCorpse");
		Family("Wasteland Sculpture", age, "Culture", "VFET_Culture", "Make_SculptureSmall", "Make_SculptureLarge", "Make_SculptureGrand", "Make_SculptureTerror", "Make_Statue");
		Family("Timber Stockpiles", age, "Resources", "VFET_Mining", "ASF_LargeLogPile", "ASF_SmallLogPile");
		Family("Sheltered Stores", age, "Furniture", "FIP_Production_ASF_StoragePit", "ASF_CellarWood", "ASF_StorageTent");
		Family("Salvaged Building Frames", age2, "Construction", "HeavyBridges", "KK_DoorCenterPanel", "KK_DoorPanels", "RB_DoubleDoor", "RB_RusticWall");
		Family("Reinforced Firing Positions", age2, "Defense", "FCP_Research_Wasteland_Security", "HRK_FineEmbrasure", "HRK_RusticEmbrasure");
		Family("Genome Sampling Tools", age3, "Genetics", "GR_GeneticEngineering", "GR_CraftGenomeExcavator", "GR_CraftCosmicHorrorsExcavator");
		Family("Livestock Genomes", age3, "Genetics", "FIP_Production_GR_CraftGenomeExcavator", "GR_DuplicateEquineGenome", "GR_DuplicateMuffaloGenome", "GR_DuplicateBoomalopeGenome", "GR_ExtractGenesMuffalo", "GR_ExtractGenesBoomalope");
		Family("Wild Mammal Genomes", age3, "Genetics", "FIP_Production_GR_CraftGenomeExcavator", "GR_DuplicateCanineGenome", "GR_DuplicateFelineGenome", "GR_DuplicateUrsineGenome", "GR_DuplicateRodentGenome", "GR_ExtractGenesCanine", "GR_ExtractGenesFeline", "GR_ExtractGenesBear", "GR_ExtractGenesRodent");
		Family("Avian and Reptile Genomes", age3, "Genetics", "FIP_Production_GR_CraftGenomeExcavator", "GR_DuplicateAvianGenome", "GR_DuplicateReptileGenome", "GR_ExtractGenesBird");
		Family("Power Armor Restoration", TechLevel.Ultra, "Tailoring", "FCP_Research_Power_Armor_Applications", (
			from x in recipes
			where x.defName.StartsWith("FCP_Paint_Apparel_") && x.defName.Contains("Restore")select x.defName).ToArray());
		Family("Unity Vestments", age3, "Tailoring", "GR_GeneticMechahybridization", "Make_WestTek_Apparel_UnityHood", "Make_WestTek_Apparel_UnityRobe");
		foreach (ThingDef building in buildings)
		{
			string defName = building.defName;
			object obj;
			switch (defName)
			{
				default:
					if (!new string[4]
					{
						"SleepingSpot",
						"DoubleSleepingSpot",
						"BabySleepingSpot",
						"VFET_SittingSpot"
					}.Contains(defName))
					{
						if (!new string[4]
						{
							"MarriageSpot",
							"MeditationSpot",
							"PartySpot",
							"RitualSpot"
						}.Contains(defName))
						{
							if (!defName.StartsWith("RusticRug_"))
							{
								if (!defName.StartsWith("SpikecoreFloorStar_"))
								{
									switch (defName)
									{
										default:
											obj = null;
											break;
										case "SeedPackingCraftingSpot":
											obj = "Ferny_SeedPackingBench";
											break;
										case "VFEArch_InvisibleFence":
											obj = "FCP_Research_Wasteland_Security";
											break;
										case "VEF_OutpostDeliverySpot":
											obj = "MicroelectronicsBasics";
											break;
										case "PatientLandingSpot":
											obj = "HospitalBed";
											break;
										case "VME_MechanoidEffigy":
											obj = "HighMechtech";
											break;
										case "Nej_TribalCrib":
											obj = "RR_Furniture";
											break;
										case "DV_ClayTurningTable":
										case "ASF_CoveredClayPot":
										case "ASF_UncoveredClayPot":
											obj = "VFE_Res_Pottery";
											break;
									}
								}
								else
								{
									obj = "VFE_Res_Rugs";
								}
							}
							else
							{
								obj = "RR_Rugs";
							}
						}
						else
						{
							obj = "VFET_Culture";
						}
					}
					else
					{
						obj = "VFET_Furniture";
					}

					break;
				case "AnimalSleepingSpot":
				case "CaravanPackingSpot":
				case "LitterBox":
					obj = "VFET_AnimalHandling";
					break;
			}

			string text = (string)obj;
			if (text != null)
			{
				GateBuilding(building, Get(text));
			}
		}

		foreach (RecipeDef recipe in recipes)
		{
			string defName2 = recipe.defName;
			object obj2;
			switch (defName2)
			{
				default:
					if (!defName2.StartsWith("Smelt"))
					{
						switch (defName2)
						{
							case "Make_ComponentIndustrial":
								goto IL_0722;
							case "Make_Apparel_TortureCrown":
								goto IL_0729;
							case "Make_Apparel_BabyTribal":
								goto IL_0730;
							case "DestroyApparel":
							case "DestroyWeapon":
							case "ExtractMetalFromSlag":
								goto IL_0737;
						}

						if (!defName2.StartsWith("MakeVGE_OxyalgaePlantSeedBundle"))
						{
							switch (defName2)
							{
								default:
									obj2 = (defName2.StartsWith("Make_SmokeleafJoint") ? "PsychoidBrewing" : null);
									break;
								case "Make_Wort":
									obj2 = "Brewing";
									break;
								case "Make_Pila":
								case "Make_WestTek_BehemothFireHydrantClub":
									obj2 = "FCP_Research_Makeshift_Weapons";
									break;
							}
						}
						else
						{
							obj2 = "BasicGravtech";
						}

						break;
					}

					goto IL_0737;
				case "VME_Make_TackleBox":
					obj2 = "Fishing";
					break;
				case "VBE_MixLemonade":
					obj2 = "Brewing";
					break;
				case "ButcherCorpseMechanoid":
					obj2 = "AM_RecyclingAssembly";
					break;
				case "SmashCorpseMechanoid":
					obj2 = "VFET_Mining";
					break;
				case "Make_FCP_Apparel_Robes_of_Atom":
					obj2 = "FCP_Research_Armor_Production";
					break;
				case "Make_FCP_Apparel_Lab_Coat_Followers":
				case "Make_FCP_Apparel_Bright_Brotherhood_Robe":
					obj2 = "ComplexClothing";
					break;
				case "FCP_Recipe_RepairArmor":
					obj2 = "FCP_Research_Armor_Production";
					break;
				case "FCP_Recipe_RepairClothing":
				case "VPE_WeaveClothFromMycothread":
					obj2 = "FCP_Research_Apparel_Production";
					break;
				case "Make_DV_Pots":
				{
					obj2 = "VFE_Res_Pottery";
					break;
				}

					IL_0737:
						obj2 = "Smithing";
					break;
					IL_0730:
						obj2 = "VFET_Tribalwear";
					break;
					IL_0729:
						obj2 = "PlateArmor";
					break;
					IL_0722:
						obj2 = "Fabrication";
					break;
			}

			string text2 = (string)obj2;
			if (text2 != null && Requirements(recipe).Count == 0)
			{
				GateRecipe(recipe, Get(text2));
			}

			if (defName2.StartsWith("VCE_CookSushi_") && Requirements(recipe).Count == 0)
			{
				GateRecipe(recipe, CookingTier(defName2.Contains("Gourmet") ? 3 : (defName2.Contains("Lavish") ? 2 : (defName2.Contains("Fine") ? 1 : 0)), recipe));
			}
		}

		ConfigureElectricalBranches(buildings);
		WeaponWorkshop("Sidearm Mechanisms", "BlowbackOperation", "Make_Gun_Revolver", "Make_Gun_Autopistol");
		WeaponWorkshop("Rifle Actions", "Gunsmithing", "Make_Gun_BoltActionRifle");
		WeaponWorkshop("Shotgun Crafting", "Gunsmithing", "Make_Gun_PumpShotgun");
		WeaponWorkshop("Automatic Shotguns", "GasOperation", "Make_Gun_ChainShotgun");
		WeaponWorkshop("Compact Automatic Arms", "GasOperation", "Make_Gun_MachinePistol", "Make_Gun_HeavySMG");
		WeaponWorkshop("Assault Weapon Engineering", "PrecisionRifling", "Make_Gun_AssaultRifle");
		WeaponWorkshop("Support Machine Guns", "GasOperation", "Make_Gun_LMG");
		WeaponWorkshop("Rotary Weapon Engineering", "MultibarrelWeapons", "Make_Gun_Minigun");
		WeaponWorkshop("Support Launchers", "Gunsmithing", "Make_Gun_IncendiaryLauncher", "Make_Gun_SmokeLauncher", "Make_Gun_EmpLauncher");
		WeaponWorkshop("Precision Arms", "PrecisionRifling", "Make_Gun_SniperRifle");
	}

	private static void WeaponWorkshop(string label, string parent, params string[] recipes)
	{
		List<RecipeDef> list = (
			from x in recipes
			select DefDatabase<RecipeDef>.GetNamedSilentFail(x)into x
				where x != null
				select x).ToList();
		if (list.Count == 0)
		{
			return;
		}

		ResearchProjectDef researchProjectDef = Create("WeaponFamily|" + label, label, TechLevel.Industrial, "Weapons", list[0]);
		BranchParents[researchProjectDef.defName] = parent;
		foreach (RecipeDef item in list)
		{
			GateRecipe(item, researchProjectDef, preserve: true);
		}
	}

	private static void ConfigureElectricalBranches(List<ThingDef> buildings)
	{
		ResearchProjectDef electricity = Get("Electricity");
		if (electricity == null)
		{
			return;
		}

		electricity.techLevel = TechLevel.Neolithic;
		BranchParents["Electricity"] = "VFET_Mining";
		ResearchProjectDef researchProjectDef = Get("Batteries");
		if (researchProjectDef != null)
		{
			researchProjectDef.techLevel = TechLevel.Industrial;
			BranchParents["Batteries"] = "FIP_Production_ElectricStove";
		}

		ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail("ElectricStove");
		if (namedSilentFail == null)
		{
			return;
		}

		ResearchProjectDef grid = Create("Power|SettlementGrid", "Settlement Electrification", TechLevel.Industrial, "Power", namedSilentFail);
		BranchParents[grid.defName] = "Smithing";
		foreach (ThingDef item in buildings.Where((ThingDef x) => !QuestContent(x)))
		{
			List<ResearchProjectDef> list = item.researchPrerequisites ?? new List<ResearchProjectDef>();
			if (new string[4]
			{
				"StandingLamp",
				"WallLamp",
				"PowerConduit",
				"AM_ElectricalBox"
			}.Contains(item.defName))
			{
				GateBuilding(item, electricity);
			}
			else if (list.Contains(electricity))
			{
				item.researchPrerequisites = list.Select((ResearchProjectDef x) => (x != electricity) ? x : grid).Distinct().ToList();
			}
		}

		string[] array = new string[3]
		{
			"ElectricSmithy",
			"ElectricTailoringBench",
			"DV_IndustrialClayTurningTable"
		};
		for (int num = 0; num < array.Length; num++)
		{
			ThingDef namedSilentFail2 = DefDatabase<ThingDef>.GetNamedSilentFail(array[num]);
			if (namedSilentFail2 != null && !namedSilentFail2.researchPrerequisites.Contains(grid))
			{
				namedSilentFail2.researchPrerequisites.Add(grid);
			}
		}

		ThingDef namedSilentFail3 = DefDatabase<ThingDef>.GetNamedSilentFail("PowerSwitch");
		if (namedSilentFail3 != null)
		{
			GateBuilding(namedSilentFail3, electricity);
		}

		BranchParents["BasicMechtech"] = "Electricity";
		BranchParents["FCP_Research_Wasteland_Wind_Turbines"] = "Electricity";
	}

	private static void LinkBranch(string childId, string parentId)
	{
		ResearchProjectDef child = Get(childId);
		List<ResearchProjectDef> list = (
			from x in parentId.Split(';').Select(Get)
			where x != null
			select x).ToList();
		if (child != null && list.Count != 0 && !list.Any((ResearchProjectDef p) => p == child || Reaches(p, child) || (int)child.techLevel < (int)p.techLevel || child.techLevel - p.techLevel > 1))
		{
			child.prerequisites = list;
			child.hiddenPrerequisites = new List<ResearchProjectDef>();
			if (DevelopmentAuditEnabled)
				BranchChanges.Add(child.defName + " <- " + string.Join(";", list.Select((ResearchProjectDef p) => p.defName)));
		}
	}

	private static void StructureBranches()
	{
		foreach (KeyValuePair<string, string> branchParent in BranchParents)
		{
			LinkBranch(branchParent.Key, branchParent.Value);
		}

		string[][] array = new string[153][]
		{
			new string[2]
			{
				"FIP_Production_Make_Clay",
				"VFET_Mining"
			},
			new string[2]
			{
				"VFE_Res_Pottery",
				"FIP_Production_Make_Clay"
			},
			new string[2]
			{
				"FIP_Production_PrimitiveWell",
				"VFET_Cultivation"
			},
			new string[2]
			{
				"FIP_Production_PitLatrine",
				"FIP_Production_PrimitiveWell"
			},
			new string[2]
			{
				"FIP_Production_WashBucket",
				"FIP_Production_PitLatrine"
			},
			new string[2]
			{
				"SewageSludgeComposting",
				"FIP_Production_PitLatrine"
			},
			new string[2]
			{
				"FIP_Production_ASF_MeatRack",
				"FIP_Production_TableButcher"
			},
			new string[2]
			{
				"Pemmican",
				"FIP_Production_TableButcher"
			},
			new string[2]
			{
				"FIP_Production_ASF_StoragePit",
				"MF_BasicFurniture"
			},
			new string[2]
			{
				"FIP_Production_ASF_WovenBasket",
				"FCP_Research_Apparel_Production"
			},
			new string[2]
			{
				"RR_Rugs",
				"FCP_Research_Apparel_Production"
			},
			new string[2]
			{
				"VFE_Res_Rugs",
				"RR_Rugs"
			},
			new string[2]
			{
				"CarpetMaking",
				"VFE_Res_Rugs"
			},
			new string[2]
			{
				"VFE_Res_WallCarvings",
				"FIP_Production_Make_SculptureSmall"
			},
			new string[2]
			{
				"VFE_Res_Obelisk",
				"VFE_Res_WallCarvings"
			},
			new string[2]
			{
				"VFE_Res_Statues",
				"FIP_Production_Make_SculptureSmall"
			},
			new string[2]
			{
				"VFE_Res_Monuments",
				"VFE_Res_Statues"
			},
			new string[2]
			{
				"FIP_Production_VFET_FloorPainting",
				"FIP_Production_DV_BasicClayWall"
			},
			new string[2]
			{
				"FIP_Production_AM_ADI",
				"FIP_Production_VFET_FloorPainting"
			},
			new string[2]
			{
				"Ferny_SeedPackingBench",
				"FCP_Research_Basic_Agriculture"
			},
			new string[2]
			{
				"PassiveCooler",
				"FIP_Production_PrimitiveWell"
			},
			new string[2]
			{
				"Brewing",
				"FIP_Production_FueledStove"
			},
			new string[2]
			{
				"FIP_Production_Nej_TribalCrib",
				"ComplexFurniture"
			},
			new string[2]
			{
				"FIP_Production_SmashCorpseMechanoid",
				"VFET_Mining"
			},
			new string[2]
			{
				"FIP_Production_UV_DissectEnty",
				"VFET_Medicine"
			},
			new string[2]
			{
				"VCE_CheeseMaking",
				"Pemmican"
			},
			new string[2]
			{
				"VFEM2_Wine",
				"Brewing"
			},
			new string[2]
			{
				"VCE_Grilling",
				"FIP_Production_ASF_MeatRack"
			},
			new string[2]
			{
				"FIP_Production_PatientLandingSpot",
				"HospitalBed"
			},
			new string[2]
			{
				"FIP_Production_VEF_OutpostDeliverySpot",
				"MicroelectronicsBasics"
			},
			new string[2]
			{
				"FIP_Production_VME_Obelisk",
				"VFE_Res_Monuments"
			},
			new string[2]
			{
				"FCP_Research_Power_Armor_Training",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Power_Paints_Abraxo",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Power_Paints_SugarBombs",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Hotrodder_FlameJob",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Hotrodder_Hotpink",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Hotrodder_SharkPaint",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Enclave_Basic_Equipment",
				"FCP_Research_Power_Armor_Applications"
			},
			new string[2]
			{
				"FCP_Research_Blueprint_PowerArmorAssaultRifle",
				"FCP_Research_Enclave_Basic_Equipment"
			},
			new string[2]
			{
				"MolecularAnalysis",
				"GR_GeneticMechahybridization"
			},
			new string[2]
			{
				"NeuralComputation",
				"MolecularAnalysis"
			},
			new string[2]
			{
				"FleshShaping",
				"MolecularAnalysis"
			},
			new string[2]
			{
				"HealingFactors",
				"FleshShaping"
			},
			new string[2]
			{
				"SkinHardening",
				"FleshShaping"
			},
			new string[2]
			{
				"CircadianInfluence",
				"NeuralComputation"
			},
			new string[2]
			{
				"FIP_Production_Make_FCP_Apparel_Bright_Brotherhood_Robe",
				"Devilstrand"
			},
			new string[2]
			{
				"DeepDrilling",
				"MicroelectronicsBasics"
			},
			new string[2]
			{
				"GroundPenetratingScanner",
				"DeepDrilling"
			},
			new string[2]
			{
				"LongRangeMineralScanner",
				"GroundPenetratingScanner"
			},
			new string[2]
			{
				"MoisturePump",
				"DeepDrilling"
			},
			new string[2]
			{
				"MedicineProduction",
				"MultiAnalyzer"
			},
			new string[2]
			{
				"HospitalBed",
				"MedicineProduction"
			},
			new string[2]
			{
				"Biosculpting",
				"MultiAnalyzer"
			},
			new string[2]
			{
				"NeuralSupercharger",
				"Biosculpting"
			},
			new string[2]
			{
				"Xenogermination",
				"MicroelectronicsBasics"
			},
			new string[2]
			{
				"GeneProcessor",
				"Xenogermination"
			},
			new string[2]
			{
				"GrowthVats",
				"GeneProcessor"
			},
			new string[2]
			{
				"BrainWiring",
				"Bionics"
			},
			new string[2]
			{
				"SpecializedLimbs",
				"Bionics"
			},
			new string[2]
			{
				"HunterDrones",
				"HighMechtech"
			},
			new string[2]
			{
				"HeavyTurrets",
				"GunTurrets"
			},
			new string[2]
			{
				"TurretPack",
				"GunTurrets"
			},
			new string[2]
			{
				"MultibarrelWeapons",
				"PrecisionRifling"
			},
			new string[2]
			{
				"CompactWeaponry",
				"ChargedShot"
			},
			new string[2]
			{
				"VFE_AdvancedPowerSources",
				"SolarPanels"
			},
			new string[2]
			{
				"VFE_NuclearPower",
				"VFE_AdvancedPowerSources"
			},
			new string[2]
			{
				"FlatscreenTelevision",
				"TubeTelevision"
			},
			new string[2]
			{
				"TubeTelevision",
				"MicroelectronicsBasics"
			},
			new string[2]
			{
				"FIP_Production_CashRegister_CashRegister",
				"TubeTelevision"
			},
			new string[2]
			{
				"AncientHydroponicTechniques",
				"Hydroponics"
			},
			new string[2]
			{
				"BasicGravtech",
				"VVE_AerialVehicles"
			},
			new string[2]
			{
				"TransportPod",
				"VVE_AerialVehicles"
			},
			new string[2]
			{
				"FCP_Research_Crafting_Stations",
				"Machining"
			},
			new string[2]
			{
				"FCP_Research_Wasteland_Electronics",
				"TubeTelevision"
			},
			new string[2]
			{
				"ColoredLights",
				"TubeTelevision"
			},
			new string[2]
			{
				"GeothermalPower",
				"BiofuelRefining"
			},
			new string[2]
			{
				"ToxifierGenerator",
				"BiofuelRefining"
			},
			new string[2]
			{
				"VBE_Printing",
				"VBE_Writing"
			},
			new string[2]
			{
				"VFE_IndustrialGenerators",
				"BiofuelRefining"
			},
			new string[2]
			{
				"VFE_TidalPower",
				"VFE_IndustrialGenerators"
			},
			new string[2]
			{
				"VCE_SoupCooking",
				"FCP_Research_Advanced_Food_Production"
			},
			new string[2]
			{
				"VCE_DeepFrying",
				"FCP_Research_Advanced_Food_Production"
			},
			new string[2]
			{
				"FIP_Production_HoldingSpot",
				"SterileMaterials"
			},
			new string[2]
			{
				"FIP_Production_VFEArch_InvisibleFence",
				"FCP_Research_Wasteland_Security"
			},
			new string[2]
			{
				"FIP_Production_SalvagedFrames",
				"HeavyBridges"
			},
			new string[2]
			{
				"Harpsichord",
				"Harp"
			},
			new string[2]
			{
				"RoyalApparel",
				"ComplexClothing"
			},
			new string[2]
			{
				"VBE_Writing",
				"VFE_Res_WallCarvings"
			},
			new string[2]
			{
				"VFES_SiegeEquipment",
				"VFEM2_Matchlocks"
			},
			new string[2]
			{
				"LongBlades",
				"FCP_Research_Makeshift_Weapons"
			},
			new string[2]
			{
				"VHGE_GasExtraction",
				"BiofuelRefining"
			},
			new string[2]
			{
				"Hydroponics",
				"Irrigation"
			},
			new string[2]
			{
				"ToxGas",
				"DrugProduction"
			},
			new string[2]
			{
				"SmokepopBelt",
				"IEDs"
			},
			new string[2]
			{
				"SterileMaterials",
				"DrugProduction"
			},
			new string[2]
			{
				"FCP_Research_NCR_Standard_Trooper_Corps",
				"FlakArmor"
			},
			new string[2]
			{
				"FCP_Research_Wasteland_Security",
				"HeavyBridges"
			},
			new string[2]
			{
				"VFE_Res_Sprinkler",
				"Irrigation"
			},
			new string[2]
			{
				"AirConditioning",
				"FIP_Production_ElectricStove"
			},
			new string[2]
			{
				"VFE_Res_Wallpapers",
				"FIP_Production_AM_ADI"
			},
			new string[2]
			{
				"VBE_EspressoMachine",
				"FCP_Research_Advanced_Food_Production"
			},
			new string[2]
			{
				"AM_RecyclingAssembly",
				"VRecyclingE_BasicRecycling"
			},
			new string[2]
			{
				"VFE_Manufacturing",
				"FCP_Research_Crafting_Stations"
			},
			new string[2]
			{
				"VFE_BasicFactories",
				"VFE_Manufacturing"
			},
			new string[2]
			{
				"VFE_ComplexFactories",
				"VFE_BasicFactories"
			},
			new string[2]
			{
				"Aqua_Filter",
				"WaterFiltration"
			},
			new string[2]
			{
				"Aqua_TemperatureControl",
				"AirConditioning"
			},
			new string[2]
			{
				"Autodoors",
				"MicroelectronicsBasics"
			},
			new string[2]
			{
				"Prosthetics",
				"MedicineProduction"
			},
			new string[2]
			{
				"FCP_Research_Honey_Mesquite_Sowing",
				"FCP_Research_Advanced_Agriculture"
			},
			new string[2]
			{
				"GR_GeneticAlteration",
				"GR_GeneticEngineering"
			},
			new string[2]
			{
				"WestTek_FlatwormMutation",
				"GR_GeneticAlteration"
			},
			new string[2]
			{
				"Bionics",
				"Prosthetics"
			},
			new string[2]
			{
				"HygieneBionics",
				"Bionics"
			},
			new string[2]
			{
				"Archogenetics",
				"GeneProcessor"
			},
			new string[2]
			{
				"ReconArmor",
				"FlakArmor"
			},
			new string[2]
			{
				"CataphractArmor",
				"ReconArmor"
			},
			new string[2]
			{
				"FCP_Research_BoS_Initiate_Equipment",
				"ReconArmor"
			},
			new string[2]
			{
				"ChargedShot",
				"PrecisionRifling"
			},
			new string[2]
			{
				"Gunlink",
				"PrecisionRifling"
			},
			new string[2]
			{
				"VFE_Res_Holograms",
				"FlatscreenTelevision"
			},
			new string[2]
			{
				"VVE_ComplexVehicles",
				"VVE_BasicVehicles"
			},
			new string[2]
			{
				"VVE_CombatVehicles",
				"VVE_ComplexVehicles"
			},
			new string[2]
			{
				"VVE_AerialVehicles",
				"VVE_ComplexVehicles"
			},
			new string[2]
			{
				"FCP_Vertibird_Construction",
				"VVE_AerialVehicles"
			},
			new string[2]
			{
				"FCP_Research_Automated_Defenses",
				"GunTurrets"
			},
			new string[2]
			{
				"FCP_Research_Fabricated_Walls_And_Security",
				"FCP_Research_Wasteland_Security"
			},
			new string[2]
			{
				"FCP_Legion_Advanced_Equipment",
				"FCP_Legion_Basic_Equipment"
			},
			new string[2]
			{
				"VFED_ImperialDefenses",
				"GunTurrets"
			},
			new string[2]
			{
				"VFED_ImperialWarSolutions",
				"VFED_ImperialDefenses"
			},
			new string[2]
			{
				"ToxFiltration",
				"WaterFiltration"
			},
			new string[2]
			{
				"UltraMechtech",
				"HighMechtech;SpacerElectronics"
			},
			new string[2]
			{
				"RobCo_OS",
				"UltraMechtech"
			},
			new string[2]
			{
				"AsteroidCryoMining",
				"OrbitalTech"
			},
			new string[2]
			{
				"SpacerHygieneRecycling",
				"SewageTreatment"
			},
			new string[2]
			{
				"VRecyclingE_ComplexRecycling",
				"VRecyclingE_BasicRecycling"
			},
			new string[2]
			{
				"VFE_AdvancedBatteries",
				"VFE_AdvancedPowerSources"
			},
			new string[2]
			{
				"VFES_RepulsorTechnology",
				"StandardGravtech"
			},
			new string[2]
			{
				"VFE_Res_AdvancedHydroponics",
				"AncientHydroponicTechniques"
			},
			new string[2]
			{
				"VGE_GravshipDefenses",
				"StandardGravtech"
			},
			new string[2]
			{
				"VPE_EltexGear",
				"Devilstrand"
			},
			new string[2]
			{
				"VVE_ClassicCars",
				"VVE_BasicVehicles"
			},
			new string[2]
			{
				"VVE_SuperCars",
				"VVE_ClassicCars"
			},
			new string[2]
			{
				"VVE_OffroadJeeps",
				"VVE_BasicVehicles"
			},
			new string[2]
			{
				"VVE_Cherokee",
				"VVE_OffroadJeeps"
			},
			new string[2]
			{
				"VVE_LightArmoredVehicles",
				"VVE_CombatVehicles"
			},
			new string[2]
			{
				"VVE_BattleTanks",
				"VVE_LightArmoredVehicles"
			},
			new string[2]
			{
				"VVE_SelfpropelledArtillery",
				"VVE_BattleTanks"
			},
			new string[2]
			{
				"VVE_RocketArtillery",
				"VVE_SelfpropelledArtillery"
			},
			new string[2]
			{
				"VVE_SiegePods",
				"VVE_AerialVehicles"
			},
			new string[2]
			{
				"Machining",
				"Smithing;FIP_Production_ElectricStove"
			},
			new string[2]
			{
				"Plumbing",
				"FIP_Production_ElectricStove"
			},
			new string[2]
			{
				"SolarPanels",
				"FIP_Production_ElectricStove"
			}
		};
		foreach (string[] array2 in array)
		{
			LinkBranch(array2[0], array2[1]);
		}

		ResearchProjectDef researchProjectDef = Get("FIP_Production_AM_ADI");
		if (researchProjectDef != null)
		{
			researchProjectDef.techLevel = TechLevel.Medieval;
			LinkBranch(researchProjectDef.defName, "FIP_Production_VFET_FloorPainting");
		}

		array = new string[7][]
		{
			new string[2]
			{
				"FIP_Production_Make_Clay",
				"Clay Working"
			},
			new string[2]
			{
				"FIP_Production_PrimitiveWell",
				"Wasteland Wells"
			},
			new string[2]
			{
				"FIP_Production_PitLatrine",
				"Camp Sanitation"
			},
			new string[2]
			{
				"FIP_Production_WashBucket",
				"Personal Hygiene"
			},
			new string[2]
			{
				"FIP_Production_ASF_MeatRack",
				"Meat Preservation"
			},
			new string[2]
			{
				"FIP_Production_ASF_StoragePit",
				"Earth Stores"
			},
			new string[2]
			{
				"FIP_Production_VFET_FloorPainting",
				"Mineral Pigments"
			}
		};
		foreach (string[] array3 in array)
		{
			ResearchProjectDef researchProjectDef2 = Get(array3[0]);
			if (researchProjectDef2 != null)
			{
				researchProjectDef2.label = array3[1];
				researchProjectDef2.description = "Develop practical wasteland methods for " + array3[1].ToLowerInvariant() + ".";
			}
		}

		array = new string[4][]
		{
			new string[2]
			{
				"FIP_Production_PrimitiveWell",
				"Sanitation"
			},
			new string[2]
			{
				"FIP_Production_WashBucket",
				"Sanitation"
			},
			new string[2]
			{
				"FIP_Production_ASF_MeatRack",
				"Butchery"
			},
			new string[2]
			{
				"FIP_Production_Make_Clay",
				"Resources"
			}
		};
		foreach (string[] array4 in array)
		{
			ResearchProjectDef researchProjectDef3 = Get(array4[0]);
			if (researchProjectDef3 != null)
			{
				Roles[researchProjectDef3] = array4[1];
			}
		}

		RouteWeaponSchematics();
		ReduceRedundantParents();
		foreach (KeyValuePair<ResearchProjectDef, List<ResearchProjectDef>> pair in OriginalParents)
		{
			if (!Unlocks.TryGetValue(pair.Key, out var value) || QuestContent(pair.Key) || Anomaly(pair.Key))
			{
				continue;
			}

			foreach (ResearchProjectDef item in pair.Value.Where((ResearchProjectDef p) => (int)p.techLevel <= (int)pair.Key.techLevel && !Reaches(pair.Key, p)))
			{
				foreach (Def item2 in value.ToList())
				{
					if (item2 is ThingDef thingDef && Buildable(thingDef) && !thingDef.researchPrerequisites.Contains(item))
					{
						thingDef.researchPrerequisites.Add(item);
						Register(thingDef, new ResearchProjectDef[1] { item });
					}

					if (item2 is RecipeDef recipeDef && !Requirements(recipeDef).Contains(item))
					{
						recipeDef.researchPrerequisites = recipeDef.researchPrerequisites ?? new List<ResearchProjectDef>();
						recipeDef.researchPrerequisites.Add(item);
						Register(recipeDef, new ResearchProjectDef[1] { item });
					}
				}
			}
		}
	}

	private static void SetSemanticRoles()
	{
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
		dictionary.Add("Power", new string[9] { "Electricity", "Batteries", "GeothermalPower", "SolarPanels", "BiofuelRefining", "ToxifierGenerator", "VFE_AdvancedPowerSources", "VFE_NuclearPower", "FCP_Research_Wasteland_Wind_Turbines" });
		dictionary.Add("Crafting", new string[8] { "Smithing", "Machining", "Fabrication", "AdvancedFabrication", "MicroelectronicsBasics", "MultiAnalyzer", "SpacerElectronics", "FCP_Research_Crafting_Stations" });
		dictionary.Add("Medicine", new string[13] { "DrugProduction", "MedicineProduction", "HospitalBed", "Biosculpting", "NeuralSupercharger", "Bionics", "Prosthetics", "SpecializedLimbs", "BrainWiring", "SterileMaterials", "FertilityProcedures", "Deathrest", "HygieneBionics" });
		dictionary.Add("Genetics", new string[10] { "GeneProcessor", "Xenogermination", "GrowthVats", "Archogenetics", "MolecularAnalysis", "NeuralComputation", "FleshShaping", "HealingFactors", "SkinHardening", "CircadianInfluence" });
		dictionary.Add("Resources", new string[6] { "DeepDrilling", "GroundPenetratingScanner", "LongRangeMineralScanner", "MoisturePump", "Stonecutting", "AM_RecyclingAssembly" });
		dictionary.Add("Robotics", EraProgression.Robots);
		dictionary.Add("Agriculture", new string[4] { "Hydroponics", "AncientHydroponicTechniques", "FCP_Research_Basic_Agriculture", "FCP_Research_Advanced_Agriculture" });
		dictionary.Add("Cooking", new string[9] { "Pemmican", "FCP_Research_Food_Production", "FCP_Research_Advanced_Food_Production", "VCE_SoupCooking", "VCE_StewCooking", "VCE_Grilling", "VCE_DeepFrying", "VCE_CheeseMaking", "VCE_VegMilkExtraction" });
		dictionary.Add("Furniture", new string[9] { "MF_BasicFurniture", "MF_ModernFurniture", "MF_RoyalFurniture", "ComplexFurniture", "SpacerFurniture", "RR_Furniture", "RR_Rugs", "VFE_Res_Rugs", "CarpetMaking" });
		dictionary.Add("Transport", new string[9] { "TransportPod", "VVE_AerialVehicles", "VVE_BasicVehicles", "VVE_ComplexVehicles", "VVE_CombatVehicles", "FCP_Vertibird_Construction", "BasicGravtech", "StandardGravtech", "AdvancedGravtech" });
		dictionary.Add("Weapons", new string[7] { "Gunsmithing", "BlowbackOperation", "GasOperation", "PrecisionRifling", "MultibarrelWeapons", "ChargedShot", "CompactWeaponry" });
		dictionary.Add("Defense", new string[8] { "IEDs", "GunTurrets", "HeavyTurrets", "HunterDrones", "TurretPack", "Mortars", "HeavyBridges", "FCP_Research_Wasteland_Security" });
		foreach (KeyValuePair<string, string[]> item in dictionary)
		{
			string[] value = item.Value;
			for (int i = 0; i < value.Length; i++)
			{
				ResearchProjectDef researchProjectDef = Get(value[i]);
				if (researchProjectDef != null)
				{
					Roles[researchProjectDef] = item.Key;
				}
			}
		}
	}

	private static void ReduceRedundantParents()
	{
		foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => !QuestContent(x) && !Anomaly(x)))
		{
			List<ResearchProjectDef> parents = Parents(item);
			List<ResearchProjectDef> prerequisites = parents.Where((ResearchProjectDef p) => !parents.Any((ResearchProjectDef q) => q != p && Reaches(q, p))).ToList();
			item.prerequisites = prerequisites;
			item.hiddenPrerequisites = new List<ResearchProjectDef>();
		}
	}

	private static void RouteWeaponSchematics()
	{
		foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => x.defName.StartsWith("FCP_Research_Blueprint_") && x.techLevel == TechLevel.Industrial))
		{
			if (!Has(Source(item).ToLowerInvariant(), ".ncr", ".legion", ".bos", ".enclave"))
			{
				string text = item.defName.ToLowerInvariant();
				string text2 = null;
				if (Has(text, "minigun", "avenger", "vindicator", "autocannon", "cyberdog"))
				{
					text2 = "FIP_Production_Make_Gun_Minigun";
				}
				else if (Has(text, "machinegun", "50cal", "shouldermounted"))
				{
					text2 = "FIP_Production_Make_Gun_LMG";
				}
				else if (Has(text, "grenadelauncher", "grenademachinegun", "bazooka", "missile", "fatman", "mininuke"))
				{
					text2 = "FIP_Production_Make_Gun_IncendiaryLauncher";
				}
				else if (Has(text, "grenade", "pipebomb", "molotov"))
				{
					text2 = "IEDs";
				}
				else if (Has(text, "combatshotgun", "citykiller", "jackhammer", "riotshotgun"))
				{
					text2 = "FIP_Production_Make_Gun_ChainShotgun";
				}
				else if (Has(text, "shotgun"))
				{
					text2 = "FIP_Production_Make_Gun_PumpShotgun";
				}
				else if (Has(text, "smg"))
				{
					text2 = "FIP_Production_Make_Gun_MachinePistol";
				}
				else if (Has(text, "laser", "plasma", "multiplas", "recharger", "pulse", "gauss"))
				{
					text2 = "FCP_Research_Energy_Based_Weaponry";
				}
				else if (Has(text, "sniper", "scoped", "antimateriel", "rangemaster", "223pistol", "556pistol"))
				{
					text2 = "FIP_Production_Make_Gun_SniperRifle";
				}
				else if (Has(text, "revolver", "policepistol", "bbgun"))
				{
					text2 = "Gunsmithing";
				}
				else if (Has(text, "pistol", "deagle", "colt6520"))
				{
					text2 = "FIP_Production_Make_Gun_Revolver";
				}
				else if (Has(text, "combat", "assault", "automatic", "r91", "infiltrator", "g11", "ak112", "marksman"))
				{
					text2 = "FIP_Production_Make_Gun_AssaultRifle";
				}
				else if (Has(text, "rifle", "carbine", "repeater", "brushgun"))
				{
					text2 = "FIP_Production_Make_Gun_BoltActionRifle";
				}

				if (text2 != null)
				{
					LinkBranch(item.defName, text2);
				}
			}
		}

		LinkBranch("FCP_Research_Blueprint_10mmPistolMkII", "FCP_Research_Blueprint_10mmPistol");
		LinkBranch("FCP_Research_Blueprint_CombatShotgunMkII", "FCP_Research_Blueprint_CombatShotgun");
	}

	private static void ValidateBranchStructure()
	{
		var all = DefDatabase<ResearchProjectDef>.AllDefs.ToList();
		var children = all.ToDictionary(r => r, r => new List<ResearchProjectDef>());
		foreach (var child in all)
			foreach (var parent in Parents(child))
				if (children.TryGetValue(parent, out var list))
					list.Add(child);
		var rows = new List<string>
		{
			"Research,Label,Age,DirectChildren,Children"
		};
		foreach (var r in all)
			rows.Add(string.Join(",", new[] { r.defName, r.label, r.techLevel.ToString(), children[r].Count.ToString(), string.Join(";", children[r].Select(c => c.defName)) }.Select(Csv)));
		File.WriteAllLines(Path.Combine(FIPTechTreeMod.AuditFolder, "Branches.csv"), rows, Encoding.UTF8);
		File.WriteAllLines(Path.Combine(FIPTechTreeMod.AuditFolder, "BranchChanges.txt"), BranchChanges, Encoding.UTF8);
		var electricity = Get("Electricity");
		if (electricity == null || electricity.techLevel != TechLevel.Neolithic || !Reaches(Get("BasicMechtech"), electricity))
			throw new InvalidOperationException("Missing Tribal electricity / civilian robotics dependency");
		Log.Message("[FIP Production Tree] Branch report exported; child counts are descriptive, not a startup limit.");
	}

	internal static void Apply()
	{
		if (applied)
		{
			return;
		}

		applied = true;
		try
		{
			protectedIds = new HashSet<string>(PreservedResearch.DefNames, StringComparer.OrdinalIgnoreCase);
			ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail("AM_ADI");
			if (namedSilentFail != null)
			{
				namedSilentFail.designationCategory = null;
				if (namedSilentFail.building != null)
				{
					namedSilentFail.building.neverBuildable = true;
				}

				namedSilentFail.researchPrerequisites = new List<ResearchProjectDef>();
			}

			List<ResearchProjectDef> list = DefDatabase<ResearchProjectDef>.AllDefs.ToList();
			foreach (ResearchProjectDef item2 in list)
			{
				OriginalParents[item2] = Parents(item2);
				if (DevelopmentAuditEnabled)
					OriginalIdentity[item2] = Identity(item2);
			}

			ReadHiddenDesignators();
			foreach (ThingDef item3 in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.designationCategory?.defName == "VGE_Designer"))
			{
				Review.Add("EXCLUDED SHIP DESIGNER: " + Describe(item3) + " | scenario/gravship design catalogue, not colony construction");
			}

			List<ThingDef> list2 = (
				from x in DefDatabase<ThingDef>.AllDefs.Where(Buildable)orderby x.defName
				select x).ToList();
			foreach (ThingDef item4 in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.category == ThingCategory.Building && x.designationCategory != null && x.building != null && x.building.neverBuildable))
			{
				Review.Add("EXCLUDED NON-BUILDABLE: " + Describe(item4) + " | building.neverBuildable=true (world/ruin/ship-designer content)");
			}

			List<RecipeDef> list3 = DefDatabase<RecipeDef>.AllDefs.OrderBy((RecipeDef x) => x.defName).ToList();
			foreach (ThingDef item5 in list2)
			{
				Register(item5, item5.researchPrerequisites);
			}

			foreach (RecipeDef item6 in list3)
			{
				Register(item6, Requirements(item6));
			}

			foreach (ThingDef item7 in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.plant != null && x.plant.Sowable))
			{
				Register(item7, item7.plant.sowResearchPrerequisites);
			}

			foreach (ResearchProjectDef item8 in list.Where((ResearchProjectDef x) => !Anomaly(x)))
			{
				item8.techLevel = ResearchAge(item8);
			}

			EraProgression.ConfigureResearch(list);
			ConfigureProductionFoundations();
			ConfigureGroupedBranches(list2, list3);
			foreach (ThingDef item9 in list2)
			{
				if (QuestContent(item9))
				{
					continue;
				}

				if (item9.defName.IndexOf("LEGO", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					item9.researchPrerequisites = new List<ResearchProjectDef>
					{
						Collectibles(item9)
					};
				}

				if (item9.researchPrerequisites.NullOrEmpty())
				{
					string text = ((item9.defName == "BathMat") ? "ModernFixtures" : ((item9.defName == "ToiletStallDoor") ? "Plumbing" : ((item9.defName == "VGE_VacCheckpoint") ? "AdvancedGravtech" : null)));
					if (item9.defName == "BreadMoAM_Crosstie" || item9.defName == "BreadMoAM_Rail")
					{
						text = "BreadMoAM_AncientMiningTechniques";
					}

					ResearchProjectDef researchProjectDef = ((text == null) ? null : DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text));
					if (researchProjectDef != null)
					{
						item9.researchPrerequisites = new List<ResearchProjectDef>
						{
							researchProjectDef
						};
						Register(item9, item9.researchPrerequisites);
						continue;
					}

					TechLevel age = BuildingAge(item9);
					string text2 = Domain(item9);
					string text3 = Regex.Replace(item9.label ?? item9.defName, "\\b(small|large|medium|broad|wide|narrow|1x1|2x1|2x2|3x3)\\b|[()]", "", RegexOptions.IgnoreCase).Trim();
					if (new string[3]
					{
						"ASF_WovenBasket",
						"ASF_WovenBasketDouble",
						"ASF_WovenBasketTriple"
					}.Contains(item9.defName))
					{
						text3 = "Basket Weaving";
					}

					if (item9.designationCategory.defName == "AM_FLOOR")
					{
						text3 = "Floor Markings";
					}

					if (Source(item9).Contains("museums"))
					{
						text3 = "Museum Management";
						text2 = "Culture";
					}

					if (item9.defName == "CashRegister_CashRegister" || item9.defName == "SmallHotSpring")
					{
						text3 = "Hospitality Services";
					}

					ResearchProjectDef item = Create("Building|" + Source(item9) + "|" + age.ToString() + "|" + text2 + "|" + text3.ToLowerInvariant(), Title(text3), age, text2, item9);
					item9.researchPrerequisites = new List<ResearchProjectDef>
					{
						item
					};
				}
			}

			Dictionary<RecipeDef, List<ThingDef>> dictionary = new Dictionary<RecipeDef, List<ThingDef>>();
			foreach (ThingDef item10 in list2)
			{
				IEnumerable<RecipeDef> allRecipes = item10.AllRecipes;
				foreach (RecipeDef item11 in allRecipes ?? Enumerable.Empty<RecipeDef>())
				{
					if (!dictionary.TryGetValue(item11, out var value))
					{
						value = (dictionary[item11] = new List<ThingDef>());
					}

					if (!value.Contains(item10))
					{
						value.Add(item10);
					}
				}
			}

			foreach (RecipeDef item12 in list3)
			{
				if (!QuestContent(item12))
				{
					List<ThingDefCountClass> products = item12.products;
					if (products == null || !products.Any((ThingDefCountClass x) => QuestContent(x.thingDef)))
					{
						List<ResearchProjectDef> list5 = Requirements(item12);
						dictionary.TryGetValue(item12, out var value2);
						if (list5.Count == 0 && !item12.IsSurgery)
						{
							ResearchProjectDef researchProjectDef2 = RecipeFamily(item12, value2);
							if (researchProjectDef2 != null)
							{
								string text4 = "FIP_Production_" + Regex.Replace(item12.defName, "[^A-Za-z0-9_]", "_");
								if (text4 != researchProjectDef2.defName)
								{
									ResearchAliases[text4] = researchProjectDef2.defName;
								}

								item12.researchPrerequisite = researchProjectDef2;
								item12.researchPrerequisites = new List<ResearchProjectDef>();
								Register(item12, new ResearchProjectDef[1] { researchProjectDef2 });
								continue;
							}

							ThingDef thingDef = item12.products?.Select((ThingDefCountClass x) => x.thingDef).FirstOrDefault();
							TechLevel level = ((thingDef != null) ? ProductAge(thingDef) : TechLevel.Undefined);
							if (value2 != null && value2.Count > 0)
							{
								List<List<ResearchProjectDef>> siteReqs = value2.Select((ThingDef x) => (x.researchPrerequisites ?? new List<ResearchProjectDef>()).Distinct().ToList()).ToList();
								List<ResearchProjectDef> list6 = siteReqs[0].Where((ResearchProjectDef x) => siteReqs.All((List<ResearchProjectDef> y) => y.Contains(x))).ToList();
								TechLevel techLevel = value2.Select(BuildingAge).Min();
								if (level == TechLevel.Undefined)
								{
									level = techLevel;
								}

								if ((int)level < 2)
								{
									level = TechLevel.Neolithic;
								}

								if (list6.Count > 0 && (int)level <= (int)list6.Max((ResearchProjectDef x) => x.techLevel))
								{
									list5 = list6;
								}
								else
								{
									string role = ((thingDef == null) ? Domain(item12) : Domain(thingDef));
									ThingDef thingDef2 = (
										from x in value2
										orderby Domain(x) == role descending, Math.Abs((int)(BuildingAge(x) - level)), x.defName
										select x).First();
									if ((int)level < (int)techLevel)
									{
										level = techLevel;
									}

									string text5 = RecipeTitle(item12, thingDef, role);
									ResearchProjectDef researchProjectDef3 = Create("Recipe|" + Source(item12) + "|" + level.ToString() + "|" + text5, text5, level, role, item12);
									ResearchProjectDef researchProjectDef4 = thingDef2.researchPrerequisites?.FirstOrDefault((ResearchProjectDef x) => x.techLevel == level);
									if (researchProjectDef4 != null)
									{
										researchProjectDef3.prerequisites = new List<ResearchProjectDef>
										{
											researchProjectDef4
										};
									}

									list5.Add(researchProjectDef3);
								}
							}
							else if (thingDef != null && Buildable(thingDef))
							{
								list5 = (thingDef.researchPrerequisites ?? new List<ResearchProjectDef>()).ToList();
							}
							else if (thingDef != null)
							{
								Review.Add("RECIPE LOCATION: " + Describe(item12) + " | no player-buildable recipe user; verify custom gameplay provider before assigning research");
							}
							else
							{
								Review.Add("RECIPE WITHOUT PRODUCT: " + Describe(item12) + " | retain original custom/operation availability");
							}

							if (list5.Count > 0)
							{
								item12.researchPrerequisite = list5[0];
								item12.researchPrerequisites = list5.Skip(1).ToList();
								Register(item12, list5);
							}
						}

						continue;
					}
				}
			}

			CropProgression.Apply((ThingDef crop, TechLevel age2, string family) => Create("CropGroup|" + family, family, age2, "Agriculture", crop), delegate (RecipeDef recipe)
			{
				ResearchProjectDef researchProjectDef5 = Get("VBE_EspressoMachine");
				if (researchProjectDef5 != null)
				{
					ResearchAliases["FIP_Production_VBE_MakeCoffee"] = researchProjectDef5.defName;
					return researchProjectDef5;
				}

				return Create("CoffeeProduction", "Wasteland Coffee Production", TechLevel.Industrial, "Cooking", recipe);
			});
			string[][] array = new string[5][]
			{
				new string[2]
				{
					"TableButcher",
					"VFE_TableButcherElectric"
				},
				new string[2]
				{
					"TableStonecutter",
					"VFE_TableStonecutterElectric"
				},
				new string[2]
				{
					"DV_ClayTurningTable",
					"DV_IndustrialClayTurningTable"
				},
				new string[2]
				{
					"HandTailoringBench",
					"ElectricTailoringBench"
				},
				new string[2]
				{
					"FueledSmithy",
					"ElectricSmithy"
				}
			};
			foreach (string[] obj in array)
			{
				ThingDef namedSilentFail2 = DefDatabase<ThingDef>.GetNamedSilentFail(obj[0]);
				ThingDef namedSilentFail3 = DefDatabase<ThingDef>.GetNamedSilentFail(obj[1]);
				if (namedSilentFail2 == null || namedSilentFail3 == null || !Buildable(namedSilentFail2) || !Buildable(namedSilentFail3))
				{
					continue;
				}

				foreach (ResearchProjectDef item13 in namedSilentFail2.researchPrerequisites ?? new List<ResearchProjectDef>())
				{
					if (!namedSilentFail3.researchPrerequisites.Contains(item13))
					{
						namedSilentFail3.researchPrerequisites.Add(item13);
						Register(namedSilentFail3, new ResearchProjectDef[1] { item13 });
					}
				}
			}

			Unlocks.Clear();
			foreach (ThingDef item14 in list2)
			{
				Register(item14, item14.researchPrerequisites);
			}

			foreach (RecipeDef item15 in list3)
			{
				Register(item15, Requirements(item15));
			}

			foreach (ThingDef item16 in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.plant != null && x.plant.Sowable))
			{
				Register(item16, item16.plant.sowResearchPrerequisites);
			}

			Connect(list);
			EraProgression.ConfigureAssets(list2, list3);
			Type type = AccessTools.TypeByName("FIP.Whitespring.WhitespringIntegration");
			if (type != null)
			{
				ApplyOptionalResearch(type);
			}

			foreach (KeyValuePair<RecipeDef, List<ThingDef>> entry in dictionary.Where((KeyValuePair<RecipeDef, List<ThingDef>> x) => !QuestContent(x.Key) && !x.Key.IsSurgery))
			{
				List<ResearchProjectDef> req = Requirements(entry.Key);
				if (req.Count == 0)
				{
					continue;
				}

				foreach (ResearchProjectDef item17 in
					from x in (entry.Value[0].researchPrerequisites ?? new List<ResearchProjectDef>()).Where((ResearchProjectDef p) => entry.Value.All((ThingDef b) => b.researchPrerequisites?.Contains(p) ?? false)).ToList()
					where (int)x.techLevel > (int)req.Max((ResearchProjectDef y) => y.techLevel)select x)
				{
					entry.Key.researchPrerequisites = entry.Key.researchPrerequisites ?? new List<ResearchProjectDef>();
					if (!Requirements(entry.Key).Contains(item17))
					{
						entry.Key.researchPrerequisites.Add(item17);
					}
				}
			}

			Unlocks.Clear();
			foreach (ThingDef item18 in list2)
			{
				Register(item18, item18.researchPrerequisites);
			}

			foreach (RecipeDef item19 in list3)
			{
				Register(item19, Requirements(item19));
			}

			foreach (ThingDef item20 in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.plant != null))
			{
				Register(item20, item20.plant.sowResearchPrerequisites);
			}

			foreach (TerrainDef allDef in DefDatabase<TerrainDef>.AllDefs)
			{
				Register(allDef, allDef.researchPrerequisites);
			}

			StructureBranches();
			Layout();
			InvalidateCaches();
			if (DevelopmentAuditEnabled)
				RunDevelopmentAudit(list2, list3, dictionary);
			Log.Message("[FIP Production Tree] Complete: " + list2.Count + " buildable buildings; " + list3.Count + " recipes; " + Created.Count + " supplementary technologies. Original research identities and recipe unlocks retained; production station access normalized. Review: " + Review.Count);
		}
		catch (Exception ex)
		{
			Review.Add("BUILD FAILURE: " + ex);
			if (DevelopmentAuditEnabled)
				Export();
			Log.Error("[FIP Production Tree] Build failed: " + ex);
		}
		finally
		{
			if (DevelopmentAuditEnabled)
			{
				LongEventHandler.ExecuteWhenFinished(Root.Shutdown);
			}
		}
	}

	private static bool Buildable(ThingDef d)
	{
		if (d.category == ThingCategory.Building && d.designationCategory != null && d.designationCategory.defName != "VGE_Designer" && d.BuildableByPlayer)
		{
			BuildingProperties building = d.building;
			if ((building == null || !building.neverBuildable) && !HiddenBuildings.Contains(d.defName) && !d.IsBlueprint)
			{
				return !d.IsFrame;
			}
		}

		return false;
	}

	private static void ReadHiddenDesignators()
	{
		string[] array = new string[2]
		{
			"VEF.Buildings.HiddenDesignatorsDef",
			"VFECore.HiddenDesignatorsDef"
		};
		foreach (string text in array)
		{
			Type type = AccessTools.TypeByName(text);
			if (type == null || !(typeof(DefDatabase<>).MakeGenericType(type).GetProperty("AllDefs").GetValue(null, null)is IEnumerable enumerable))
			{
				continue;
			}

			foreach (object item in enumerable)
			{
				if (!(AccessTools.Field(type, "hiddenDesignators")?.GetValue(item)is IEnumerable enumerable2))
				{
					continue;
				}

				foreach (object item2 in enumerable2)
				{
					string text2 = ((item2 is Def def) ? def.defName : (item2 as string));
					if (!string.IsNullOrEmpty(text2))
					{
						HiddenBuildings.Add(text2);
						Review.Add("EXCLUDED HIDDEN DESIGNATOR: " + text2 + " | " + text);
					}
				}
			}
		}
	}

	private static List<ResearchProjectDef> Requirements(RecipeDef d)
	{
		List<ResearchProjectDef> first = d.researchPrerequisites ?? new List<ResearchProjectDef>();
		IEnumerable<ResearchProjectDef> second;
		if (d.researchPrerequisite != null)
		{
			IEnumerable<ResearchProjectDef> enumerable = new ResearchProjectDef[1]
			{
				d.researchPrerequisite
			};
			second = enumerable;
		}
		else
		{
			second = Enumerable.Empty<ResearchProjectDef>();
		}

		return (
			from x in first.Concat(second)
			where x != null
			select x).Distinct().ToList();
	}

	private static List<ResearchProjectDef> Parents(ResearchProjectDef d)
	{
		return (
			from x in (d.prerequisites ?? new List<ResearchProjectDef>()).Concat(d.hiddenPrerequisites ?? new List<ResearchProjectDef>())
			where x != null
			select x).Distinct().ToList();
	}

	private static bool Anomaly(ResearchProjectDef d)
	{
		if (d.knowledgeCategory == null && !(d.knowledgeCost > 0f))
		{
			return d.defName.StartsWith("Anomaly", StringComparison.OrdinalIgnoreCase);
		}

		return true;
	}

	private static string Source(Def d)
	{
		return d.modContentPack?.PackageId ?? "unknown";
	}

	private static bool QuestContent(Def d)
	{
		if (!Source(d).StartsWith("vanillaquestsexpanded.", StringComparison.OrdinalIgnoreCase) && !d.defName.StartsWith("VQE_", StringComparison.OrdinalIgnoreCase) && !d.defName.StartsWith("VQEA_", StringComparison.OrdinalIgnoreCase) && !d.defName.StartsWith("Make_VQE_", StringComparison.OrdinalIgnoreCase))
		{
			return d.defName.StartsWith("Make_VQEA_", StringComparison.OrdinalIgnoreCase);
		}

		return true;
	}

	private static string Describe(Def d)
	{
		return d.defName + " | " + d.label + " | " + Source(d);
	}

	private static string Text(Def d)
	{
		return (d.defName + " " + d.label + " " + Source(d)).ToLowerInvariant();
	}

	private static bool Has(string text, params string[] values)
	{
		return values.Any(text.Contains);
	}

	private static string Title(string text)
	{
		return CultureInfo.InvariantCulture.TextInfo.ToTitleCase((text ?? "Unknown Technology").Trim());
	}

	private static bool Special(ResearchProjectDef d)
	{
		if (!protectedIds.Contains(d.defName) && !Source(d).StartsWith("fip.", StringComparison.OrdinalIgnoreCase) && !d.defName.StartsWith("FCP_", StringComparison.OrdinalIgnoreCase) && !d.defName.StartsWith("VFET_", StringComparison.OrdinalIgnoreCase))
		{
			return Anomaly(d);
		}

		return true;
	}

	private static TechLevel FactionAge(string t)
	{
		if (Has(t, "enclave", "power_armor", "power armor", "powerarmor"))
		{
			return TechLevel.Ultra;
		}

		if (Has(t, "brotherhood", "bos_", "_bos", "laser", "plasma", "gauss"))
		{
			return TechLevel.Spacer;
		}

		if (Has(t, "ncr", "legion", "markedmen", "marked_men", "marked men"))
		{
			return TechLevel.Industrial;
		}

		if (Has(t, "raider", "slaver", "ghoul", "childrenofatom", "children_of_atom", "followers"))
		{
			return TechLevel.Medieval;
		}

		if (Has(t, "greatkhan", "great_khan", "whiteleg", "white_leg", "tribal", "wastelander"))
		{
			return TechLevel.Neolithic;
		}

		return TechLevel.Undefined;
	}

	private static TechLevel ProductAge(ThingDef d)
	{
		if (EraProgression.MinimumAge(d) != TechLevel.Undefined)
		{
			return EraProgression.MinimumAge(d);
		}

		TechLevel techLevel = FactionAge(Text(d));
		if (techLevel != TechLevel.Undefined && (d.IsWeapon || d.IsApparel))
		{
			return techLevel;
		}

		string text = (d.defName + " " + d.label).ToLowerInvariant();
		if (Has(text, "archotech"))
		{
			return TechLevel.Archotech;
		}

		if (Has(text, "genome", "xenogerm", "genepack", "bionic"))
		{
			return TechLevel.Spacer;
		}

		if ((int)d.techLevel >= 2)
		{
			return d.techLevel;
		}

		return TechLevel.Undefined;
	}

	private static TechLevel ResearchAge(ResearchProjectDef d)
	{
		if (d.defName == "NobleApparel" || d.defName == "RoyalApparel" || d.defName == "ComplexClothing")
		{
			return TechLevel.Medieval;
		}

		if (QuestContent(d))
		{
			return d.techLevel;
		}

		if (d.defName.StartsWith("VFET_"))
		{
			return d.techLevel;
		}

		if (d.defName == "Stonecutting")
		{
			return TechLevel.Neolithic;
		}

		string text = Text(d);
		TechLevel techLevel = FactionAge(text);
		if (techLevel != TechLevel.Undefined && Has(text, "fcp", "equipment", "armor", "weapon"))
		{
			return techLevel;
		}

		if (Unlocks.TryGetValue(d, out var value))
		{
			List<TechLevel> list = (
				from x in value.OfType<RecipeDef>().SelectMany((RecipeDef x) => x.products ?? new List<ThingDefCountClass>())select x.thingDef into x
					where x.IsWeapon || x.IsApparel
					select FactionAge(Text(x))into x
						where x != TechLevel.Undefined
						select x).ToList();
			if (list.Count > 0 && list.Distinct().Count() == 1)
			{
				return list[0];
			}
		}

		if (Has(text, "latrine", "basic hygiene", "wind_turbine", "wind turbine", "watermill"))
		{
			return TechLevel.Neolithic;
		}

		if (Has(text, "makeshift_weapon", "makeshift weapon"))
		{
			return TechLevel.Medieval;
		}

		if (Has(text, "electricity", "refriger", "airconditioning", "solar", "microelectron", "machining"))
		{
			return TechLevel.Industrial;
		}

		if ((int)d.techLevel >= 2)
		{
			return d.techLevel;
		}

		return TechLevel.Industrial;
	}

	private static TechLevel BuildingAge(ThingDef d)
	{
		if (EraProgression.MinimumAge(d) != TechLevel.Undefined)
		{
			return EraProgression.MinimumAge(d);
		}

		if (!d.researchPrerequisites.NullOrEmpty())
		{
			return d.researchPrerequisites.Max((ResearchProjectDef x) => x.techLevel);
		}

		string text = Text(d);
		if (broadHospitality(d))
		{
			return TechLevel.Industrial;
		}

		if (d.defName == "HorseshoesPin")
		{
			return TechLevel.Neolithic;
		}

		if (Source(d) == "adaptive.primitivestorage")
		{
			return TechLevel.Neolithic;
		}

		if (d.defName.StartsWith("VFET_"))
		{
			return TechLevel.Neolithic;
		}

		if (Has(text, "sleeping spot", "gathering spot", "meditation spot", "marriage spot", "ritual spot", "caravan hitching", "grave", "rustic rug", "totemic slab", "animalist slab", "rune stone", "shrine", "burn pit", "water tub", "litter box"))
		{
			return TechLevel.Neolithic;
		}

		if (Has(text, "chemfuel stove"))
		{
			return TechLevel.Medieval;
		}

		if (d.designationCategory?.defName == "AM_FLOOR")
		{
			return TechLevel.Neolithic;
		}

		if (d.defName == "DV_BasicClayWall" || d.defName == "DV_CobbClayWall")
		{
			return TechLevel.Neolithic;
		}

		if (Has(text, "destroyed", "wreck", "ruined", "broken"))
		{
			Review.Add("BUILDABILITY: " + Describe(d) + " | has architect menu and BuildableByPlayer; verify intentional ruined variant");
		}

		if (Has(text, "latrine", "well", "wind turbine", "wind_turbine", "watermill", "craftingspot", "crafting spot", "butcher spot", "campfire", "clay forming"))
		{
			return TechLevel.Neolithic;
		}

		if (Has(text, "laser", "plasma", "bionic", "genom", "genetic", "reactor"))
		{
			return TechLevel.Spacer;
		}

		if (Has(text, "archotech"))
		{
			return TechLevel.Archotech;
		}

		if (d.comps != null && d.comps.Any((CompProperties x) => x is CompProperties_Power))
		{
			return TechLevel.Industrial;
		}

		if (Has(text, "refriger", "freezer", "cooler", "solar", "electric", "sprinkler"))
		{
			return TechLevel.Industrial;
		}

		if ((int)d.techLevel >= 2)
		{
			return d.techLevel;
		}

		Review.Add("BUILDING AGE: " + Describe(d) + " | no original research or techLevel; provisional Settler project");
		return TechLevel.Industrial;
	}

	private static string Domain(Def d)
	{
		if (d is ResearchProjectDef key)
		{
			if (Roles.TryGetValue(key, out var value))
			{
				return value;
			}

			if (Unlocks.TryGetValue(key, out var value2))
			{
				value = (
					from x in value2.Select(Domain)
					where x != "General"
					group x by x into x
						orderby x.Count()descending, x.Key
						select x.Key).FirstOrDefault();
				if (value != null)
				{
					return value;
				}
			}
		}

		if (d is RecipeDef recipeDef)
		{
			List<ThingDefCountClass> products = recipeDef.products;
			if (products != null && products.Count > 0)
			{
				return Domain(recipeDef.products[0].thingDef);
			}
		}

		string text = (d.defName + " " + d.label).ToLowerInvariant();
		if (d is ThingDef thingDef)
		{
			if (thingDef.designationCategory?.defName == "AM_FLOOR")
			{
				return "Construction";
			}

			if (thingDef.IsWeapon)
			{
				return "Weapons";
			}

			if (thingDef.IsApparel)
			{
				return "Tailoring";
			}

			if (thingDef.plant != null)
			{
				return "Agriculture";
			}

			if (thingDef.IsIngestible && thingDef.ingestible != null && !thingDef.IsDrug)
			{
				return "Cooking";
			}

			if (Has(text, "meatrack", "meat rack"))
			{
				return "Butchery";
			}

			if (Has(text, "patientlanding", "holding spot", "holdingspot"))
			{
				return "Medicine";
			}

			if (Has(text, "outpostdelivery", "landingbeacon", "caravanpacking"))
			{
				return "Transport";
			}

			if (Has(text, "slab", "shrine", "obelisk", "statue"))
			{
				return "Culture";
			}

			if (Has(text, "rug"))
			{
				return "Furniture";
			}
		}

		if (Has(text, "genetic", "genom", "xenogerm", "genepack") || Regex.IsMatch(text, "\\bgene\\b"))
		{
			return "Genetics";
		}

		if (Has(text, "butcher"))
		{
			return "Butchery";
		}

		if (Has(text, "brew", "ferment", "distill"))
		{
			return "Brewing";
		}

		if (Has(text, "hygiene", "latrine", "sewage", "plumb", "toilet", "bath", "boiler", "waterpipe"))
		{
			return "Sanitation";
		}

		if (Has(text, "cook", "meal", "stove", "oven", "kitchen", "grill", "fish"))
		{
			return "Cooking";
		}

		if (Has(text, "sprinkler", "farm", "grow", "hydropon", "irrigation", "agricultur", "cultivat"))
		{
			return "Agriculture";
		}

		if (Has(text, "robot", "mechtech", "robco", "mechanoid"))
		{
			return "Robotics";
		}

		if (Has(text, "turret", "laserbeam", "missile", "defense", "trap", "fence", "embrasure"))
		{
			return "Defense";
		}

		if (Has(text, "rifle", "pistol", "gun", "ammo", "weapon"))
		{
			return "Weapons";
		}

		if (Has(text, "tailor", "cloth", "leather", "weav", "sew", "armor"))
		{
			return "Tailoring";
		}

		if (Has(text, "medic", "hospital", "bionic", "prosthe", "implant", "surgery"))
		{
			return "Medicine";
		}

		if (Has(text, "chem", "drug", "refin", "fuel"))
		{
			return "Chemistry";
		}

		if (Has(text, "power", "electric", "generator", "battery", "cable", "light", "lamp", "reactor"))
		{
			return "Power";
		}

		if (Has(text, "wall", "door", "floor", "bridge", "roof", "construction", "column"))
		{
			return "Construction";
		}

		if (Has(text, "bed", "chair", "shelf", "storage", "cabinet", "furniture"))
		{
			return "Furniture";
		}

		if (Has(text, "mine", "drill", "quarry", "stone", "wood", "smelt"))
		{
			return "Resources";
		}

		if (Has(text, "vehicle", "transport", "grav", "ship", "train"))
		{
			return "Transport";
		}

		if (Has(text, "art", "music", "recreation", "ritual", "sculpt", "spire", "pedestal"))
		{
			return "Culture";
		}

		if (Has(text, "bench", "table", "craft", "forge", "clay", "pottery"))
		{
			return "Crafting";
		}

		return "General";
	}

	private static bool broadHospitality(Def d)
	{
		if (!Source(d).Contains("museums") && !(d.defName == "CashRegister_CashRegister"))
		{
			return d.defName == "SmallHotSpring";
		}

		return true;
	}

	private static string RecipeTitle(RecipeDef r, ThingDef product, string domain)
	{
		if (product == null)
		{
			return Title(r.label);
		}

		if (product.IsWeapon || product.IsApparel)
		{
			return Title(product.label) + " Production";
		}

		if (domain == "Cooking")
		{
			return Title(product.label) + " Preparation";
		}

		return Title(product.label) + " Production";
	}

	private static ResearchProjectDef Create(string key, string label, TechLevel age, string domain, Def asset)
	{
		if (!Created.TryGetValue(key, out var value))
		{
			string defName = "FIP_Production_" + Regex.Replace(asset.defName, "[^A-Za-z0-9_]", "_");
			if (label == "Floor Markings")
			{
				defName = "FIP_Production_AM_ADI";
			}

			value = new ResearchProjectDef
			{
				defName = defName,
				label = label,
				description = "Develop the tools and methods for " + label.ToLowerInvariant() + ".",
				techLevel = age,
				baseCost = 300f + (float)Math.Max(0, Array.IndexOf(Ages, age)) * 450f,
				modContentPack = FIPTechTreeMod.ContentPack,
				tab = DefDatabase<ResearchTabDef>.GetNamedSilentFail("Main"),
				prerequisites = new List<ResearchProjectDef>(),
				hiddenPrerequisites = new List<ResearchProjectDef>(),
				requiredResearchFacilities = new List<ThingDef>(),
				tags = new List<ResearchProjectTagDef>(),
				heldByFactionCategoryTags = new List<string>(),
				customUnlockTexts = new List<string>()
			};
			value.PostLoad();
			value.ResolveReferences();
			DefDatabase<ResearchProjectDef>.Add(value);
			Created.Add(key, value);
			Roles[value] = domain;
		}

		Register(asset, new ResearchProjectDef[1] { value });
		return value;
	}

	private static void Register(Def asset, IEnumerable<ResearchProjectDef> research)
	{
		foreach (ResearchProjectDef item in research ?? Enumerable.Empty<ResearchProjectDef>())
		{
			if (item != null)
			{
				if (!Unlocks.TryGetValue(item, out var value))
				{
					value = (Unlocks[item] = new List<Def>());
				}

				if (!value.Contains(asset))
				{
					value.Add(asset);
				}
			}
		}
	}

	private static ResearchProjectDef Get(string id)
	{
		return DefDatabase<ResearchProjectDef>.GetNamedSilentFail(id);
	}

	private static void SetParent(ResearchProjectDef r, ResearchProjectDef parent)
	{
		if (r != null && parent != null && r != parent && !Reaches(parent, r))
		{
			r.prerequisites = new List<ResearchProjectDef>
			{
				parent
			};
			r.hiddenPrerequisites = new List<ResearchProjectDef>();
		}
	}

	private static void ConfigureProductionFoundations()
	{
		ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail("CraftingSpot");
		if (namedSilentFail != null && Get("VFET_Fire") != null)
		{
			namedSilentFail.researchPrerequisites = new List<ResearchProjectDef>
			{
				Get("VFET_Fire")
			};
			ResearchAliases["FIP_Production_CraftingSpot"] = "VFET_Fire";
		}

		ResearchProjectDef researchProjectDef = Get("FCP_Research_Wasteland_Wind_Turbines");
		if (researchProjectDef != null)
		{
			researchProjectDef.techLevel = TechLevel.Neolithic;
			SetParent(researchProjectDef, Get("VFET_Fire"));
			string[] array = new string[2]
			{
				"WindTurbine",
				"PowerConduit"
			};
			for (int i = 0; i < array.Length; i++)
			{
				ThingDef namedSilentFail2 = DefDatabase<ThingDef>.GetNamedSilentFail(array[i]);
				if (namedSilentFail2 != null)
				{
					namedSilentFail2.researchPrerequisites = new List<ResearchProjectDef>
					{
						researchProjectDef
					};
				}
			}
		}

		ThingDef namedSilentFail3 = DefDatabase<ThingDef>.GetNamedSilentFail("FCP_Production_Simple_Weapons_Workbench");
		if (namedSilentFail3 != null && Get("FCP_Research_Makeshift_Weapons") != null)
		{
			namedSilentFail3.researchPrerequisites = new List<ResearchProjectDef>
			{
				Get("FCP_Research_Makeshift_Weapons")
			};
		}

		ResearchProjectDef researchProjectDef2 = Get("FCP_Research_Apparel_Production");
		if (researchProjectDef2 != null)
		{
			researchProjectDef2.techLevel = TechLevel.Neolithic;
			SetParent(researchProjectDef2, Get("VFET_Tribalwear"));
			string[] array = new string[4]
			{
				"FCP_Research_CasualWear",
				"FCP_Research_MilitaryUniforms",
				"FCP_Research_Great_Khan_Armory",
				"ComplexClothing"
			};
			for (int i = 0; i < array.Length; i++)
			{
				SetParent(Get(array[i]), researchProjectDef2);
			}
		}

		ThingDef namedSilentFail4 = DefDatabase<ThingDef>.GetNamedSilentFail("FueledStove");
		if (namedSilentFail4 != null)
		{
			ResearchProjectDef researchProjectDef3 = Create("Cooking|Hearth", "Hearth Cooking", TechLevel.Neolithic, "Cooking", namedSilentFail4);
			researchProjectDef3.baseCost = 350f;
			SetParent(researchProjectDef3, Get("VFET_Fire"));
			namedSilentFail4.researchPrerequisites = new List<ResearchProjectDef>
			{
				researchProjectDef3
			};
		}

		ThingDef namedSilentFail5 = DefDatabase<ThingDef>.GetNamedSilentFail("TableButcher");
		if (namedSilentFail5 != null)
		{
			ResearchProjectDef researchProjectDef4 = Create("Butchery|Table", "Butchery", TechLevel.Neolithic, "Butchery", namedSilentFail5);
			researchProjectDef4.baseCost = 300f;
			SetParent(researchProjectDef4, Get("VFET_Hunting"));
			namedSilentFail5.researchPrerequisites = new List<ResearchProjectDef>
			{
				researchProjectDef4
			};
		}
	}

	private static ResearchProjectDef CookingTier(int tier, RecipeDef recipe)
	{
		if (tier == 0)
		{
			return Get("FIP_Production_FueledStove") ?? Get("VFET_Fire");
		}

		string[] array = new string[4]
		{
			"Hearth Cooking",
			"Homestead Cuisine",
			"Wasteland Feasts",
			"Gourmet Cuisine"
		};
		TechLevel[] array2 = new TechLevel[4]
		{
			TechLevel.Neolithic,
			TechLevel.Neolithic,
			TechLevel.Medieval,
			TechLevel.Industrial
		};
		RecipeDef asset = DefDatabase<RecipeDef>.GetNamedSilentFail((new string[4] { "", "CookMealFine", "CookMealLavish", "VCE_CookMealGourmet" })[tier]) ?? recipe;
		ResearchProjectDef researchProjectDef = Create("Cooking|Tier" + tier, array[tier], array2[tier], "Cooking", asset);
		researchProjectDef.baseCost = tier switch
		{
			2 => 1000f,
			1 => 600f,
			_ => 1500f,
		};
		ResearchProjectDef parent = CookingTier(tier - 1, recipe);
		SetParent(researchProjectDef, parent);
		Register(recipe, new ResearchProjectDef[1] { researchProjectDef });
		return researchProjectDef;
	}

	private static ResearchProjectDef RecipeFamily(RecipeDef r, List<ThingDef> users)
	{
		string defName = r.defName;
		if (defName.StartsWith("Burn", StringComparison.OrdinalIgnoreCase))
		{
			return Get("VFET_Fire");
		}

		switch (defName)
		{
			case "Make_VFET_Chunk":
				return Get("VFET_Mining");
			case "ButcherCorpseFlesh":
			case "Make_Kibble":
			case "VCE_Make_Kibble_Moss":
			case "VCE_MakeHumanSurimi":
				return Get("VFET_Hunting");
			case "Aqua_Make_FishFood":
				return Get("Fishing");
			default:
				if (defName.IndexOf("LEGO", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return Collectibles(r);
				}

				if (defName.StartsWith("CookMealNutrientPaste"))
				{
					return Get("NutrientPaste");
				}

				if (defName.StartsWith("CookMealSimple"))
				{
					return Get("VFET_Fire");
				}

				if (defName.StartsWith("CookMealFine") || defName.StartsWith("CookMealLavish") || defName.StartsWith("VCE_CookBake") || defName.StartsWith("VCE_CookDessert") || defName == "VCE_CookMealGourmet")
				{
					return CookingTier(defName.Contains("Gourmet") ? 3 : (defName.Contains("Lavish") ? 2 : (defName.Contains("Fine") ? 1 : 0)), r);
				}

				if (defName.StartsWith("Make_BabyFood") || defName == "FIP_MillRazorgrain" || defName == "GR_ExtractMilkFromMilks")
				{
					return CookingTier(0, r);
				}

				if (defName.StartsWith("FCP_Cook_") && users != null && users.Count > 0 && users.All((ThingDef x) => x.defName.StartsWith("FCP_Production_Cooking_Station_")))
				{
					return Get(users.Any((ThingDef x) => x.defName.Contains("Fueled_")) ? "FCP_Research_Food_Production" : "FCP_Research_Advanced_Food_Production");
				}

				return null;
		}
	}

	private static ResearchProjectDef Collectibles(Def asset)
	{
		Def asset2 = DefDatabase<RecipeDef>.GetNamedSilentFail("Make_LEGO_Palace_Accomplish") ?? asset;
		ResearchProjectDef researchProjectDef = Create("Collectibles|LEGO", "Pre-War Model Collecting", TechLevel.Ultra, "Culture", asset2);
		SetParent(researchProjectDef, Get("SpacerFurniture"));
		Register(asset, new ResearchProjectDef[1] { researchProjectDef });
		return researchProjectDef;
	}

	private static ResearchProjectDef Find(TechLevel age, string domain, ResearchProjectDef except = null)
	{
		string[] source;
		if (age == TechLevel.Neolithic)
		{
			object obj;
			switch (domain)
			{
				default:
					obj = new string[0];
					break;
				case "Resources":
				case "Construction":
					obj = new string[1]
					{
						"Stonecutting"
					};
					break;
				case "Brewing":
					obj = new string[1]
					{
						"Brewing"
					};
					break;
				case "Furniture":
					obj = new string[1]
					{
						"MF_BasicFurniture"
					};
					break;
				case "Power":
					obj = new string[2]
					{
						"FCP_Research_Wasteland_Wind_Turbines",
						"WatermillGenerator"
					};
					break;
				case "Agriculture":
					obj = new string[1]
					{
						"FCP_Research_Basic_Agriculture"
					};
					break;
				case "Butchery":
					obj = new string[1]
					{
						"FIP_Production_TableButcher"
					};
					break;
				case "Cooking":
					obj = new string[2]
					{
						"FIP_Production_FueledStove",
						"Pemmican"
					};
					break;
				case "Tailoring":
					obj = new string[1]
					{
						"FCP_Research_Apparel_Production"
					};
					break;
			}

			source = (string[])obj;
		}
		else if (age == TechLevel.Medieval)
		{
			object obj2;
			switch (domain)
			{
				default:
					obj2 = new string[0];
					break;
				case "Weapons":
				case "Defense":
				case "Crafting":
				case "Resources":
					obj2 = new string[1]
					{
						"Smithing"
					};
					break;
				case "Brewing":
					obj2 = new string[1]
					{
						"VBE_LiquorBrewing"
					};
					break;
				case "Furniture":
				case "Culture":
					obj2 = new string[1]
					{
						"ComplexFurniture"
					};
					break;
				case "Tailoring":
					obj2 = new string[1]
					{
						"ComplexClothing"
					};
					break;
			}

			source = (string[])obj2;
		}
		else if (age == TechLevel.Industrial)
		{
			object obj3;
			switch (domain)
			{
				default:
					obj3 = new string[1]
					{
						"Machining"
					};
					break;
				case "Genetics":
					obj3 = new string[1]
					{
						"Xenogermination"
					};
					break;
				case "Tailoring":
					obj3 = new string[1]
					{
						"FCP_Research_Armor_Production"
					};
					break;
				case "Robotics":
					obj3 = new string[1]
					{
						"HighMechtech"
					};
					break;
				case "Furniture":
				case "Culture":
					obj3 = new string[1]
					{
						"MF_ModernFurniture"
					};
					break;
				case "Medicine":
				case "Chemistry":
					obj3 = new string[1]
					{
						"DrugProduction"
					};
					break;
				case "Agriculture":
					obj3 = new string[1]
					{
						"Hydroponics"
					};
					break;
				case "Cooking":
				case "Butchery":
					obj3 = new string[1]
					{
						"FCP_Research_Food_Production"
					};
					break;
				case "Power":
				case "Sanitation":
					obj3 = new string[1]
					{
						"FIP_Production_ElectricStove"
					};
					break;
			}

			source = (string[])obj3;
		}
		else if (age != TechLevel.Spacer)
		{
			source = ((age != TechLevel.Ultra) ? new string[0] : ((!(domain == "Robotics")) ? ((!(domain == "Transport")) ? new string[0] : new string[1]
			{
				"AdvancedGravtech"
			}

			) : new string[1]
			{
				"RobCo_OS"
			}

			));
		}
		else
		{
			object obj4;
			switch (domain)
			{
				default:
					obj4 = new string[1]
					{
						"SpacerElectronics"
					};
					break;
				case "Robotics":
					obj4 = new string[1]
					{
						"UltraMechtech"
					};
					break;
				case "Medicine":
				case "Genetics":
					obj4 = new string[1]
					{
						"Bionics"
					};
					break;
				case "Transport":
				case "Construction":
					obj4 = new string[1]
					{
						"BasicGravtech"
					};
					break;
				case "Agriculture":
					obj4 = new string[1]
					{
						"TreeSowing"
					};
					break;
				case "Furniture":
				case "Culture":
					obj4 = new string[1]
					{
						"SpacerFurniture"
					};
					break;
			}

			source = (string[])obj4;
		}

		ResearchProjectDef researchProjectDef = source.Select(Get).FirstOrDefault((ResearchProjectDef x) => x != null && x.techLevel == age);
		if (researchProjectDef == except || researchProjectDef == null || Reaches(researchProjectDef, except))
		{
			return null;
		}

		return researchProjectDef;
	}

	private static bool Reaches(ResearchProjectDef from, ResearchProjectDef target, HashSet<ResearchProjectDef> seen = null)
	{
		if (from == target)
		{
			return true;
		}

		if (seen == null)
		{
			seen = new HashSet<ResearchProjectDef>();
		}

		if (seen.Add(from))
		{
			return Parents(from).Any((ResearchProjectDef x) => Reaches(x, target, seen));
		}

		return false;
	}

	private static void Connect(List<ResearchProjectDef> original)
	{
		List<ResearchProjectDef> list = (
			from x in DefDatabase<ResearchProjectDef>.AllDefs
			where !Anomaly(x)orderby x.techLevel, x.defName
			select x).ToList();
		foreach (ResearchProjectDef r in original.Where((ResearchProjectDef x) => !Anomaly(x) && !QuestContent(x) && !x.defName.StartsWith("VFET_")))
		{
			List<ResearchProjectDef> list2 = (
				from x in Parents(r)
				where x != null && (r.techLevel == x.techLevel || r.techLevel - x.techLevel == 1)select x).ToList();
			foreach (ResearchProjectDef item in Parents(r).Except(list2).ToList())
			{
				if ((int)item.techLevel < (int)r.techLevel && Unlocks.TryGetValue(r, out var value))
				{
					foreach (Def item2 in value)
					{
						if (item2 is ThingDef thingDef && Buildable(thingDef) && !thingDef.researchPrerequisites.Contains(item))
						{
							thingDef.researchPrerequisites.Add(item);
						}

						if (item2 is RecipeDef recipeDef)
						{
							recipeDef.researchPrerequisites = recipeDef.researchPrerequisites ?? new List<ResearchProjectDef>();
							if (!Requirements(recipeDef).Contains(item))
							{
								recipeDef.researchPrerequisites.Add(item);
							}
						}
					}
				}

				Review.Add("EDGE REPLACED: " + item.defName + " -> " + r.defName + " | original unlock condition retained on contents");
			}

			r.prerequisites = list2;
			r.hiddenPrerequisites = new List<ResearchProjectDef>();
		}

		foreach (ResearchProjectDef item3 in list)
		{
			if (Created.Values.Contains(item3) && Unlocks.TryGetValue(item3, out var value2))
			{
				string text = (value2.Any((Def x) => x.defName == "HorseshoesPin") ? "VFET_Culture" : (value2.Any((Def x) => Source(x).Contains("museums")) ? "MF_ModernFurniture" : (value2.Any((Def x) => x.defName == "SmallHotSpring") ? "HotTubs" : (value2.Any((Def x) => x.defName == "CashRegister_CashRegister") ? "MicroelectronicsBasics" : null))));
				ResearchProjectDef researchProjectDef = ((text == null) ? null : DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text));
				if (researchProjectDef != null && !Reaches(researchProjectDef, item3))
				{
					item3.prerequisites = new List<ResearchProjectDef>
					{
						researchProjectDef
					};
					continue;
				}
			}

			if (QuestContent(item3) || item3.defName.StartsWith("VFET_") || Parents(item3).Count > 0)
			{
				continue;
			}

			string text2 = Domain(item3);
			ResearchProjectDef researchProjectDef2 = Find(item3.techLevel, text2, item3);
			if (researchProjectDef2 == null || Reaches(researchProjectDef2, item3))
			{
				researchProjectDef2 = null;
			}

			if (researchProjectDef2 == null && (int)item3.techLevel <= 2)
			{
				researchProjectDef2 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text2 switch
				{
					"Butchery" => "VFET_Hunting",
					"Resources" => "VFET_Mining",
					"Weapons" => "VFET_Weapons",
					"Tailoring" => "VFET_Tribalwear",
					"Culture" => "VFET_Culture",
					"Furniture" => "VFET_Furniture",
					"Construction" => "VFET_Construction",
					"Medicine" => "VFET_Medicine",
					"Agriculture" => "VFET_Cultivation",
					_ => "VFET_Fire",
				});
			}

			if (researchProjectDef2 == null)
			{
				int num = Array.IndexOf(Ages, item3.techLevel);
				if (num > 0)
				{
					researchProjectDef2 = Find(Ages[num - 1], text2);
				}
			}

			if (researchProjectDef2 == null)
			{
				string text3 = ((item3.techLevel == TechLevel.Medieval) ? "Stonecutting" : ((item3.techLevel == TechLevel.Industrial) ? "Smithing" : ((item3.techLevel == TechLevel.Spacer) ? "MicroelectronicsBasics" : ((item3.techLevel == TechLevel.Ultra) ? "Fabrication" : null))));
				ResearchProjectDef researchProjectDef3 = ((text3 == null) ? null : DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text3));
				if (researchProjectDef3 != null && researchProjectDef3 != item3 && Math.Abs((int)(researchProjectDef3.techLevel - item3.techLevel)) <= 1)
				{
					researchProjectDef2 = researchProjectDef3;
				}
			}

			if (researchProjectDef2 != null && !Reaches(researchProjectDef2, item3))
			{
				item3.prerequisites = new List<ResearchProjectDef>
				{
					researchProjectDef2
				};
			}
			else
			{
				Review.Add("RESEARCH ROOT: " + Describe(item3) + " | no justified same/adjacent-age parent");
			}
		}
	}

	private static void Layout()
	{
		foreach (var item in
			from x in DefDatabase<ResearchProjectDef>.AllDefs
			where !Anomaly(x) && !x.defName.StartsWith("VFET_")group x by new
			{
				techLevel = x.techLevel,
				Role = Domain(x)
			}

		)
		{
			int num = 0;
			int num2 = Math.Max(0, Array.IndexOf(Ages, item.Key.techLevel));
			int num3 = Math.Max(0, Array.IndexOf(Domains, item.Key.Role));
			foreach (ResearchProjectDef item2 in item.OrderBy((ResearchProjectDef x) => x.defName))
			{
				if (Created.Values.Contains(item2) && Unlocks[item2].All((Def x) => x is RecipeDef) && Parents(item2).Count == 1 && Parents(item2)[0].techLevel == item2.techLevel)
				{
					item2.researchViewX = (item2.researchViewY = 0f);
					continue;
				}

				item2.researchViewX = 10000f + (float)num2 * 100f + (float)(num % 5) * 13f;
				item2.researchViewY = 10000f + (float)num3 * 30f + (float)(num / 5) * 5f;
				num++;
			}
		}
	}

	private static void ValidateProductionLogic(List<ThingDef> buildings, List<RecipeDef> recipes, Dictionary<RecipeDef, List<ThingDef>> stations)
	{
		ThingDef namedSilentFail = DefDatabase<ThingDef>.GetNamedSilentFail("AM_ADI");
		if (namedSilentFail != null && (namedSilentFail.designationCategory != null || Buildable(namedSilentFail)))
		{
			throw new InvalidOperationException("ADI is still buildable");
		}

		ResearchProjectDef researchProjectDef = Get("FCP_Research_Apparel_Production");
		if (researchProjectDef != null)
		{
			string[] array = new string[3]
			{
				"FCP_Research_CasualWear",
				"FCP_Research_Great_Khan_Armory",
				"FCP_Research_MilitaryUniforms"
			};
			foreach (string text in array)
			{
				ResearchProjectDef researchProjectDef2 = Get(text);
				if (researchProjectDef2 != null && (!Reaches(researchProjectDef2, researchProjectDef) || Reaches(researchProjectDef, researchProjectDef2)))
				{
					throw new InvalidOperationException("Clothing before its production station: " + text);
				}
			}
		}

		foreach (RecipeDef item in recipes.Where((RecipeDef x) => x.defName.IndexOf("LEGO", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			if (!Requirements(item).Any((ResearchProjectDef x) => x.techLevel == TechLevel.Ultra))
			{
				throw new InvalidOperationException("Early LEGO recipe: " + item.defName);
			}
		}

		foreach (RecipeDef item2 in recipes.Where((RecipeDef x) => x.defName.StartsWith("Burn") || x.defName == "Make_Kibble" || x.defName == "VCE_Make_Kibble_Moss" || x.defName == "VCE_MakeHumanSurimi"))
		{
			if (Requirements(item2).Any((ResearchProjectDef x) => Created.Values.Contains(x)))
			{
				throw new InvalidOperationException("Utility action still has a miniature project: " + item2.defName);
			}
		}

		List<string> list = new List<string>
		{
			"Recipe,Research,Station,StationResearch,Assessment"
		};
		foreach (KeyValuePair<RecipeDef, List<ThingDef>> station in stations)
		{
			List<ResearchProjectDef> list2 = Requirements(station.Key);
			foreach (ThingDef item3 in station.Value)
			{
				foreach (ResearchProjectDef item4 in item3.researchPrerequisites ?? new List<ResearchProjectDef>())
				{
					foreach (ResearchProjectDef recipeResearch in list2)
					{
						bool num = item4 != recipeResearch && Reaches(item4, recipeResearch);
						bool flag = station.Value.Any((ThingDef site) => (site.researchPrerequisites ?? new List<ResearchProjectDef>()).All((ResearchProjectDef researchProjectDef3) => researchProjectDef3 == recipeResearch || !Reaches(researchProjectDef3, recipeResearch)));
						List<Def> value;
						bool flag2 = Unlocks.TryGetValue(recipeResearch, out value) && value.OfType<ThingDef>().Any(Buildable);
						string text2 = ((!num) ? "OK" : (flag2 ? "OK: production foundation before upgraded station" : (flag ? "OK: earlier production station available" : "REVIEW: recipe precedes every station")));
						list.Add(string.Join(",", new string[5] { station.Key.defName, recipeResearch.defName, item3.defName, item4.defName, text2 }.Select(Csv)));
						if (text2.StartsWith("REVIEW"))
						{
							Review.Add("STATION ORDER: " + item4.defName + " -> " + recipeResearch.defName + " | " + item3.defName + " / " + station.Key.defName);
						}
					}
				}
			}
		}

		foreach (ResearchProjectDef p in Created.Values)
		{
			int num2 = Created.Values.Count((ResearchProjectDef x) => Parents(x).Contains(p) && x.techLevel == p.techLevel);
			if (num2 > 8)
			{
				Review.Add("DENSE GENERATED HUB: " + p.defName + " | " + num2 + " direct supplementary children; inspect grouping");
			}
		}

		File.WriteAllLines(Path.Combine(FIPTechTreeMod.AuditFolder, "StationOrder.csv"), list, Encoding.UTF8);
		Log.Message("[FIP Production Tree] Production logic audit passed: utility groups, cooking foundations, clothing order, Pre-War LEGO and disabled ADI; workstation relations exported.");
	}

	private static void Validate(List<ThingDef> buildings)
	{
		foreach (KeyValuePair<ResearchProjectDef, string> item in OriginalIdentity)
		{
			if (Identity(item.Key) != item.Value)
			{
				throw new InvalidOperationException("Original research content or special conditions changed: " + item.Key.defName);
			}
		}

		foreach (ThingDef building in buildings)
		{
			if (!QuestContent(building) && building.researchPrerequisites.NullOrEmpty())
			{
				throw new InvalidOperationException("Ungated buildable building: " + building.defName);
			}
		}

		foreach (ResearchProjectDef value in Created.Values)
		{
			if (!Unlocks.ContainsKey(value) || Unlocks[value].Count == 0)
			{
				throw new InvalidOperationException("Empty generated project: " + value.defName);
			}
		}

		foreach (ResearchProjectDef value2 in Created.Values)
		{
			if (!value2.UnlockedDefs.Any())
			{
				throw new InvalidOperationException("Generated project has no actual engine unlock: " + value2.defName);
			}
		}

		HashSet<ResearchProjectDef> done = new HashSet<ResearchProjectDef>();
		HashSet<ResearchProjectDef> path = new HashSet<ResearchProjectDef>();
		foreach (ResearchProjectDef allDef in DefDatabase<ResearchProjectDef>.AllDefs)
		{
			Visit(allDef, done, path);
		}

		foreach (ResearchProjectDef r in DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => !Anomaly(x)))
		{
			foreach (ResearchProjectDef item2 in
				from x in Parents(r)
				where Math.Abs((int)(x.techLevel - r.techLevel)) > 1
				select x)
			{
				if (!QuestContent(r) && !r.defName.StartsWith("VFET_"))
				{
					throw new InvalidOperationException("Era-skipping edge: " + item2.defName + " -> " + r.defName);
				}
			}

			if (!r.UnlockedDefs.Any() && r.customUnlockTexts.NullOrEmpty())
			{
				Review.Add("ORIGINAL NON-CATALOGUE PROJECT: " + Describe(r) + " | no standard engine unlock; original custom mechanics or now-unused declaration must be checked");
			}
		}
	}

	private static string Identity(ResearchProjectDef r)
	{
		return string.Join("|", r.defName, r.label, r.description, r.techprintCount.ToString(), r.requiredResearchBuilding?.defName, string.Join(";", (r.requiredResearchFacilities ?? new List<ThingDef>()).Select((ThingDef x) => x.defName)), string.Join(";", (r.modExtensions ?? new List<DefModExtension>()).Select((DefModExtension x) => x.GetType().AssemblyQualifiedName)));
	}

	private static void Visit(ResearchProjectDef r, HashSet<ResearchProjectDef> done, HashSet<ResearchProjectDef> path)
	{
		if (done.Contains(r) || (r.baseCost == 0f && Parents(r).Count == 1 && Parents(r)[0] == r))
		{
			return;
		}

		if (!path.Add(r))
		{
			throw new InvalidOperationException("Research cycle: " + string.Join(" -> ", path.Select((ResearchProjectDef x) => x.defName)) + " -> " + r.defName);
		}

		foreach (ResearchProjectDef item in Parents(r))
		{
			Visit(item, done, path);
		}

		path.Remove(r);
		done.Add(r);
	}

	private static void InvalidateCaches()
	{
		UtilityRecipeUnlocks.Invalidate();
		Type type = AccessTools.TypeByName("FIP.Progression.MainTabWindow_FIPProgression");
		string[] array = new string[2]
		{
			"cachedUnlockedDefs",
			"projInfoCache"
		};
		foreach (string name in array)
		{
			object obj = ((type == null) ? null : AccessTools.Field(type, name)?.GetValue(null));
			obj?.GetType().GetMethod("Clear", Type.EmptyTypes)?.Invoke(obj, null);
		}

		foreach (ResearchProjectDef allDef in DefDatabase<ResearchProjectDef>.AllDefs)
		{
			foreach (FieldInfo item in
				from x in AccessTools.GetDeclaredFields(typeof(ResearchProjectDef))
				where x.Name.IndexOf("cached", StringComparison.OrdinalIgnoreCase) >= 0 && x.Name.IndexOf("unlock", StringComparison.OrdinalIgnoreCase) >= 0 && !x.FieldType.IsValueType
				select x)
			{
				item.SetValue(allDef, null);
			}
		}
	}

	private static string Csv(string s)
	{
		return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
	}

	private static void Record(Def a, string kind, IEnumerable<ResearchProjectDef> req, string reason)
	{
		Mapping.Add(string.Join(",", new string[6] { kind, a.defName, a.label, Source(a), string.Join(";", (req ?? Enumerable.Empty<ResearchProjectDef>()).Select((ResearchProjectDef x) => x.defName)), reason }.Select(Csv)));
	}

	private static void Export()
	{
		try
		{
			string auditFolder = FIPTechTreeMod.AuditFolder;
			Directory.CreateDirectory(auditFolder);
			File.WriteAllLines(Path.Combine(auditFolder, "Assignments.csv"), new string[1] { "Kind,DefName,Label,Source,Research,Reason" }.Concat(Mapping), Encoding.UTF8);
			File.WriteAllLines(Path.Combine(auditFolder, "Needs-Review.txt"), from x in Review.Distinct()orderby x
				select x, Encoding.UTF8);
			File.WriteAllLines(Path.Combine(auditFolder, "Research.csv"), new string[1] { "DefName,Label,Age,Parents,Unlocks" }.Concat(
				from r in DefDatabase<ResearchProjectDef>.AllDefs
				orderby r.defName
				select string.Join(",", new string[5] { r.defName, r.label, r.techLevel.ToString(), string.Join(";", from x in Parents(r)select x.defName), Unlocks.ContainsKey(r) ? string.Join(";", Unlocks[r].Select((Def x) => x.defName)) : "" }.Select(Csv))), Encoding.UTF8);
		}
		catch (Exception ex)
		{
			Log.Warning("[FIP Production Tree] Could not write audit files: " + ex.Message);
		}
	}

	private static void ApplyOptionalResearch(Type integration)
	{
		try
		{
			AccessTools.Method(integration, "ApplyResearch")?.Invoke(null, null);
		}
		catch (Exception error)
		{
			Log.Warning("[FIP Production Tree] Optional research integration failed: " + integration.FullName + ": " + error.GetBaseException().Message);
		}
	}

	private static void RunDevelopmentAudit(List<ThingDef> buildings, List<RecipeDef> recipes, Dictionary<RecipeDef, List<ThingDef>> stations)
	{
		Mapping.Clear();
		foreach (var building in buildings)
			Record(building, "Building", building.researchPrerequisites, "runtime architect menu");
		foreach (var recipe in recipes)
			Record(recipe, "Recipe", Requirements(recipe), recipe.IsSurgery ? "medical operation" : "production recipe");
		RunCheck("research integrity", () => Validate(buildings));
		RunCheck("era balance", () => EraProgression.Validate(buildings, recipes));
		RunCheck("production balance", () => ValidateProductionLogic(buildings, recipes, stations));
		RunCheck("branch report", ValidateBranchStructure);
		RunCheck("crop balance", CropProgression.Validate);
		RunCheck("crop export", CropProgression.Export);
		RunCheck("research completion compatibility", ResearchCompletionCompatibility.Validate);
		var integration = AccessTools.TypeByName("FIP.Whitespring.WhitespringIntegration");
		if (integration != null)
			RunCheck("Whitespring validation", () => AccessTools.Method(integration, "Validate")?.Invoke(null, null));
		RunCheck("Whitespring export", WhitespringRuntimeAudit.Export);
		RunCheck("material export", MaterialAudit.Export);
		RunCheck("crop use export", CropUseAudit.Export);
		Export();
	}

	private static void RunCheck(string name, Action check)
	{
		try
		{
			check();
		}
		catch (Exception error)
		{
			string message = name + ": " + error.GetBaseException().Message;
			Review.Add("DEVELOPMENT CHECK: " + message);
			Log.Warning("[FIP Production Audit] " + message);
		}
	}
}
