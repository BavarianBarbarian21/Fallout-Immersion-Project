using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class ThoughtWorker_WestTek_HeterotrophDark : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn pawn)
	{
		if (!WestTekFloraGeneUtility.HasGene(pawn, WestTekDefOf.WestTek_Gene_Heterotroph))
		{
			return ThoughtState.Inactive;
		}

		return !WestTekFloraMutationUtility.IsUnderSunlight(pawn);
	}
}
