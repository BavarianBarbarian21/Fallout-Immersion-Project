using HarmonyLib;
using RimWorld;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(Tradeable), "ResolveTrade")]
public static class FIPDiscovery_Tradeable_ResolveTrade_Patch
{
	public static void Prefix(Tradeable __instance)
	{
		FIPDiscoveryTracker.DiscoverBoughtItems(__instance);
	}
}
