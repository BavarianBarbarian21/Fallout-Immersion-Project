using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.RobCo;

internal static class WestTekSynthGeneUtility
{
	public static bool HasGene(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes == null || geneDef == null)
		{
			return false;
		}

		return pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == geneDef);
	}

	public static bool IsSynthEndogeneCandidate(Gene gene)
	{
		if (gene?.def == null)
		{
			return false;
		}

		WestTekSynthGeneExtension modExtension = gene.def.GetModExtension<WestTekSynthGeneExtension>();
		if (modExtension == null || !modExtension.isSynthEndogene)
		{
			return false;
		}

		if (gene.def != RobCoDefOf.RobCo_Gene_SynthComponents)
		{
			return gene.def != RobCoDefOf.RobCo_Gene_Courser;
		}

		return false;
	}

	public static List<Gene> GetExistingSynthEndogeneCandidates(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return new List<Gene>();
		}

		return pawn.genes.Endogenes.Where(IsSynthEndogeneCandidate).ToList();
	}

	public static void ResolveSynthComponentsDailyDecay(Pawn pawn, Gene synthComponentsGene)
	{
		if (pawn?.genes == null || synthComponentsGene == null)
		{
			return;
		}

		List<Gene> existingSynthEndogeneCandidates = GetExistingSynthEndogeneCandidates(pawn);
		if (existingSynthEndogeneCandidates.Count > 0)
		{
			Gene gene = existingSynthEndogeneCandidates.RandomElement();
			pawn.genes.RemoveGene(gene);
			if (pawn.Faction == Faction.OfPlayer)
			{
				Messages.Message($"{pawn.LabelShortCap} loses the synth endogene {gene.def.LabelCap}.", pawn, MessageTypeDefOf.NeutralEvent);
			}

			RefreshGraphics(pawn);
		}
		else
		{
			ReplaceSynthComponentsWithCourser(pawn, synthComponentsGene);
		}
	}

	private static void ReplaceSynthComponentsWithCourser(Pawn pawn, Gene synthComponentsGene)
	{
		if (pawn?.genes != null)
		{
			pawn.genes.RemoveGene(synthComponentsGene);
			if (!HasGene(pawn, RobCoDefOf.RobCo_Gene_Courser))
			{
				pawn.genes.AddGene(RobCoDefOf.RobCo_Gene_Courser, xenogene: false);
			}

			if (pawn.Faction == Faction.OfPlayer)
			{
				Messages.Message(pawn.LabelShortCap + "'s unstable synth components collapse into a stable Courser-grade framework.", pawn, MessageTypeDefOf.PositiveEvent);
			}

			RefreshGraphics(pawn);
		}
	}

	public static void RefreshGraphics(Pawn pawn)
	{
		pawn?.Drawer?.renderer?.SetAllGraphicsDirty();
		if (pawn != null)
		{
			PortraitsCache.SetDirty(pawn);
		}
	}
}
