using UnityEngine;
using Verse;

namespace FIP.RobCo;

[StaticConstructorOnStartup]
public sealed class RobCoMod : Mod
{
	internal static RobCoModSettings Settings;
	private Texture2D mechIcon;
	private Texture2D MechIcon
	{
		get
		{
			if (mechIcon == null)
			{
				mechIcon = ContentFinder<Texture2D>.Get("FIP-RobCo/Misc/RobCo_AssaultronHeadUI", reportFailure: false);
			}

			return mechIcon;
		}
	}

	public RobCoMod(ModContentPack content) : base(content)
	{
		Settings = GetSettings<RobCoModSettings>();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			RobCoDefSettingsApplier.Initialize();
			ApplySettings();
		});
	}

	public override string SettingsCategory()
	{
		return "FIP - RobCo";
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Listing_Standard listing_Standard = new Listing_Standard();
		listing_Standard.Begin(inRect);
		Text.Font = GameFont.Medium;
		listing_Standard.Label("Immersive mechanoids");
		Text.Font = GameFont.Small;
		listing_Standard.Label("This option makes RobCo mechanoids the normal mechanoid content. Disable it to restore the original alternatives. It is enabled by default.");
		listing_Standard.GapLine();
		bool checkOn = Settings.onlyImmersiveMechanoids;
		Rect rect = listing_Standard.GetRect(28f);
		if (MechIcon != null)
		{
			GUI.DrawTexture(new Rect(rect.x, rect.y + 2f, 24f, 24f), MechIcon);
		}

		Widgets.CheckboxLabeled(new Rect(rect.x + 28f, rect.y, rect.width - 28f, rect.height), "Only immersive mechanoids", ref checkOn);
		TooltipHandler.TipRegion(rect, "Prevents original mechanoids from appearing in normal encounters and hides their boss-summoning buildings from the build menu. The original defs remain available for compatibility. Disable this option to restore the original alternatives. Enabled by default. Restart required; start a new world for encounter changes.");
		if (checkOn != Settings.onlyImmersiveMechanoids)
		{
			Settings.onlyImmersiveMechanoids = checkOn;
		}

		listing_Standard.End();
	}

	private static void ApplySettings()
	{
		RobCoDefSettingsApplier.Apply(Settings.onlyImmersiveMechanoids);
	}
}
