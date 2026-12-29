using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompTargetEffect_CultivationFloraMutagen : CompTargetEffect
{
	public override void DoEffectOn(Pawn user, Thing target)
	{
		if (!(target is Pawn pawn))
		{
			Messages.Message("This mutagen can only be used on a pawn.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (!WestTekFloraMutationUtility.IsEligibleForNumenMutation(pawn))
		{
			Messages.Message("This subject needs at least one plant symbiote and a compatible human xenotype.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		WestTekFloraMutationUtility.ApplyNumenMutation(pawn);
		ConsumeOne();
		Messages.Message(pawn.LabelShortCap + " cultivates into a Numen flora strain.", pawn, MessageTypeDefOf.PositiveEvent);
	}

	private void ConsumeOne()
	{
		if (parent != null && !parent.Destroyed)
		{
			if (parent.stackCount > 1)
			{
				parent.SplitOff(1).Destroy();
			}
			else
			{
				parent.Destroy();
			}
		}
	}
}
