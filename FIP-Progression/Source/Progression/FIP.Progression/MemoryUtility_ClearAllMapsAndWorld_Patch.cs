using HarmonyLib;
using Verse.Profile;

namespace FIP.Progression;

[HarmonyPatch(typeof(MemoryUtility), "ClearAllMapsAndWorld")]
public static class MemoryUtility_ClearAllMapsAndWorld_Patch
{
	public static void Prefix()
	{
		State.Clear();
		MainTabWindow_FIPProgression.ResetSession();
	}
}
