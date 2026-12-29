using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.Progression;

[StaticConstructorOnStartup]
public static class Startup
{
	private static Dictionary<ResearchProjectDef, ResearchTabDef> originalTabs;
	private static bool isCollapsed;
	private static List<(ResearchProjectDef def, EmergenceExtension ext)> cachedEmergenceDefs;
	static Startup()
	{
		originalTabs = new Dictionary<ResearchProjectDef, ResearchTabDef>();
		cachedEmergenceDefs = new List<(ResearchProjectDef, EmergenceExtension)>();
		if (DefsOf.Anomaly != null)
		{
			foreach (ResearchProjectDef allDef in DefDatabase<ResearchProjectDef>.AllDefs)
			{
				if (allDef.knowledgeCategory != null || allDef.knowledgeCost > 0f)
				{
					allDef.tab = DefsOf.Anomaly;
				}
			}
		}

		foreach (ResearchProjectDef allDef2 in DefDatabase<ResearchProjectDef>.AllDefs)
		{
			originalTabs[allDef2] = allDef2.tab;
			if ((DefsOf.Anomaly == null || allDef2.tab != DefsOf.Anomaly) && (DefsOf.VGE_Gravtech == null || allDef2.tab != DefsOf.VGE_Gravtech) && allDef2.techLevel == TechLevel.Undefined)
			{
				allDef2.techLevel = TechLevel.Industrial;
				Log.Warning("[FIP Progression] Research project " + allDef2.defName + " has no technology level; using Industrial as a fallback.");
			}
		}

		MainButtonDef research = MainButtonDefOf.Research;
		if (research != null)
		{
			research.tabWindowClass = typeof(MainTabWindow_FIPProgression);
			research.tabWindowInt = null;
		}

		Collapse();
	}

	public static void Collapse()
	{
		if (isCollapsed)
		{
			return;
		}

		foreach (ResearchProjectDef allDef in DefDatabase<ResearchProjectDef>.AllDefs)
		{
			if ((DefsOf.Anomaly == null || allDef.tab != DefsOf.Anomaly) && (DefsOf.VGE_Gravtech == null || allDef.tab != DefsOf.VGE_Gravtech))
			{
				allDef.tab = DefsOf.Main;
			}
		}

		isCollapsed = true;
	}

	public static void Restore()
	{
		if (!isCollapsed)
		{
			return;
		}

		foreach (KeyValuePair<ResearchProjectDef, ResearchTabDef> originalTab in originalTabs)
		{
			originalTab.Key.tab = originalTab.Value;
		}

		isCollapsed = false;
	}

	public static void UpdateEmergenceNodes()
	{
		if (cachedEmergenceDefs.Count == 0)
		{
			List<ResearchProjectDef> allDefsListForReading = DefDatabase<ResearchProjectDef>.AllDefsListForReading;
			for (int i = 0; i < allDefsListForReading.Count; i++)
			{
				ResearchProjectDef researchProjectDef = allDefsListForReading[i];
				EmergenceExtension modExtension = researchProjectDef.GetModExtension<EmergenceExtension>();
				if (modExtension != null)
				{
					cachedEmergenceDefs.Add((researchProjectDef, modExtension));
				}
			}
		}

		Dictionary<TechLevel, List<ResearchProjectDef>> dictionary = new Dictionary<TechLevel, List<ResearchProjectDef>>();
		List<ResearchProjectDef> allDefsListForReading2 = DefDatabase<ResearchProjectDef>.AllDefsListForReading;
		for (int j = 0; j < allDefsListForReading2.Count; j++)
		{
			ResearchProjectDef researchProjectDef2 = allDefsListForReading2[j];
			if (researchProjectDef2.tab == DefsOf.Main && !researchProjectDef2.HasModExtension<EmergenceExtension>())
			{
				if (!dictionary.TryGetValue(researchProjectDef2.techLevel, out var value))
				{
					value = new List<ResearchProjectDef>();
					dictionary[researchProjectDef2.techLevel] = value;
				}

				value.Add(researchProjectDef2);
			}
		}

		bool flag = FIPProgressionMod.settings.advancementTiedTo == AdvancementType.Foundations;
		for (int k = 0; k < cachedEmergenceDefs.Count; k++)
		{
			(ResearchProjectDef def, EmergenceExtension ext) tuple = cachedEmergenceDefs[k];
			ResearchProjectDef item = tuple.def;
			EmergenceExtension item2 = tuple.ext;
			item.baseCost = FIPProgressionMod.settings.GetEmergenceCost(item2.targetLevel);
			item.prerequisites.Clear();
			if (!dictionary.TryGetValue(item.techLevel, out var value2))
			{
				continue;
			}

			List<ResearchProjectDef> list = new List<ResearchProjectDef>();
			if (flag)
			{
				for (int l = 0; l < value2.Count; l++)
				{
					if (value2[l].HasModExtension<ResearchFoundationExtension>())
					{
						list.Add(value2[l]);
					}
				}
			}

			item.prerequisites.AddRange(list);
		}
	}
}
