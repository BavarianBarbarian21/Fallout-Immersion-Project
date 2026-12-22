using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace ProgressionAgriculture;

public class GameComponent_UnlockedCrops : GameComponent
{
	private HashSet<ThingDef> unlockedCrops = new HashSet<ThingDef>();

	private bool seedBundleTipShown;

	public static GameComponent_UnlockedCrops Instance;

	public bool SeedBundleTipShown => seedBundleTipShown;

	public GameComponent_UnlockedCrops()
	{
		Instance = this;
	}

	public GameComponent_UnlockedCrops(Game game)
	{
		Instance = this;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref unlockedCrops, "unlockedCrops", LookMode.Def);
		unlockedCrops = unlockedCrops ?? new HashSet<ThingDef>();
		Scribe_Values.Look(ref seedBundleTipShown, "seedBundleTipShown", defaultValue: false);
		Instance = this;
	}

	public void MarkSeedBundleTipShown()
	{
		seedBundleTipShown = true;
	}

	public bool IsCropUnlocked(ThingDef cropDef)
	{
		if (!DefGenerator_GenerateImpliedDefs_PreResolve_Patch.sowableCrops.Contains(cropDef))
		{
			return true;
		}
		return unlockedCrops.Contains(cropDef);
	}

	[DebugAction("General", "Unlock all crops", false, false, false, false, false, 0, false, actionType = DebugActionType.Action)]
	public static void UnlockAllCrops()
	{
		foreach (ThingDef sowableCrop in DefGenerator_GenerateImpliedDefs_PreResolve_Patch.sowableCrops)
		{
			if (!Instance.IsCropUnlocked(sowableCrop))
			{
				Instance.unlockedCrops.Add(sowableCrop);
			}
		}
	}

	public void UnlockCrop(ThingDef cropDef)
	{
		unlockedCrops.Add(cropDef);
		Find.LetterStack.ReceiveLetter("PA.CropUnlocked".Translate(cropDef.LabelCap), "PA.CropUnlockedDesc".Translate(cropDef.label), LetterDefOf.PositiveEvent);
	}
}
