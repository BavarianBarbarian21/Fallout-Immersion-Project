using System;
using HarmonyLib;
using Verse;

namespace FIP.Progression.ProductionTree;

[StaticConstructorOnStartup]
public static class LayoutSaveCompatibility
{
	static LayoutSaveCompatibility()
	{
		Harmony harmony = new Harmony("FIP.Progression.LegacyLayoutNames");
		HarmonyMethod prefix = new HarmonyMethod(typeof(LayoutSaveCompatibility), "LegacyTypePrefix");
		harmony.Patch(AccessTools.Method(typeof(BackCompatibility), "GetBackCompatibleType"), prefix);
		harmony.Patch(AccessTools.Method(typeof(BackCompatibility), "GetBackCompatibleTypeDirect"), prefix);
	}

	private static bool LegacyTypePrefix(string __1, ref Type __result)
	{
		if (__1 != "FEP.MiniMod.TechTree.V1.FEPTechTreeGameComponent")
		{
			return true;
		}

		__result = AccessTools.TypeByName("FIP.Progression.ProductionTree.FIPTechTreeGameComponent");
		return __result == null;
	}

	public static void ExposeLayoutVersion(ref int value)
	{
		string text = "FIP_ProductionTree_LayoutVersion";
		if (Scribe.mode == LoadSaveMode.LoadingVars && Scribe.loader.curXmlParent?[text] == null)
		{
			text = "FEP_MiniTechTree_LayoutVersion";
		}

		Scribe_Values.Look(ref value, text, 0);
	}
}
