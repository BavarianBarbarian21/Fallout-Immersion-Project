using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class PawnRenderNode_Gen1Apparel : PawnRenderNode_Apparel
{
	public PawnRenderNode_Gen1Apparel(Pawn p, PawnRenderNodeProperties props, PawnRenderTree tree, Apparel ap) : base(p, props, tree, ap)
	{
	}

	protected override IEnumerable<Graphic> GraphicsFor(Pawn p)
	{
		if (ApparelGraphicRecordGetter.TryGetGraphicApparel(apparel, BodyTypeDefOf.Male, p.Drawer.renderer.StatueColor.HasValue, out var record))
		{
			yield return record.graphic;
		}
	}
}
