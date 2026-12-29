using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class ThoughtWorker_WestTek_MastersArmy : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn pawn)
	{
		return WestTekMutationUtility.IsSuperMutantSlave(pawn);
	}
}
