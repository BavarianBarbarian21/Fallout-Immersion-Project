using System.Collections.Generic;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace ProgressionAgriculture;

public class JobDriver_UnlockCrop : JobDriver
{
	public override string GetReport()
	{
		return job.def.reportString.Formatted(Comp().Props.cropDef.label);
	}

	private CompUnlockCrop Comp()
	{
		return base.TargetA.Thing.TryGetComp<CompUnlockCrop>();
	}

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		return pawn.Reserve(base.TargetA, job, 1, -1, null, errorOnFailed);
	}

	public override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedOrNull(TargetIndex.A);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch);
		yield return Toils_General.Wait(60).WithProgressBarToilDelay(TargetIndex.A);
		yield return Toils_General.Do(delegate
		{
			CompUnlockCrop compUnlockCrop = Comp();
			if (compUnlockCrop != null)
			{
				PA_DefOf.PA_OpenSeedBundle.PlayOneShot(SoundInfo.InMap(new TargetInfo(base.TargetA.Thing.Position, base.TargetA.Thing.Map)));
				compUnlockCrop.Unlock();
			}
		});
	}
}
