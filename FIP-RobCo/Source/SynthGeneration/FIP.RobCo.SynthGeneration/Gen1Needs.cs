using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(Pawn_NeedsTracker), "ShouldHaveNeed")]
public static class Gen1Needs
{
	private static bool Prefix(Pawn ___pawn, NeedDef nd, ref bool __result)
	{
		if (SynthRules.Gen1(___pawn) && !nd.playerMechsOnly)
		{
			__result = false;
			return false;
		}

		return true;
	}
}
