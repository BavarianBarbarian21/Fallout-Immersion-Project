using RimWorld;
using Verse;
using Verse.Sound;

namespace FIP.WestTek;

public enum SuperMutantMutation
{
	Nightkin,
	Behemoth
}

public sealed class CompProperties_TargetEffectSuperMutantMutagen : CompProperties
{
	public SuperMutantMutation mutation;
	public CompProperties_TargetEffectSuperMutantMutagen()
	{
		compClass = typeof(CompTargetEffect_SuperMutantMutagen);
	}
}

public sealed class CompTargetable_SuperMutantMutagen : CompTargetable_SinglePawn
{
	private bool Eligible(Thing target)
	{
		return parent.GetComp<CompTargetEffect_SuperMutantMutagen>().CanApplyTo(target as Pawn).Accepted;
	}

	protected override TargetingParameters GetTargetingParameters()
	{
		TargetingParameters parameters = base.GetTargetingParameters();
		parameters.validator = target => Eligible(target.Thing);
		return parameters;
	}

	public override bool ValidateTarget(LocalTargetInfo target, bool showMessages = true)
	{
		AcceptanceReport report = parent.GetComp<CompTargetEffect_SuperMutantMutagen>().CanApplyTo(target.Pawn);
		if (!report.Accepted)
		{
			if (showMessages)
				Messages.Message(report.Reason, MessageTypeDefOf.RejectInput, historical: false);
			return false;
		}

		return base.ValidateTarget(target, showMessages);
	}
}

public sealed class CompTargetEffect_SuperMutantMutagen : CompTargetEffect
{
	private SuperMutantMutation Mutation => ((CompProperties_TargetEffectSuperMutantMutagen)props).mutation;

	public AcceptanceReport CanApplyTo(Pawn target)
	{
		if (target == null || target.Dead || !target.Spawned || !target.RaceProps.Humanlike || !target.RaceProps.IsFlesh || !WestTekMutationUtility.IsSuperMutant(target))
			return "Only living first- and second-generation WestTek super mutants on a map can receive this mutagen.";
		if (Mutation == SuperMutantMutation.Nightkin && WestTekMutationUtility.HasNightkinGene(target))
			return "This pawn already has the Nightkin implant.";
		return true;
	}

	public override void DoEffectOn(Pawn user, Thing target)
	{
		if (parent == null || parent.Destroyed || parent.stackCount < 1)
			return;
		Pawn subject = target as Pawn;
		AcceptanceReport report = CanApplyTo(subject);
		if (!report.Accepted || user == null || !user.Spawned || user.Dead || user.Map != subject.Map)
		{
			Messages.Message(report.Accepted ? "The mutagen must be used on the same map as its subject." : report.Reason, MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		Map map = subject.Map;
		IntVec3 cell = subject.Position;
		Pawn result = subject;
		if (Mutation == SuperMutantMutation.Nightkin)
		{
			WestTekMutationUtility.ApplyNightkinGene(subject);
			if (!WestTekMutationUtility.HasNightkinGene(subject))
				return;
		}
		else
		{
			result = PawnGenerator.GeneratePawn(WestTekDefOf.WestTek_SuperMutantBehemoth, Faction.OfPlayer);
			if (result == null)
				return;
			if (subject.Name != null)
				result.Name = subject.Name;
			GenSpawn.Spawn(result, cell, map);
			if (!result.Spawned)
				return;
			if (result.training != null)
			{
				foreach (TrainableDef trainable in DefDatabase<TrainableDef>.AllDefsListForReading)
					if (result.training.CanAssignToTrain(trainable).Accepted)
						result.training.Train(trainable, null, complete: true);
			}

			subject.DropAndForbidEverything();
			subject.DeSpawnOrDeselect();
			subject.Destroy();
		}

		parent.SplitOff(1).Destroy();
		SoundDef.Named("MechSerumUsed").PlayOneShot(new TargetInfo(cell, map));
		Messages.Message(Mutation == SuperMutantMutation.Nightkin ? result.LabelShort + " has been implanted with the Nightkin mutation." : "The mutagen finishes its work by collapsing the subject into a tame behemoth.", result, MessageTypeDefOf.PositiveEvent);
	}
}
