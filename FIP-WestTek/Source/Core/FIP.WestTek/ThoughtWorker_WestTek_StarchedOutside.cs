using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class ThoughtWorker_WestTek_StarchedOutside : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn pawn)
	{
		if (!WestTekFloraGeneUtility.HasGene(pawn, WestTekDefOf.WestTek_Gene_Starched))
		{
			return ThoughtState.Inactive;
		}

		return WestTekFloraMutationUtility.IsOutside(pawn);
	}
}
