using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class ThoughtWorker_FactorySettings : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn p)
	{
		return SynthRules.FactoryChild(p) ? ThoughtState.ActiveAtStage(0) : ThoughtState.Inactive;
	}
}
