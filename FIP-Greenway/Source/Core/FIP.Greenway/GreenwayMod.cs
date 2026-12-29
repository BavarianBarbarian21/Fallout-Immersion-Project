using UnityEngine;
using RimWorld;
using Verse;

namespace FIP.Greenway;

public sealed class GreenwayMod : Mod
{
	internal static GreenwayModSettings Settings;

	public GreenwayMod(ModContentPack content)
		: base(content)
	{
		Settings = GetSettings<GreenwayModSettings>();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			GreenwayVanillaIdeologyOriginApplier.Initialize();
			GreenwayVanillaMemeApplier.Initialize();
			GreenwayVanillaIdeologyFactionApplier.Initialize();
			GreenwayVanillaExpandedFactionMemeApplier.Initialize();
			ApplySettings();
		});
	}

	public override string SettingsCategory()
	{
		return "FIP - Greenway";
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Listing_Standard listing_Standard = new Listing_Standard();
		listing_Standard.Begin(inRect);
		Text.Font = GameFont.Medium;
		listing_Standard.Label("Immersive ideology");
		Text.Font = GameFont.Small;
		listing_Standard.Label("These options hide ideology content that does not fit FIP. Disable an option to restore that content. All options are enabled by default.");
		listing_Standard.GapLine();
		bool checkOn = Settings.onlyImmersiveIdeologyOrigins;
		listing_Standard.CheckboxLabeled("Only immersive ideology origins", ref checkOn, "Removes certain original ideology origins from player choice and randomly generated ideologies. Disable this option to restore them. Enabled by default. Restart required.");
		bool checkOn2 = Settings.onlyImmersiveMemes;
		listing_Standard.CheckboxLabeled("Only immersive memes", ref checkOn2, "Removes certain original ideology memes that do not fit FIP. Disable this option to restore them. Enabled by default. Restart required.");
		bool checkOn3 = Settings.onlyImmersiveFactions;
		listing_Standard.CheckboxLabeled("Only immersive factions", ref checkOn3, "Removes certain original faction variants that Greenway replaces. Disable this option to restore them. Enabled by default. Restart required; start a new world after changing it.");
		if (checkOn != Settings.onlyImmersiveIdeologyOrigins || checkOn2 != Settings.onlyImmersiveMemes || checkOn3 != Settings.onlyImmersiveFactions)
		{
			Settings.onlyImmersiveIdeologyOrigins = checkOn;
			Settings.onlyImmersiveMemes = checkOn2;
			Settings.onlyImmersiveFactions = checkOn3;
		}
		listing_Standard.GapLine();
		listing_Standard.CheckboxLabeled("Green Treefather", ref Settings.greenTreefather, "Use green foliage instead of orange. Stumps remain unchanged. Disabled by default. Restart required.");
		listing_Standard.End();
	}

	private static void ApplySettings()
	{
		GreenwayVanillaMemeApplier.Apply(Settings.onlyImmersiveMemes);
		GreenwayVanillaIdeologyOriginApplier.Apply(Settings.onlyImmersiveIdeologyOrigins);
		GreenwayVanillaExpandedFactionMemeApplier.Apply(Settings.onlyImmersiveMemes, Settings.onlyImmersiveIdeologyOrigins);
		GreenwayVanillaIdeologyFactionApplier.Apply(Settings.onlyImmersiveFactions);
		ThingDef tree = DefDatabase<ThingDef>.GetNamed("Plant_TreeGauranlen");
		string path = "FIP-Greenway/Treefather/Greenway_Treefather" + (Settings.greenTreefather ? "A" : "B");
		var graphic = new GraphicData();
		graphic.CopyFrom(tree.graphicData);
		graphic.texPath = path;
		tree.graphicData = graphic;
		tree.graphic = graphic.Graphic;
		if (tree.uiIconPath.NullOrEmpty())
		{
			tree.uiIcon = (Texture2D)tree.graphic.MatSingle.mainTexture;
			tree.uiIconMaterial = tree.graphic.MatSingle;
		}
		Graphic Foliage(Graphic previous) => previous == null ? null : GraphicDatabase.Get(previous.GetType(), path, previous.Shader, previous.drawSize, previous.Color, previous.ColorTwo);
		tree.plant.immatureGraphic = Foliage(tree.plant.immatureGraphic);
		tree.plant.snowOverlayGraphic = Foliage(tree.plant.snowOverlayGraphic);
		tree.plant.immatureSnowOverlayGraphic = Foliage(tree.plant.immatureSnowOverlayGraphic);
	}
}
