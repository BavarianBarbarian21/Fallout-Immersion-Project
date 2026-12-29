using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompTargetEffect_PollinationFloraMutagen : CompTargetEffect
{
	public override void DoEffectOn(Pawn user, Thing target)
	{
		if (!(target is Pawn pawn))
		{
			Messages.Message("This mutagen can only be used on a pawn.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (!WestTekFloraMutationUtility.IsEligibleForSporeCarrierMutation(pawn))
		{
			Messages.Message("This subject is not compatible with pollination flora mutation.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		WestTekFloraMutationUtility.ApplySporeCarrierMutation(pawn);
		if (pawn.IsPrisoner && pawn.HostFaction?.IsPlayer == true)
		{
			Faction owner = pawn.HostFaction;
			pawn.guest.SetGuestStatus(null);
			pawn.SetFaction(owner);
		}

		ConsumeOne();
		Messages.Message(pawn.LabelShortCap + " becomes a Spore Carrier.", pawn, MessageTypeDefOf.PositiveEvent);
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
