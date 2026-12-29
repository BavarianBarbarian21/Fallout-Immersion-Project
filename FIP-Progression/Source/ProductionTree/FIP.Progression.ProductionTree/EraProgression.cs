using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

internal static class EraProgression
{
	internal static readonly string[] Robots = new string[5]
	{
		"BasicMechtech",
		"StandardMechtech",
		"HighMechtech",
		"UltraMechtech",
		"RobCo_OS"
	};
	private static readonly TechLevel[] Ages = new TechLevel[5]
	{
		TechLevel.Neolithic,
		TechLevel.Medieval,
		TechLevel.Industrial,
		TechLevel.Spacer,
		TechLevel.Ultra
	};
	private static readonly HashSet<string> WarmWater = new HashSet<string>
	{
		"Plumbing",
		"LogBoilers",
		"CentralHeating",
		"GeothermalHeating",
		"Saunas",
		"ModernFixtures",
		"ElectricPumps",
		"AdvancedShowers",
		"AdvancedToilets",
		"HotTubs",
		"LargeWaterPumps",
		"DeepWells",
		"WashingMachines",
		"WaterFiltration",
		"SepticTanks",
		"SewageTreatment",
		"SwimmingPools",
		"Irrigation",
		"FireSuppression"
	};
	private static ResearchProjectDef Get(string id)
	{
		return DefDatabase<ResearchProjectDef>.GetNamedSilentFail(id);
	}

	private static bool Quest(Def d)
	{
		if (!(d.modContentPack?.PackageId ?? "").StartsWith("vanillaquestsexpanded.", StringComparison.OrdinalIgnoreCase) && !d.defName.StartsWith("VQE_"))
		{
			return d.defName.StartsWith("VQEA_");
		}

		return true;
	}

	private static bool Ship(Def d)
	{
		if (!Quest(d))
		{
			if (!d.defName.Contains("Gravtech") && !(d.defName == "OrbitalTech") && !d.defName.StartsWith("VGE_") && !d.defName.Contains("Gravship") && !(d.defName == "VGE_VacCheckpoint"))
			{
				return (d.modContentPack?.PackageId ?? "").IndexOf("complementaryodyssey", StringComparison.OrdinalIgnoreCase) >= 0;
			}

			return true;
		}

		return false;
	}

	private static bool LateShip(Def d)
	{
		if (!d.defName.Contains("Compact") && !d.defName.Contains("Advanced") && !(d.defName == "CO_HighGravtech"))
		{
			return d.defName == "VGE_GravshipLiving";
		}

		return true;
	}

	internal static TechLevel MinimumAge(Def d)
	{
		if (!Ship(d))
		{
			return TechLevel.Undefined;
		}

		if (!LateShip(d))
		{
			return TechLevel.Spacer;
		}

		return TechLevel.Ultra;
	}

	private static void Parent(ResearchProjectDef r, params string[] ids)
	{
		if (r != null)
		{
			r.prerequisites = (
				from x in ids.Select(Get)
				where x != null && x != r && !Depends(x, r)select x).ToList();
			r.hiddenPrerequisites = new List<ResearchProjectDef>();
		}
	}

	internal static void ConfigureResearch(List<ResearchProjectDef> all)
	{
		foreach (ResearchProjectDef item in all.Where((ResearchProjectDef x) => !Quest(x)))
		{
			if (WarmWater.Contains(item.defName))
			{
				item.techLevel = TechLevel.Industrial;
			}

			if (Ship(item))
			{
				item.techLevel = (LateShip(item) ? TechLevel.Ultra : TechLevel.Spacer);
			}
		}

		for (int num = 0; num < Robots.Length; num++)
		{
			ResearchProjectDef researchProjectDef = Get(Robots[num]);
			if (researchProjectDef != null)
			{
				researchProjectDef.techLevel = Ages[num];
				Parent(researchProjectDef, (num == 0) ? "VFET_Culture" : Robots[num - 1]);
			}
		}

		foreach (ResearchProjectDef item2 in all.Where((ResearchProjectDef x) => x.defName.StartsWith("RobCo_Choice_")))
		{
			item2.techLevel = TechLevel.Ultra;
			Parent(item2, "RobCo_OS");
		}

		Dictionary<string, int> tiers = new Dictionary<string, int>();
		foreach (ResearchProjectDef item3 in all.Where((ResearchProjectDef x) => x.defName.StartsWith("MU_")))
		{
			int num2 = ((item3.defName.Contains("Advanced") || item3.defName == "MU_ShieldBooster") ? 3 : ((!item3.defName.Contains("Standard") && !new string[4]
			{
				"MU_UpgradeFabricator",
				"MU_AcidSynthesis",
				"MU_CommandExtenders",
				"MU_JumpLauncher"
			}.Contains(item3.defName)) ? 1 : 2));
			tiers[item3.defName] = num2;
			item3.techLevel = Ages[num2];
		}

		foreach (ResearchProjectDef r in all.Where((ResearchProjectDef x) => tiers.ContainsKey(x.defName)))
		{
			int num3 = tiers[r.defName];
			string text = num3 switch
			{
				2 => "MU_StandardUpgrades",
				1 => "MU_BasicUpgrades",
				_ => "MU_AdvancedUpgrades",
			};
			List<ResearchProjectDef> list = (r.prerequisites ?? new List<ResearchProjectDef>()).Where((ResearchProjectDef x) => x != null && x.defName.StartsWith("MU_") && x != r).ToList();
			if (r.defName == text)
			{
				Parent(r, Robots[num3]);
				continue;
			}

			Parent(r, text);
			foreach (ResearchProjectDef item4 in list)
			{
				if (!r.prerequisites.Contains(item4))
				{
					r.prerequisites.Add(item4);
				}
			}
		}

		ResearchProjectDef researchProjectDef2 = Get("BasicGravtech");
		if (researchProjectDef2 != null)
		{
			Parent(researchProjectDef2, "MicroelectronicsBasics");
		}

		ResearchProjectDef researchProjectDef3 = Get("Plumbing");
		if (researchProjectDef3 != null)
		{
			Parent(researchProjectDef3, "Electricity");
		}

		ResearchProjectDef researchProjectDef4 = Get("LogBoilers");
		if (researchProjectDef4 != null)
		{
			Parent(researchProjectDef4, "Plumbing");
		}
	}

	private static int RobotRecipe(RecipeDef r)
	{
		string text = r.defName.ToLowerInvariant();
		if (!text.StartsWith("robco_"))
		{
			return -1;
		}

		if (new string[9]
		{
			"synth",
			"libertyprime",
			"warmachine",
			"pacificator",
			"thinktank",
			"securitron",
			"roboscorpion",
			"liberator",
			"scurrybot"
		}.Any(text.Contains))
		{
			return 4;
		}

		if (text.Contains("assaultron") || text.Contains("sentrybot"))
		{
			return 3;
		}

		if (text.Contains("cyberdog") || text.Contains("robobrain"))
		{
			return 2;
		}

		if (new string[2]
		{
			"mister",
			"missnanny"
		}.Any(text.Contains))
		{
			return 1;
		}

		if (new string[6]
		{
			"protectron",
			"eyebot",
			"collectron",
			"constructron",
			"factotron",
			"utilitron"
		}.Any(text.Contains))
		{
			return 0;
		}

		return -1;
	}

	private static void Add(ThingDef b, ResearchProjectDef r)
	{
		if (r != null)
		{
			b.researchPrerequisites = b.researchPrerequisites ?? new List<ResearchProjectDef>();
			if (!b.researchPrerequisites.Contains(r))
			{
				b.researchPrerequisites.Add(r);
			}
		}
	}

	private static bool Depends(ResearchProjectDef child, ResearchProjectDef parent, HashSet<ResearchProjectDef> seen = null)
	{
		if (child == parent)
		{
			return true;
		}

		if (seen == null)
		{
			seen = new HashSet<ResearchProjectDef>();
		}

		if (seen.Add(child))
		{
			return (child.prerequisites ?? new List<ResearchProjectDef>()).Concat(child.hiddenPrerequisites ?? new List<ResearchProjectDef>()).Any((ResearchProjectDef x) => Depends(x, parent, seen));
		}

		return false;
	}

	internal static void ConfigureAssets(List<ThingDef> buildings, List<RecipeDef> recipes)
	{
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.plant != null && x.plant.Sowable && Ship(x)))
		{
			ResearchProjectDef researchProjectDef = Get("BasicGravtech");
			item.plant.sowResearchPrerequisites = item.plant.sowResearchPrerequisites ?? new List<ResearchProjectDef>();
			if (researchProjectDef != null && !item.plant.sowResearchPrerequisites.Contains(researchProjectDef))
			{
				item.plant.sowResearchPrerequisites.Add(researchProjectDef);
			}
		}

		foreach (RecipeDef item2 in recipes.Where((RecipeDef x) => !Quest(x)))
		{
			int num = RobotRecipe(item2);
			if (num >= 0)
			{
				List<ResearchProjectDef> first = item2.researchPrerequisites ?? new List<ResearchProjectDef>();
				IEnumerable<ResearchProjectDef> second;
				if (item2.researchPrerequisite != null)
				{
					IEnumerable<ResearchProjectDef> enumerable = new ResearchProjectDef[1]
					{
						item2.researchPrerequisite
					};
					second = enumerable;
				}
				else
				{
					second = Enumerable.Empty<ResearchProjectDef>();
				}

				List<ResearchProjectDef> researchPrerequisites = (
					from x in first.Concat(second)
					where !Robots.Contains(x.defName)select x).Distinct().ToList();
				item2.researchPrerequisite = Get(Robots[num]);
				item2.researchPrerequisites = researchPrerequisites;
				continue;
			}

			if (!Ship(item2))
			{
				List<ThingDefCountClass> products = item2.products;
				if (products == null || !products.Any((ThingDefCountClass x) => Ship(x.thingDef)))
				{
					continue;
				}
			}

			object id;
			if (!LateShip(item2))
			{
				List<ThingDefCountClass> products2 = item2.products;
				if (products2 == null || !products2.Any((ThingDefCountClass x) => LateShip(x.thingDef)))
				{
					id = "BasicGravtech";
					goto IL_01fc;
				}
			}

			id = "VGE_CompactWorkspaces";
			goto IL_01fc;
			IL_01fc:
				ResearchProjectDef researchProjectDef2 = Get((string)id);
			item2.researchPrerequisites = item2.researchPrerequisites ?? new List<ResearchProjectDef>();
			if (researchProjectDef2 != null && item2.researchPrerequisite != researchProjectDef2 && !item2.researchPrerequisites.Contains(researchProjectDef2))
			{
				item2.researchPrerequisites.Add(researchProjectDef2);
			}
		}

		Dictionary<ResearchProjectDef, bool> dictionary = new Dictionary<ResearchProjectDef, bool>();
		foreach (ThingDef building in buildings)
		{
			foreach (ResearchProjectDef item3 in building.researchPrerequisites ?? new List<ResearchProjectDef>())
			{
				bool flag = building.comps?.OfType<CompProperties_Power>().Any((CompProperties_Power x) => x.basePowerConsumption > 0f) ?? false;
				dictionary[item3] = (!dictionary.ContainsKey(item3) || dictionary[item3]) && flag;
			}
		}

		foreach (ThingDef item4 in buildings.Where((ThingDef x) => !Quest(x)))
		{
			if (Ship(item4))
			{
				Add(item4, Get(LateShip(item4) ? "VGE_CompactWorkspaces" : "BasicGravtech"));
			}

			bool num2 = item4.comps?.OfType<CompProperties_Power>().Any((CompProperties_Power x) => x.basePowerConsumption > 0f) ?? false;
			List<ResearchProjectDef> req = item4.researchPrerequisites ?? new List<ResearchProjectDef>();
			if (!num2 || req.Count <= 0)
			{
				continue;
			}

			ResearchProjectDef researchProjectDef3 = Get("Electricity");
			if (researchProjectDef3 == null)
			{
				continue;
			}

			foreach (ResearchProjectDef item5 in req.Where((ResearchProjectDef x) => (int)x.techLevel >= 2 && x.techLevel == req.Max((ResearchProjectDef y) => y.techLevel)).ToList())
			{
				ResearchProjectDef researchProjectDef4 = (((int)item5.techLevel <= 2) ? researchProjectDef3 : ((item5.techLevel == TechLevel.Medieval) ? researchProjectDef3 : ((item5.techLevel == TechLevel.Industrial) ? Get("FIP_Production_ElectricStove") : Get("SpacerElectronics"))));
				if (researchProjectDef4 != null)
				{
					Add(item4, researchProjectDef4);
				}

				if ((Robots.Contains(item5.defName) || (dictionary.ContainsKey(item5) && dictionary[item5])) && researchProjectDef4 != null && researchProjectDef4 != item5 && !Depends(item5, researchProjectDef4) && !Depends(researchProjectDef4, item5))
				{
					item5.prerequisites = item5.prerequisites ?? new List<ResearchProjectDef>();
					item5.prerequisites.Add(researchProjectDef4);
				}
			}

			Add(item4, researchProjectDef3);
		}
	}

	internal static void Validate(List<ThingDef> buildings, List<RecipeDef> recipes)
	{
		for (int i = 0; i < Robots.Length; i++)
		{
			ResearchProjectDef researchProjectDef = Get(Robots[i]);
			if (researchProjectDef != null && researchProjectDef.techLevel != Ages[i])
			{
				throw new InvalidOperationException("Incorrect robotics age: " + researchProjectDef.defName);
			}
		}

		foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => x.defName.StartsWith("MU_")))
		{
			string text = ((item.techLevel == TechLevel.Medieval) ? "MU_BasicUpgrades" : ((item.techLevel == TechLevel.Industrial) ? "MU_StandardUpgrades" : "MU_AdvancedUpgrades"));
			string id = ((item.defName == text) ? Robots[Array.IndexOf(Ages, item.techLevel)] : text);
			if (Get(id) != null && !Depends(item, Get(id)))
			{
				throw new InvalidOperationException("Upgrade missing robot/tier prerequisite: " + item.defName);
			}
		}

		foreach (ResearchProjectDef item2 in DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => Ship(x)))
		{
			if ((int)item2.techLevel < 5)
			{
				throw new InvalidOperationException("Early gravship research: " + item2.defName);
			}
		}

		foreach (RecipeDef item3 in recipes.Where((RecipeDef x) => RobotRecipe(x) >= 0))
		{
			if (item3.researchPrerequisite != Get(Robots[RobotRecipe(item3)]))
			{
				throw new InvalidOperationException("Incorrect robot recipe tier: " + item3.defName);
			}
		}

		foreach (ThingDef item4 in buildings.Where((ThingDef x) => !Quest(x)))
		{
			List<ResearchProjectDef> list = item4.researchPrerequisites ?? new List<ResearchProjectDef>();
			if (Ship(item4) && !list.Any((ResearchProjectDef x) => (int)x.techLevel >= 5))
			{
				throw new InvalidOperationException("Early gravship building: " + item4.defName);
			}

			List<CompProperties> comps = item4.comps;
			if (comps != null && comps.OfType<CompProperties_Power>().Any((CompProperties_Power x) => x.basePowerConsumption > 0f) && !list.Contains(Get("Electricity")))
			{
				throw new InvalidOperationException("Powered building without electricity: " + item4.defName);
			}
		}
	}
}
