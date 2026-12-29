using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.RobCo;

public sealed class Recipe_Lobotomize : Recipe_Surgery
{
	public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
	{
		if (base.AvailableOnNow(thing, part) && thing is Pawn pawn && pawn.RaceProps.Humanlike && pawn.genes != null && !SyntheticPawnUtility.IsThinkTank(pawn))
		{
			return !pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == RobCoDefOf.RobCo_Gene_Lobotomized);
		}

		return false;
	}

	public override bool IsViolationOnPawn(Pawn pawn, BodyPartRecord part, Faction billDoerFaction)
	{
		if (pawn == null || !pawn.IsPrisonerOfColony)
		{
			return base.IsViolationOnPawn(pawn, part, billDoerFaction);
		}

		return true;
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		if (billDoer == null || !CheckSurgeryFail(billDoer, pawn, ingredients, part, bill))
		{
			if (billDoer != null)
			{
				TaleRecorder.RecordTale(TaleDefOf.DidSurgery, billDoer, pawn);
			}

			if (pawn?.genes != null && RobCoDefOf.RobCo_Gene_Lobotomized != null && !pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == RobCoDefOf.RobCo_Gene_Lobotomized))
			{
				pawn.genes.AddGene(RobCoDefOf.RobCo_Gene_Lobotomized, xenogene: false);
			}

			Messages.Message(pawn.LabelShortCap + " has been lobotomized and no longer experiences mood influences.", pawn, MessageTypeDefOf.NeutralEvent);
		}
	}
}
