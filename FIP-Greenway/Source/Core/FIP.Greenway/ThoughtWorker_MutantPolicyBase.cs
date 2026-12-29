using RimWorld;
using Verse;

namespace FIP.Greenway;

public abstract class ThoughtWorker_MutantPolicyBase : ThoughtWorker
{
	protected sealed override ThoughtState CurrentStateInternal(Pawn pawn)
	{
		if (pawn?.Faction != Faction.OfPlayer || !MutantPolicyUtility.PawnHasRequiredPolicy(pawn, def))
		{
			return ThoughtState.Inactive;
		}
		return CurrentStateForPlayerColony();
	}

	protected abstract ThoughtState CurrentStateForPlayerColony();
}
