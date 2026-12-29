using Verse;

namespace FIP.RobCo;

public sealed class Gene_Gen2SynthAppearance : Gene
{
	private bool ancient;

	public override void TickInterval(int delta)
	{
		base.TickInterval(delta);
		if (pawn.IsHashIntervalTick(2500, delta) && ancient != (pawn.ageTracker.AgeBiologicalYearsFloat >= 30f))
		{
			ancient = !ancient;
			SyntheticPawnUtility.RefreshGraphics(pawn);
		}
	}

	public override void PostMake()
	{
		base.PostMake();
		SyntheticPawnUtility.RefreshGraphics(pawn);
	}

	public override void PostAdd()
	{
		base.PostAdd();
		SyntheticPawnUtility.RefreshGraphics(pawn);
	}
}
