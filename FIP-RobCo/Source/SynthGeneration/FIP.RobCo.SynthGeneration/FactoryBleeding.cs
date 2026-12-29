using HarmonyLib;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn), "PostApplyDamage")]
public static class FactoryBleeding
{
	private static void Postfix(Pawn __instance)
	{
		if (SynthRules.FactoryChild(__instance))
		{
			SynthRules.SyncFactory(__instance);
		}
	}
}
