using UnityEngine;
using Verse;

namespace FIP.WestTek;

public sealed class WestTekMod : Mod
{
	internal static WestTekModSettings Settings;
	public WestTekMod(ModContentPack content) : base(content)
	{
		Settings = GetSettings<WestTekModSettings>();
	}

	public override string SettingsCategory()
	{
		return "FIP - WestTek";
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Listing_Standard listing_Standard = new Listing_Standard();
		listing_Standard.Begin(inRect);
		Text.Font = GameFont.Medium;
		listing_Standard.Label("Immersive xenotypes");
		Text.Font = GameFont.Small;
		listing_Standard.Label("WestTek's Fallout factions, scenarios and xenotypes stay enabled. This additional failsafe redirects original RimWorld and unsupported VRE xenotypes to their Fallout counterparts. Disable it to permit original xenotypes in other generation sources as well. Enabled by default.");
		listing_Standard.GapLine();
		bool checkOn = Settings.onlyImmersiveXenotypes;
		listing_Standard.CheckboxLabeled("Only immersive xenotypes", ref checkOn, "Redirects original xenotypes in remaining faction, event and pawn-generation sources to the WestTek selection. Keeps their definitions for compatibility. Disabling this failsafe does not undo fixed Fallout content. Other mods' custom xenotypes remain available. Restart required; use a new world.");
		if (checkOn != Settings.onlyImmersiveXenotypes)
		{
			Settings.onlyImmersiveXenotypes = checkOn;
		}

		listing_Standard.End();
	}
}
