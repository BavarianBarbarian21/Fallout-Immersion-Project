using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class ThoughtWorker_WestTek_MycelineNetwork : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn pawn)
	{
		if (!WestTekFloraGeneUtility.HasGene(pawn, WestTekDefOf.WestTek_Gene_Myceline))
		{
			return ThoughtState.Inactive;
		}

		return WestTekFloraMutationUtility.IsNearGauranlenTree(pawn);
	}
}
