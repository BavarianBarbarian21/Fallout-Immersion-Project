using Verse;

namespace FIP.RobCo;

public sealed class Gene_Gen2SynthAppearance : Gene
{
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
