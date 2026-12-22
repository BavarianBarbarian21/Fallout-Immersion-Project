using HarmonyLib;
using Verse.Profile;

namespace FIP.Progression.Discovery;

[HarmonyPatch(typeof(MemoryUtility), "ClearAllMapsAndWorld")]
public static class FIPDiscovery_MemoryUtility_Clear_Patch
{
	public static void Prefix()
	{
		FIPDiscoveryTracker.Reset();
	}
}
