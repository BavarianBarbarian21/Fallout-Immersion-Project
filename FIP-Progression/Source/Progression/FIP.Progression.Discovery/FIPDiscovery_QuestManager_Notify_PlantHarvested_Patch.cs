using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(QuestManager), "Notify_PlantHarvested")]
public static class FIPDiscovery_QuestManager_Notify_PlantHarvested_Patch
{
	public static void Postfix(Pawn worker, Thing harvested)
	{
		if (worker?.Faction == Faction.OfPlayer)
		{
			FIPDiscoveryTracker.DiscoverHarvestedThing(harvested);
		}
	}
}
