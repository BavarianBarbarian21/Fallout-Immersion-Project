using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

[HarmonyPatch(typeof(ResearchManager), "ExposeData")]
internal static class ConsolidatedResearchSave
{
	internal static string Alias(string id)
	{
		if (id == null || !ProductionTreeBuilder.ResearchAliases.TryGetValue(id, out var value) || DefDatabase<ResearchProjectDef>.GetNamedSilentFail(id) != null)
		{
			return id;
		}

		return value;
	}

	private static void Prefix()
	{
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			Migrate(Scribe.loader.curXmlParent);
		}
	}

	internal static void Migrate(XmlNode root)
	{
		XmlElement xmlElement = root?["currentProj"];
		if (xmlElement != null)
		{
			xmlElement.InnerText = Alias(xmlElement.InnerText);
		}

		string[] array = new string[2]
		{
			"progress",
			"techprints"
		};
		foreach (string text in array)
		{
			XmlElement xmlElement2 = root?[text]?["keys"];
			XmlElement xmlElement3 = root?[text]?["values"];
			if (xmlElement2 == null || xmlElement3 == null || xmlElement2.ChildNodes.Count != xmlElement3.ChildNodes.Count)
			{
				continue;
			}

			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<XmlNode> list = xmlElement2.ChildNodes.Cast<XmlNode>().ToList();
			List<XmlNode> list2 = xmlElement3.ChildNodes.Cast<XmlNode>().ToList();
			for (int j = 0; j < list.Count; j++)
			{
				string text2 = Alias(list[j].InnerText);
				list[j].InnerText = text2;
				float result;
				float result2;
				if (!dictionary.TryGetValue(text2, out var value))
				{
					dictionary[text2] = j;
				}
				else if (float.TryParse(list2[value].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result) && float.TryParse(list2[j].InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result2))
				{
					float val = ((!(text == "progress")) ? float.MaxValue : (DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text2)?.baseCost ?? float.MaxValue));
					list2[value].InnerText = Math.Min(val, result + result2).ToString(CultureInfo.InvariantCulture);
					xmlElement2.RemoveChild(list[j]);
					xmlElement3.RemoveChild(list2[j]);
				}
			}
		}
	}
}
