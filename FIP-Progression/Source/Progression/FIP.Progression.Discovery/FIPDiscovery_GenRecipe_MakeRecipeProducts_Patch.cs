using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(GenRecipe), "MakeRecipeProducts")]
public static class FIPDiscovery_GenRecipe_MakeRecipeProducts_Patch
{
	public static IEnumerable<Thing> Postfix(IEnumerable<Thing> __result)
	{
		foreach (Thing item in __result)
		{
			FIPDiscoveryTracker.DiscoverCraftedProduct(item);
			yield return item;
		}
	}
}
