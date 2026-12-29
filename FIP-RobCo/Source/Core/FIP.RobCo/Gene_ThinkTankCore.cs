using Verse;

namespace FIP.RobCo;

public sealed class Gene_ThinkTankCore : Gene
{
	public override void PostMake()
	{
		base.PostMake();
		SyntheticPawnUtility.EnsureThinkTankState(pawn);
	}

	public override void PostAdd()
	{
		base.PostAdd();
		SyntheticPawnUtility.EnsureThinkTankState(pawn);
	}

	public override void Tick()
	{
		base.Tick();
		if (pawn != null && pawn.IsHashIntervalTick(60000))
		{
			SyntheticPawnUtility.EnsureThinkTankState(pawn);
		}
	}
}
