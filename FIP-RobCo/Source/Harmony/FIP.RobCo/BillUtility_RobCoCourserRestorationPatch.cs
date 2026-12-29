using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(BillUtility), "MakeNewBill")]
internal static class BillUtility_RobCoCourserRestorationPatch
{
	private static bool Prefix(RecipeDef recipe, Precept_ThingStyle precept, ref Bill __result)
	{
		if (recipe?.defName != "RobCo_RestoreQuestCourser")
		{
			return true;
		}
		__result = (Bill)new Bill_RestoreCourser(recipe, precept);
		return false;
	}
}
