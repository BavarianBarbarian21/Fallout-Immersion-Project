using HarmonyLib;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn), "TickRare")]
public static class FactoryPassions
{
	private static void Postfix(Pawn __instance)
	{
		if (SynthRules.FactoryChild(__instance))
		{
			SynthRules.SyncFactory(__instance);
		}
	}
}
