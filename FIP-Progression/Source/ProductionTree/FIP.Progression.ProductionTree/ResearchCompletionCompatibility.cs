using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.ProductionTree;

[HarmonyPatch]
internal static class ResearchCompletionCompatibility
{
	internal static void Validate()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<research><currentProj>FIP_Production_CookMealFine_Meat</currentProj><progress><keys><li>FIP_Production_CookMealFine_Meat</li><li>FIP_Production_CookMealFine_Veg</li><li>FIP_Production_CookMealFine</li></keys><values><li>300</li><li>300</li><li>300</li></values></progress></research>");
		ConsolidatedResearchSave.Migrate(xmlDocument.DocumentElement);
		if (xmlDocument.DocumentElement["currentProj"].InnerText != "FIP_Production_CookMealFine" || xmlDocument.DocumentElement["progress"]["keys"].ChildNodes.Count != 1 || xmlDocument.DocumentElement["progress"]["values"].FirstChild.InnerText != "600")
		{
			throw new InvalidOperationException("Consolidated research save migration failed");
		}

		Log.Message("[FIP Production Tree] Consolidated research save migration test passed (merged keys, retained points, current project).");
		Type type = AccessTools.TypeByName("TriumphantResearch.Window_ResearchComplete");
		if (type == null)
		{
			return;
		}

		MethodInfo methodInfo = AccessTools.Method(type, "GetCategoryPath");
		object uninitializedObject = FormatterServices.GetUninitializedObject(type);
		int num = 0;
		string[] array = new string[2]
		{
			"BetterArchitect.NestedCategoryExtension",
			"VanillaGravshipExpanded.NestedCategoryExtension"
		};
		foreach (string text in array)
		{
			Type type2 = AccessTools.TypeByName(text);
			if (!(type2 == null))
			{
				DefModExtension defModExtension = (DefModExtension)Activator.CreateInstance(type2);
				DesignationCategoryDef value = new DesignationCategoryDef
				{
					defName = "FIP_AuditParent",
					label = "Parent"
				};
				DesignationCategoryDef designationCategoryDef = new DesignationCategoryDef
				{
					defName = "FIP_AuditChild",
					label = "Child",
					modExtensions = new List<DefModExtension>
					{
						defModExtension
					}
				};
				AccessTools.Field(type2, "parentCategory").SetValue(defModExtension, value);
				string text2 = methodInfo.Invoke(uninitializedObject, new object[1] { designationCategoryDef }) as string;
				if (text2 != "Parent > Child")
				{
					throw new InvalidOperationException("Category path compatibility failed for " + text + ": " + text2);
				}

				num++;
			}
		}

		Log.Message("[FIP Production Tree] Research completion category test passed for " + num + " extension types.");
		Patches patchInfo = Harmony.GetPatchInfo(AccessTools.Method(type, "DoWindowContents"));
		if (patchInfo == null || !patchInfo.Prefixes.Any((Patch x) => x.PatchMethod.DeclaringType == typeof(EmptyResearchCompletion)))
		{
			throw new InvalidOperationException("Empty completion window guard is not installed");
		}

		array = new string[4]
		{
			"Fishing",
			"VCE_BellPepper",
			"FCP_Plant_Tato",
			"Plant_Rose"
		};
		foreach (string text3 in array)
		{
			ThingDef plant = DefDatabase<ThingDef>.GetNamedSilentFail(text3);
			if (plant?.plant != null && plant.plant.Sowable)
			{
				foreach (ResearchProjectDef sowResearchPrerequisite in plant.plant.sowResearchPrerequisites)
				{
					if (!ResearchPrerequisitesUtility.UnlockedDefsGroupedByPrerequisites(sowResearchPrerequisite).Any((Pair<ResearchPrerequisitesUtility.UnlockedHeader, List<Def>> x) => x.Second.Contains(plant)))
					{
						throw new InvalidOperationException("Plant absent from grouped research display: " + text3);
					}
				}
			}

			ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text3);
			if (namedSilentFail != null && string.IsNullOrWhiteSpace(EmptyResearchCompletion.CompletionText(namedSilentFail)))
			{
				throw new InvalidOperationException("Empty mechanic completion text: " + text3);
			}
		}

		Log.Message("[FIP Production Tree] Empty mechanic completion guard and grouped cultivation display tests passed.");
	}

	private static IEnumerable<MethodBase> TargetMethods()
	{
		Type type = AccessTools.TypeByName("TriumphantResearch.Window_ResearchComplete");
		MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "GetCategoryPath"));
		if (methodInfo != null)
		{
			yield return methodInfo;
		}
	}

	private static bool Prefix(DesignationCategoryDef category, ref string __result)
	{
		List<string> list = new List<string>();
		HashSet<DesignationCategoryDef> hashSet = new HashSet<DesignationCategoryDef>();
		while (category != null && hashSet.Add(category))
		{
			list.Insert(0, category.label ?? category.defName);
			DesignationCategoryDef designationCategoryDef = null;
			foreach (DefModExtension item in category.modExtensions ?? new List<DefModExtension>())
			{
				if (item != null && !(item.GetType().Name != "NestedCategoryExtension"))
				{
					designationCategoryDef = AccessTools.Field(item.GetType(), "parentCategory")?.GetValue(item) as DesignationCategoryDef;
					if (designationCategoryDef != null)
					{
						break;
					}
				}
			}

			category = designationCategoryDef;
		}

		__result = string.Join(" > ", list);
		return false;
	}

	private static bool Prepare()
	{
		return ((IEnumerable)TargetMethods()).GetEnumerator().MoveNext();
	}
}
