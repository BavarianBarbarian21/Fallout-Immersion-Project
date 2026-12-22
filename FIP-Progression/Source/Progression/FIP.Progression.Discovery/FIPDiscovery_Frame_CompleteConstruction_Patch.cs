using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(Frame), "CompleteConstruction")]
public static class FIPDiscovery_Frame_CompleteConstruction_Patch
{
	public struct PatchState
	{
		public Map map;

		public IntVec3 position;
	}

	public static void Prefix(Frame __instance, out PatchState __state)
	{
		__state = new PatchState
		{
			map = __instance.Map,
			position = __instance.Position
		};
	}

	public static void Postfix(Frame __instance, PatchState __state)
	{
		if (__instance.def.entityDefToBuild is ThingDef def && __state.map != null)
		{
			Thing thing = __state.map.thingGrid.ThingAt(__state.position, def);
			if (thing != null && FIPDiscoveryTracker.TryDiscover(thing))
			{
				FIPDiscoveryQueue.TryShowNext();
			}
		}
	}
}
