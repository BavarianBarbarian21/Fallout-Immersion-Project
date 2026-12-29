using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

internal static class WestTekMutationUtility
{
	public const float SlanterRenderScale = 0.5f;
	public const float SuperMutantRenderScale = 1.2f;
	public static void ReplaceXenotype(Pawn pawn, XenotypeDef xenotype)
	{
		if (pawn?.genes == null || xenotype == null)
		{
			return;
		}

		foreach (Gene item in pawn.genes.GenesListForReading.Where((Gene g) => !WestTekSpecialUtility.IsSpecialGene(g.def)).ToList())
		{
			pawn.genes.RemoveGene(item);
		}

		WestTekAppearanceMutation.InstallXenotypeGenes(pawn, xenotype);
	}

	public static bool IsMutationBlockedXenotype(Pawn pawn)
	{
		if (IsSuperMutant(pawn))
		{
			return true;
		}

		XenotypeDef xenotypeDef = pawn?.genes?.Xenotype;
		if (xenotypeDef == null)
		{
			return false;
		}

		switch (xenotypeDef.defName)
		{
			case "FCP_Xenotype_MarkedMan":
			case "WestTek_Xenotype_Numen":
			case "FCP_Xenotype_Ghoul_Feral":
			case "WestTek_Xenotype_SLanter":
			case "Sanguophage":
			case "VRE_Strigoi":
			case "RobCo_ThinkTank":
			case "RobCo_Gen2Synth":
			case "RobCo_Gen3Synth":
			case "RobCo_Gen4Synth":
			case "FCP_Xenotype_Ghoul":
			case "FCP_Xenotype_Ghoul_Glowing_One":
			case "FCP_Xenotype_Ghoul_GlowingOne_Feral":
			case "WestTek_Xenotype_Overgrown":
			case "WestTek_Xenotype_SNuffy":
			case "Highmate":
			case "WestTek_Xenotype_SporeCarrier":
			case "WestTek_Xenotype_SuperMutantFirst":
			case "WestTek_Xenotype_SuperMutantSecond":
				return true;
			default:
				return false;
		}
	}

	public static bool IsSuperMutant(Pawn pawn)
	{
		return WestTekAppearanceMutation.IsSuperMutant(pawn);
	}

	public static bool IsSuperMutantXenotype(XenotypeDef xenotype)
	{
		string text = xenotype?.defName;
		if (text == "WestTek_Xenotype_SuperMutantFirst" || text == "WestTek_Xenotype_SuperMutantSecond")
		{
			return true;
		}

		return false;
	}

	public static bool HasNightkinGene(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return false;
		}

		return pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == WestTekDefOf.WestTek_Gene_Nightkin);
	}

	public static bool IsNightkinImplantEligible(Pawn pawn)
	{
		if (pawn != null && IsSuperMutant(pawn))
		{
			return !HasNightkinGene(pawn);
		}

		return false;
	}

	public static void ApplyNightkinGene(Pawn pawn)
	{
		if (IsNightkinImplantEligible(pawn) && pawn.genes != null)
		{
			pawn.genes.AddGene(WestTekDefOf.WestTek_Gene_Nightkin, xenogene: false);
			pawn.Drawer?.renderer?.SetAllGraphicsDirty();
			PortraitsCache.SetDirty(pawn);
		}
	}

	public static bool IsSuperMutantSlave(Pawn pawn)
	{
		if (pawn != null && pawn.IsSlaveOfColony)
		{
			return IsSuperMutant(pawn);
		}

		return false;
	}

	public static float GetRenderScale(Pawn pawn)
	{
		XenotypeDef xenotypeDef = pawn?.genes?.Xenotype;
		if (xenotypeDef == null)
		{
			return 1f;
		}

		if (xenotypeDef.defName == "WestTek_Xenotype_SLanter")
		{
			return 0.5f;
		}

		if (!IsSuperMutant(pawn))
		{
			return 1f;
		}

		return 1.2f;
	}
}
