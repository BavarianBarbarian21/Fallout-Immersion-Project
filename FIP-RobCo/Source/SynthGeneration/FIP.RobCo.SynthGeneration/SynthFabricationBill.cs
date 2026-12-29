using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(BillUtility), "MakeNewBill")]
public static class SynthFabricationBill
{
	private static void Postfix(RecipeDef recipe, Precept_ThingStyle precept, ref Bill __result)
	{
		if (recipe.defName.StartsWith("RobCo_FabricateGen"))
		{
			__result = new Bill_FabricateSynth(recipe, precept);
		}
	}
}
