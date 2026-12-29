using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompTargetEffect_UnrefinedFaunaMutagen : CompTargetEffect
{
	public override void DoEffectOn(Pawn user, Thing target)
	{
		if (!(target is Pawn pawn) || !WestTekFaunaMutationUtility.IsRaccoon(pawn))
		{
			Messages.Message("This mutagen can only be used on a raccoon.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (pawn.Dead || pawn.MapHeld == null)
		{
			Messages.Message("The raccoon must be alive and present on the map.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		Pawn pawn2 = WestTekFaunaMutationUtility.TransformRaccoonIntoSLanter(pawn);
		if (pawn2 == null)
		{
			Messages.Message("The fauna mutagen failed to stabilize.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		ConsumeOne();
		Messages.Message(pawn2.LabelShortCap + " emerges from the unstable FEV reaction as a S'Lanter.", pawn2, MessageTypeDefOf.PositiveEvent);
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
