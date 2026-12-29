using HarmonyLib;
using Verse;

namespace FIP.PrewarRelics;

public sealed class PrewarRelicsMod : Mod
{
	public PrewarRelicsMod(ModContentPack content) : base(content)
	{
		new Harmony("FIP.PrewarRelics").PatchAll();
	}
}
