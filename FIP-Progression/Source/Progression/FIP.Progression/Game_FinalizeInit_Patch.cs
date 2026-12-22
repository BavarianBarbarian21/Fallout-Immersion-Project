using HarmonyLib;
using Verse;

namespace FIP.Progression;

[HarmonyPatch(typeof(Game), "FinalizeInit")]
public static class Game_FinalizeInit_Patch
{
	public static void Postfix()
	{
		if (!State.initialized)
		{
			State.initialized = true;
			State.EnsureDefaultAnchors();
		}
	}
}
