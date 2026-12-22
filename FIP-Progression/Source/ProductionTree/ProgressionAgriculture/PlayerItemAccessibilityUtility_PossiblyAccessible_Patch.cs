using HarmonyLib;
using RimWorld;
using Verse;

namespace ProgressionAgriculture;

[HarmonyPatch(typeof(PlayerItemAccessibilityUtility), "PossiblyAccessible")]
public static class PlayerItemAccessibilityUtility_PossiblyAccessible_Patch
{
	public static void Postfix(ThingDef thing, int count, Map map, ref bool __result)
	{
		if (thing.GetCompProperties<CompProperties_UnlockCrop>() != null)
		{
			__result = false;
		}
	}
}
