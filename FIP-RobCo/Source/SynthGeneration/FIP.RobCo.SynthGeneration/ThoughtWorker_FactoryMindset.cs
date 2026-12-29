using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class ThoughtWorker_FactoryMindset : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn p)
	{
		return (p.story?.Adulthood?.defName == "RobCo_FactoryMindset") ? ThoughtState.ActiveAtStage(0) : ThoughtState.Inactive;
	}
}
