using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ProgressionAgriculture;

public class CompUnlockCrop : ThingComp
{
	public CompProperties_UnlockCrop Props => (CompProperties_UnlockCrop)props;

	public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn pawn)
	{
		if (!GameComponent_UnlockedCrops.Instance.IsCropUnlocked(Props.cropDef))
		{
			yield return new FloatMenuOption("PA.UnlockCrop".Translate(Props.cropDef.label), delegate
			{
				QueueOpenJob(pawn);
			});
		}
		else
		{
			yield return new FloatMenuOption("PA.CropAlreadyUnlocked".Translate(Props.cropDef.label).CapitalizeFirst(), null);
		}
	}

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		foreach (Gizmo item in base.CompGetGizmosExtra())
		{
			yield return item;
		}

		Command_Action command_Action = new Command_Action
		{
			defaultLabel = "PA.UnlockCropGizmo".Translate(Props.cropDef.label),
			defaultDesc = "PA.UnlockCropGizmoDesc".Translate(Props.cropDef.label),
			icon = ContentFinder<Texture2D>.Get("FIP-Progression/Progression_SeedBundle"),
			action = ShowPawnSelectionMenu
		};
		if (GameComponent_UnlockedCrops.Instance.IsCropUnlocked(Props.cropDef))
		{
			command_Action.Disable("PA.CropAlreadyUnlocked".Translate(Props.cropDef.label).CapitalizeFirst());
		}
		else if (parent.Map == null)
		{
			command_Action.Disable("PA.SeedBundleNotOnMap".Translate());
		}

		yield return command_Action;
	}

	private void ShowPawnSelectionMenu()
	{
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (parent.Map == null)
		{
			list.Add(new FloatMenuOption("PA.SeedBundleNotOnMap".Translate(), null));
			Find.WindowStack.Add(new FloatMenu(list));
			return;
		}

		foreach (Pawn item in parent.Map.mapPawns.FreeColonistsSpawned)
		{
			Pawn localPawn = item;
			string labelShortCap = localPawn.LabelShortCap;
			if (localPawn.Downed)
			{
				list.Add(new FloatMenuOption("PA.CannotOpenSeedBundleDowned".Translate(labelShortCap), null));
				continue;
			}

			if (!localPawn.CanReserveAndReach(parent, PathEndMode.ClosestTouch, Danger.Deadly))
			{
				list.Add(new FloatMenuOption("PA.CannotOpenSeedBundleUnreachable".Translate(labelShortCap), null));
				continue;
			}

			list.Add(new FloatMenuOption(labelShortCap, delegate
			{
				QueueOpenJob(localPawn);
			}));
		}

		if (list.Count == 0)
		{
			list.Add(new FloatMenuOption("PA.NoColonistsCanOpenSeedBundle".Translate(), null));
		}

		Find.WindowStack.Add(new FloatMenu(list));
	}

	private void QueueOpenJob(Pawn pawn)
	{
		Job job = JobMaker.MakeJob(PA_DefOf.UnlockCrop, parent);
		pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
	}

	public void Unlock()
	{
		GameComponent_UnlockedCrops.Instance.UnlockCrop(Props.cropDef);
		parent.Destroy();
	}

	public override string TransformLabel(string label)
	{
		if (GameComponent_UnlockedCrops.Instance.IsCropUnlocked(Props.cropDef))
		{
			return "PA.UnlockedSeedLabel".Translate(label);
		}

		return base.TransformLabel(label);
	}
}
