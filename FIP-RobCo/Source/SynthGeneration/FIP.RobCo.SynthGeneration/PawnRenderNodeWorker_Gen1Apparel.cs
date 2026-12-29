using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class PawnRenderNodeWorker_Gen1Apparel : PawnRenderNodeWorker_Body
{
	public override bool CanDrawNow(PawnRenderNode n, PawnDrawParms p)
	{
		return base.CanDrawNow(n, p) && p.flags.FlagSet(PawnRenderFlags.Clothes);
	}
}
