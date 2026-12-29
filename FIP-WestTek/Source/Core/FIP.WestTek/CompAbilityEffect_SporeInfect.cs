using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompAbilityEffect_SporeInfect : CompAbilityEffect
{
	public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
	{
		base.Apply(target, dest);
		Pawn pawn = parent.pawn;
		Pawn pawn2 = target.Pawn;
		if (pawn != null && pawn2 != null)
		{
			if (!WestTekFloraMutationUtility.HasGene(pawn, WestTekDefOf.WestTek_Gene_SporeCarrier))
			{
				Messages.Message("This pawn does not carry infectious spores.", MessageTypeDefOf.RejectInput, historical: false);
				return;
			}

			if (!WestTekFloraMutationUtility.IsEligibleForSporeCarrierMutation(pawn2))
			{
				Messages.Message("The target is not compatible with spore infection.", MessageTypeDefOf.RejectInput, historical: false);
				return;
			}

			WestTekFloraMutationUtility.ApplySporeCarrierMutation(pawn2);
			Messages.Message(pawn2.LabelShortCap + " is overtaken by infectious FEV spores.", pawn2, MessageTypeDefOf.NegativeEvent);
		}
	}

	public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
	{
		Pawn pawn = target.Pawn;
		if (pawn == null)
		{
			return false;
		}

		return WestTekFloraMutationUtility.IsEligibleForSporeCarrierMutation(pawn);
	}
}
