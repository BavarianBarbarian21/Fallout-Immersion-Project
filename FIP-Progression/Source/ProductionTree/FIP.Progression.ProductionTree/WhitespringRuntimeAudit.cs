using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

internal static class WhitespringRuntimeAudit
{
	private static string Value(object obj, string field)
	{
		object obj2 = AccessTools.Field(obj.GetType(), field)?.GetValue(obj);
		if (obj2 is Def def)
		{
			return def.defName;
		}

		if (obj2 is string result)
		{
			return result;
		}

		if (!(obj2 is IEnumerable source))
		{
			return obj2?.ToString() ?? "";
		}

		return string.Join(";", from object x in source
			select (!(x is Def def2)) ? x?.ToString() : def2.defName);
	}

	internal static void Export()
	{
		List<string> list = new List<string>();
		foreach (FactionDef item in DefDatabase<FactionDef>.AllDefs.Where((FactionDef x) => x.defName == "Empire" || (x.defName + " " + x.label).ToLowerInvariant().Contains("enclave") || (x.defName + " " + x.label).ToLowerInvariant().Contains("brotherhood") || x.defName.Contains("Safehaven")))
		{
			list.Add("FACTION " + item.defName + " | " + item.label + " | " + item.description + " | permanentEnemy=" + Value(item, "permanentEnemy") + " | hidden=" + Value(item, "hidden") + " | mustStartOneEnemy=" + Value(item, "mustStartOneEnemy") + " | tech=" + Value(item, "techLevel"));
		}

		foreach (PawnKindDef item2 in DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef x) => x.defName.Contains("Empire") || x.defName.StartsWith("VFED") || x.defName.StartsWith("VFEE") || x.defName.Contains("Enclave")))
		{
			list.Add("PAWN " + item2.defName + " | " + item2.label + " | faction=" + Value(item2, "defaultFactionType") + " | apparel=" + Value(item2, "apparelTags") + " | required=" + Value(item2, "apparelRequired") + " | budget=" + Value(item2, "apparelMoney") + " | weapons=" + Value(item2, "weaponTags"));
			if (!(AccessTools.Field(item2.GetType(), "apparelTags")?.GetValue(item2)is IEnumerable enumerable))
			{
				continue;
			}

			foreach (string tag in enumerable)
			{
				List<ThingDef> list2 = DefDatabase<ThingDef>.AllDefs.Where((ThingDef x) => x.apparel?.tags?.Contains(tag) == true).ToList();
				list.Add("POOL " + item2.defName + " | " + tag + " | " + list2.Count + " | " + string.Join(";", list2.Select((ThingDef x) => x.defName)));
			}
		}

		foreach (RoyalTitleDef allDef in DefDatabase<RoyalTitleDef>.AllDefs)
		{
			list.Add("TITLE " + allDef.defName + " | " + allDef.label + " | seniority=" + Value(allDef, "seniority") + " | favor=" + Value(allDef, "favorCost") + " | requirements=" + Value(allDef, "requiredApparel"));
		}

		string auditFolder = FIPTechTreeMod.AuditFolder;
		Directory.CreateDirectory(auditFolder);
		File.WriteAllLines(Path.Combine(auditFolder, "WhitespringRuntime.txt"), list);
	}
}
