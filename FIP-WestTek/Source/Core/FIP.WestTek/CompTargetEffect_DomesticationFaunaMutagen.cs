using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompTargetEffect_DomesticationFaunaMutagen : CompTargetEffect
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
			Messages.Message("Domestication fauna mutagen can only be used on S'Lanter.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (WestTekFaunaMutationUtility.HasSkinwalkerMutation(pawn))
		{
			Messages.Message("This S'Lanter already carries the Skinwalker mutation and cannot be domesticated into a S'Nuffy line.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		WestTekFaunaMutationUtility.TransformSLanterIntoSNuffy(pawn);
		ConsumeOne();
		Messages.Message(pawn.LabelShortCap + " stabilizes into a S'Nuffy fauna strain.", pawn, MessageTypeDefOf.PositiveEvent);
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
