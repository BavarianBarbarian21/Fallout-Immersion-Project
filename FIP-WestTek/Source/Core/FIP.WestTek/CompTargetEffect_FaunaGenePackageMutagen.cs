using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompTargetEffect_FaunaGenePackageMutagen : CompTargetEffect
{
	private CompProperties_TargetEffectFaunaGenePackageMutagen Props => (CompProperties_TargetEffectFaunaGenePackageMutagen)props;

	public override void DoEffectOn(Pawn user, Thing target)
	{
		if (!(target is Pawn pawn))
		{
			Messages.Message("This mutagen can only be used on a pawn.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (!WestTekFaunaMutationUtility.IsSNuffy(pawn))
		{
			Messages.Message("This mutagen can only be used on S'Nuffies.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (Props.blockIfAnyFaunaPackageGenePresent && WestTekFaunaMutationUtility.HasAnyFaunaPackageGene(pawn))
		{
			Messages.Message("This pawn already carries a stabilized fauna package.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (Props.genesToAdd == null || Props.genesToAdd.Count == 0)
		{
			Messages.Message("This fauna mutagen has no configured genes.", MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (!Props.genesToAdd.Contains(WestTekDefOf.WestTek_Gene_ProcyonScrounger))
		{
			Gene gene = pawn.genes.GetGene(WestTekDefOf.WestTek_Gene_SLanterFeatures);
			if (gene != null)
			{
				pawn.genes.RemoveGene(gene);
			}
		}

		WestTekFaunaMutationUtility.AddEndogenesIfMissing(pawn, Props.genesToAdd.Where((GeneDef geneDef) => geneDef != null));
		WestTekFaunaMutationUtility.AssignRandomFurGene(pawn);
		WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
		WestTekFaunaMutationUtility.RefreshGraphics(pawn);
		ConsumeOne();
		Messages.Message(pawn.LabelShortCap + " now carries the " + Props.packageLabel + ".", pawn, MessageTypeDefOf.PositiveEvent);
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
