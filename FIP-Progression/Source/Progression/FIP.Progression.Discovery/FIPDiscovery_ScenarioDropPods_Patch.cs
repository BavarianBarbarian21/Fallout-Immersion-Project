using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(ScenPart_PlayerPawnsArriveMethod), "DoDropPods")]
public static class FIPDiscovery_ScenarioDropPods_Patch
{
	public static void Postfix(Map map, List<Thing> startingItems)
	{
		FIPDiscoveryTracker.MarkStartingThingsDiscovered(startingItems);
	}
}
