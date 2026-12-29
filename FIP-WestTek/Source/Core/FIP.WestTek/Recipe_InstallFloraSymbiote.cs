using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class Recipe_InstallFloraSymbiote : Recipe_InstallArtificialBodyPart
{
	public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
	{
		if (!base.AvailableOnNow(thing, part))
		{
			return false;
		}

		if (thing is Pawn pawn && pawn.RaceProps.Humanlike)
		{
			return pawn.RaceProps.IsFlesh;
		}

		return false;
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		base.ApplyOnPawn(pawn, part, billDoer, ingredients, bill);
		WestTekFloraMutationUtility.ApplyRandomSymbiosisGeneFromImplants(pawn);
		if (WestTekFloraMutationUtility.TryApplyOvergrownMutation(pawn))
		{
			Messages.Message(pawn.LabelShortCap + " is overtaken by symbiotic flora and becomes Overgrown.", pawn, MessageTypeDefOf.PositiveEvent);
		}
	}
}
