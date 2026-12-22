using HarmonyLib;
using RimWorld;
using Verse;

namespace ProgressionAgriculture;

[HarmonyPatch(typeof(PlayerItemAccessibilityUtility), "Accessible")]
public static class PlayerItemAccessibilityUtility_Accessible_Patch
{
	public static void Postfix(ThingDef thing, int count, Map map, ref bool __result)
	{
		if (thing.GetCompProperties<CompProperties_UnlockCrop>() != null)
		{
			__result = false;
		}
	}
}
