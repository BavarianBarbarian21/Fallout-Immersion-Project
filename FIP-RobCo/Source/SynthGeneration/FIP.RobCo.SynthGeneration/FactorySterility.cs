using HarmonyLib;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn), "Sterile")]
public static class FactorySterility
{
	private static void Postfix(Pawn __instance, ref bool __result)
	{
		if (SynthRules.FactoryChild(__instance))
		{
			__result = true;
		}
	}
}
