using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class Hediff_FactoryConditioning : Hediff
{
	public override bool ShouldRemove => !SynthRules.FactoryChild(pawn);

	public override void TickInterval(int delta)
	{
		base.TickInterval(delta);
		if (pawn.IsHashIntervalTick(250, delta))
		{
			SynthRules.SyncFactory(pawn);
		}
	}
}
