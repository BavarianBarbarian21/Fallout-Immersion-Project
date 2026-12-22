using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(Selector), "Select")]
public static class FIPDiscovery_Selector_Select_Patch
{
	public static void Postfix(Selector __instance, object obj)
	{
		if (obj is Thing thing && __instance.SingleSelectedThing == thing && FIPDiscoveryTracker.TryDiscover(thing, selectAfter: true))
		{
			__instance.ClearSelection();
			FIPDiscoveryQueue.TryShowNext();
		}
	}
}
