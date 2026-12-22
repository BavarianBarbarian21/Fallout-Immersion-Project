using HarmonyLib;
using RimWorld;

namespace FIP.Progression;

[HarmonyPatch(typeof(Scenario), "PostGameStart")]
public static class Scenario_PostGameStart_Patch
{
	public static void Postfix()
	{
		State.startingScenarioTechLevel = Faction.OfPlayer.def.techLevel;
	}
}
