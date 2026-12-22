using HarmonyLib;
using RimWorld.Planet;

namespace FIP.Progression;

[HarmonyPatch(typeof(World), "ExposeData")]
public static class World_ExposeData_Patch
{
	public static void Postfix()
	{
		State.ExposeData();
	}
}
