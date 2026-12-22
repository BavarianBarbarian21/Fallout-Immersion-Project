using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace FIP.Progression;

[StaticConstructorOnStartup]
public static class SuppressStartupFeaturePopups
{
	static SuppressStartupFeaturePopups()
	{
		LongEventHandler.ExecuteWhenFinished(Install);
	}

	private static void Install()
	{
		try
		{
			Type type = AccessTools.TypeByName("Brrainz.ModFeatures");
			if (!(type == null))
			{
				Harmony harmony = new Harmony("FIP.Progression.SuppressStartupFeaturePopups");
				HarmonyMethod blocker = new HarmonyMethod(typeof(SuppressStartupFeaturePopups), "Block");
				PatchIfPresent(harmony, AccessTools.Method(type, "Game_FinalizeInit_Postfix"), blocker);
				PatchIfPresent(harmony, AccessTools.Method(type, "Root_Update_Postfix"), blocker);
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[FIP Progression] Could not suppress third-party startup feature popups: " + ex.Message);
		}
	}

	private static void PatchIfPresent(Harmony harmony, MethodInfo original, HarmonyMethod blocker)
	{
		if (original != null)
		{
			harmony.Patch(original, blocker);
		}
	}

	public static bool Block()
	{
		return false;
	}
}
