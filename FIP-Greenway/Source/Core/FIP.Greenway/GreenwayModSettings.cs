using Verse;

namespace FIP.Greenway;

public sealed class GreenwayModSettings : ModSettings
{
	public bool onlyImmersiveIdeologyOrigins = true;

	public bool onlyImmersiveMemes = true;

	public bool onlyImmersiveFactions = true;

	public bool greenTreefather;

	public override void ExposeData()
	{
		LookImmersive(ref onlyImmersiveIdeologyOrigins, "onlyImmersiveIdeologyOrigins", "restoreIdeologyOrigins");
		LookImmersive(ref onlyImmersiveMemes, "onlyImmersiveMemes", "restoreMemes");
		LookImmersive(ref onlyImmersiveFactions, "onlyImmersiveFactions", "restoreFactions");
		Scribe_Values.Look(ref greenTreefather, "greenTreefather", defaultValue: false);
	}

	private static void LookImmersive(ref bool value, string key, string legacyKey)
	{
		bool num = Scribe.mode == LoadSaveMode.LoadingVars;
		bool flag = num && Scribe.loader.curXmlParent?[key] != null;
		bool flag2 = num && Scribe.loader.curXmlParent?[legacyKey] != null;
		Scribe_Values.Look(ref value, key, defaultValue: true);
		if (num && !flag && flag2)
		{
			bool value2 = false;
			Scribe_Values.Look(ref value2, legacyKey, defaultValue: false);
			value = !value2;
		}
	}
}
