using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

internal static class MaterialAudit
{
	private static string Clean(string s)
	{
		return (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
	}

	internal static void Export()
	{
		Dictionary<ThingDef, HashSet<string>> uses = new Dictionary<ThingDef, HashSet<string>>();
		Action<ThingDef, string> action = delegate (ThingDef thingDef, string use)
		{
			if (thingDef != null && thingDef.category == ThingCategory.Item)
			{
				if (!uses.ContainsKey(thingDef))
				{
					uses[thingDef] = new HashSet<string>();
				}

				uses[thingDef].Add(use);
			}
		};
		List<ThingDef> source = DefDatabase<ThingDef>.AllDefs.ToList();
		List<ThingDef> list = source.Where((ThingDef x) => x.IsApparel || x.IsWeapon).ToList();
		foreach (ThingDef d in list)
		{
			foreach (ThingDefCountClass item in d.costList ?? new List<ThingDefCountClass>())
			{
				action(item.thingDef, d.defName);
			}

			if (d.stuffCategories == null)
			{
				continue;
			}

			foreach (ThingDef item2 in source.Where((ThingDef x) => x.IsStuff && x.stuffProps.categories.Any(d.stuffCategories.Contains)))
			{
				action(item2, d.defName);
			}
		}

		foreach (RecipeDef item3 in DefDatabase<RecipeDef>.AllDefs.Where((RecipeDef x) => x.products?.Any((ThingDefCountClass p) => p.thingDef.IsApparel || p.thingDef.IsWeapon) ?? false))
		{
			foreach (IngredientCount item4 in item3.ingredients ?? new List<IngredientCount>())
			{
				foreach (ThingDef allowedThingDef in item4.filter.AllowedThingDefs)
				{
					action(allowedThingDef, item3.defName);
				}
			}
		}

		List<string> list2 = new List<string>
		{
			"DefName\tCurrentEnglish\tSource\tDescription\tKind\tAcquisition\tUseCount\tExamples"
		};
		foreach (KeyValuePair<ThingDef, HashSet<string>> item5 in uses.OrderBy((KeyValuePair<ThingDef, HashSet<string>> x) => x.Key.defName))
		{
			ThingDef d2 = item5.Key;
			List<string> list3 = new List<string>();
			list3.AddRange(
				from x in source
				where x.plant?.harvestedThingDef == d2
				select "Harvest: " + x.defName);
			list3.AddRange(
				from x in source
				where x.building?.mineableThing == d2
				select "Mine: " + x.defName);
			list3.AddRange(
				from x in DefDatabase<RecipeDef>.AllDefs
				where x.products?.Any((ThingDefCountClass p) => p.thingDef == d2) ?? false
				select "Recipe: " + x.defName);
			if (d2.tradeability != Tradeability.None)
			{
				list3.Add("Potential trade: " + d2.tradeability.ToString() + " (stock depends on trader)");
			}

			string text = (d2.IsStuff ? "Stuff" : ((d2.IsApparel || d2.IsWeapon) ? "Existing equipment input" : "Fixed material/component"));
			list2.Add(string.Join("\t", new string[8] { d2.defName, d2.label, d2.modContentPack?.PackageId, d2.description, text, string.Join("; ", list3), item5.Value.Count.ToString(), string.Join("; ", item5.Value.OrderBy((string x) => x).Take(5)) }.Select(Clean)));
		}

		string auditFolder = FIPTechTreeMod.AuditFolder;
		Directory.CreateDirectory(auditFolder);
		File.WriteAllLines(Path.Combine(auditFolder, "GearMaterials.tsv"), list2);
		List<string> texts = new List<string>
		{
			"Type\tKey\tText"
		};
		Action<string, string, string> action2 = delegate (string type, string key, string value)
		{
			if (!string.IsNullOrEmpty(value) && Regex.IsMatch(value, "\\b(plasteel|saturnite|gravlite|vacstone|airframe panels?)\\b", RegexOptions.IgnoreCase))
			{
				texts.Add(type + "\t" + key + "\t" + Clean(value));
			}
		};
		foreach (Type item6 in GenDefDatabase.AllDefTypesWithDatabases())
		{
			foreach (Def item7 in GenDefDatabase.GetAllDefsInDatabaseForDef(item6))
			{
				switch (item7.modContentPack?.PackageId ?? "")
				{
					case "fip.bigmt":
					case "fip.sunset":
					case "fip.dunwich":
						continue;
				}

				string arg = ((item6.Namespace == "Verse" || item6.Namespace == "RimWorld") ? item6.Name : item6.FullName);
				action2(arg, item7.defName + ".label", item7.label);
				action2(arg, item7.defName + ".description", item7.description);
				string[] array = new string[4]
				{
					"discoveredLetterText",
					"questDescriptionRules",
					"questNameRules",
					"rulePack"
				};
				foreach (string text2 in array)
				{
					object obj = AccessTools.Field(item7.GetType(), text2)?.GetValue(item7);
					if (obj is string arg2)
					{
						action2(arg, item7.defName + "." + text2, arg2);
					}
					else if (obj != null && AccessTools.Field(obj.GetType(), "rulesStrings")?.GetValue(obj)is List<string> list4)
					{
						for (int num2 = 0; num2 < list4.Count; num2++)
						{
							action2(arg, item7.defName + "." + text2 + ".rulesStrings." + num2, list4[num2]);
						}
					}
				}
			}
		}

		File.WriteAllLines(Path.Combine(auditFolder, "MaterialTextCandidates.tsv"), texts);
		Log.Message("[FIP Material Audit] " + list.Count + " weapon/apparel definitions; " + uses.Count + " distinct inputs.");
	}
}
