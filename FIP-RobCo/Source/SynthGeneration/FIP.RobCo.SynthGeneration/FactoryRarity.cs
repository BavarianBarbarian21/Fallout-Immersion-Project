using HarmonyLib;
using RimWorld;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(PawnBioAndNameGenerator), "BackstorySelectionWeight")]
public static class FactoryRarity
{
	private static void Postfix(BackstoryDef bs, ref float __result)
	{
		if (bs.defName == "RobCo_FactorySettings")
		{
			__result *= 0.1f;
		}
	}
}
