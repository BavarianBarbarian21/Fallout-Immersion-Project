using HarmonyLib;
using RimWorld;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(Tradeable_Pawn), "ResolveTrade")]
public static class FIPDiscovery_TradeablePawn_ResolveTrade_Patch
{
	public static void Prefix(Tradeable_Pawn __instance)
	{
		FIPDiscoveryTracker.DiscoverBoughtItems(__instance);
	}
}
