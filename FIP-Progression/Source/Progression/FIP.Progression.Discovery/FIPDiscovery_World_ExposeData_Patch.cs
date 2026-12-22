using HarmonyLib;
using RimWorld.Planet;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(World), "ExposeData")]
public static class FIPDiscovery_World_ExposeData_Patch
{
	public static void Postfix()
	{
		FIPDiscoveryTracker.ExposeData();
	}
}
