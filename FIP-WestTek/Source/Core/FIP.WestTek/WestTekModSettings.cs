using Verse;

namespace FIP.WestTek;

public sealed class WestTekModSettings : ModSettings
{
	public bool onlyImmersiveXenotypes = true;
	public override void ExposeData()
	{
		bool num = Scribe.mode == LoadSaveMode.LoadingVars;
		bool flag = num && Scribe.loader.curXmlParent?["onlyImmersiveXenotypes"] != null;
		bool flag2 = num && Scribe.loader.curXmlParent?["restoreXenotypes"] != null;
		Scribe_Values.Look(ref onlyImmersiveXenotypes, "onlyImmersiveXenotypes", defaultValue: true);
		if (num && !flag && flag2)
		{
			bool value = true;
			Scribe_Values.Look(ref value, "restoreXenotypes", defaultValue: true);
			onlyImmersiveXenotypes = !value;
		}
	}
}
