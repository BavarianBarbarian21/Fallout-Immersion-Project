using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompTargetEffect_SkinwalkerFaunaMutagen : CompTargetEffect
{
	public override void DoEffectOn(Pawn user, Thing target)
	{
		if (!(target is Pawn pawn))
		{
			Messages.Message("This mutagen can only be used on a pawn.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (!WestTekFaunaMutationUtility.IsSLanter(pawn))
		{
			Messages.Message("Skinwalker fauna mutagen can only be used on S'Lanter.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (WestTekFaunaMutationUtility.HasSkinwalkerMutation(pawn))
		{
			Messages.Message("This S'Lanter already carries the experimental Skinwalker mutation.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		WestTekFaunaMutationUtility.ApplyExperimentalSkinwalkerMutation(pawn);
		ConsumeOne();
		Messages.Message(pawn.LabelShortCap + " is now carrying the Skinwalker mutation.", pawn, MessageTypeDefOf.PositiveEvent);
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
