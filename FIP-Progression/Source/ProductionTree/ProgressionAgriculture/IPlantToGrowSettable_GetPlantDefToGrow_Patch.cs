using System;
using System.Collections.Generic;
using System.Reflection;
using FIP.Progression.ProductionTree;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ProgressionAgriculture;

[StaticConstructorOnStartup]
public static class IPlantToGrowSettable_GetPlantDefToGrow_Patch
{
	public static bool allowVanilla;

	static IPlantToGrowSettable_GetPlantDefToGrow_Patch()
	{
		foreach (MethodBase item in TargetMethods())
		{
			FIPTechTreeMod.Harmony.Patch(item, null, new HarmonyMethod(AccessTools.Method(typeof(IPlantToGrowSettable_GetPlantDefToGrow_Patch), "Postfix")));
		}
	}

	public static IEnumerable<MethodBase> TargetMethods()
	{
		Type interfaceType = typeof(IPlantToGrowSettable);
		foreach (Type allType in GenTypes.AllTypes)
		{
			if (allType != interfaceType && interfaceType.IsAssignableFrom(allType))
			{
				MethodInfo methodInfo = AccessTools.DeclaredMethod(allType, "GetPlantDefToGrow");
				if (methodInfo != null)
				{
					yield return methodInfo;
				}
			}
		}
	}

	public static void Postfix(ref ThingDef __result)
	{
		if (!allowVanilla && __result != null && !GameComponent_UnlockedCrops.Instance.IsCropUnlocked(__result))
		{
			__result = null;
		}
	}
}
