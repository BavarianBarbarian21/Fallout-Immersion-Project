using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.RobCo;

public sealed class Recipe_CreateThinkTank : Recipe_Surgery
{
	public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
	{
		if (base.AvailableOnNow(thing, part) && thing is Pawn pawn && pawn.RaceProps.Humanlike && pawn.genes != null)
		{
			return !SyntheticPawnUtility.IsThinkTank(pawn);
		}

		return false;
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		if (billDoer == null || !CheckSurgeryFail(billDoer, pawn, ingredients, part, bill))
		{
			if (billDoer != null)
			{
				TaleRecorder.RecordTale(TaleDefOf.DidSurgery, billDoer, pawn);
			}

			SyntheticPawnUtility.ConvertToThinkTank(pawn);
			Messages.Message(pawn.LabelShortCap + "'s brain has been transferred into a Think Tank chassis.", pawn, MessageTypeDefOf.PositiveEvent);
		}
	}
}
