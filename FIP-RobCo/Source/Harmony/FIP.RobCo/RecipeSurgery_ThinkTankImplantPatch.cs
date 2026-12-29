using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(Recipe_Surgery), "AvailableOnNow")]
internal static class RecipeSurgery_ThinkTankImplantPatch
{
	private static void Postfix(Recipe_Surgery __instance, Thing thing, ref bool __result)
	{
		if (__result && thing is Pawn pawn && SyntheticPawnUtility.IsThinkTank(pawn))
		{
			Type type = __instance.recipe?.workerClass;
			RecipeDef recipe = __instance.recipe;
			bool num = recipe != null && (recipe.addsHediff?.countsAsAddedPartOrImplant ?? false);
			bool flag = type != null && (typeof(Recipe_InstallArtificialBodyPart).IsAssignableFrom(type) || typeof(Recipe_InstallImplant).IsAssignableFrom(type));
			if (num || flag)
			{
				__result = false;
			}
		}
	}
}
