using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public static class WestTekAppearanceMutation
{
	public static bool IsSuperMutant(Pawn pawn)
	{
		GeneDef namedSilentFail = DefDatabase<GeneDef>.GetNamedSilentFail("WestTek_Gene_SuperMutant");
		if (namedSilentFail != null)
		{
			if (pawn == null)
			{
				return false;
			}

			return pawn.genes?.HasActiveGene(namedSilentFail) == true;
		}

		return false;
	}

	public static void ApplyXenotype(Pawn pawn, XenotypeDef target)
	{
		if (pawn?.genes == null || target == null)
		{
			return;
		}

		List<GeneDef> bodies = target.genes.Where((GeneDef g) => !string.IsNullOrEmpty(g.GetModExtension<WestTekBodyAppearanceExtension>()?.texPath)).ToList();
		foreach (Gene item in pawn.genes.GenesListForReading.Where((Gene g) => bodies.Any((GeneDef b) => b != g.def && b.ConflictsWith(g.def))).ToList())
		{
			pawn.genes.RemoveGene(item);
		}

		InstallXenotypeGenes(pawn, target);
	}

	public static void InstallXenotypeGenes(Pawn pawn, XenotypeDef target)
	{
		pawn.genes.SetXenotypeDirect(target);
		foreach (GeneDef def in target.genes)
		{
			if (!pawn.genes.GenesListForReading.Any((Gene g) => g.def == def))
			{
				pawn.genes.AddGene(def, !target.inheritable);
			}
		}
	}
}
