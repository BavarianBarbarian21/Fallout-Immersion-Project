using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class Gen1ApparelSetup : DynamicPawnRenderNodeSetup
{
	public override bool HumanlikeOnly => false;

	public override IEnumerable<(PawnRenderNode node, PawnRenderNode parent)> GetDynamicNodes(Pawn p, PawnRenderTree tree)
	{
		if (!SynthRules.Gen1(p) || p.apparel == null)
		{
			yield break;
		}

		tree.TryGetNodeByTag(PawnRenderNodeTagDefOf.ApparelBody, out var body);
		tree.TryGetNodeByTag(PawnRenderNodeTagDefOf.ApparelHead, out var head);
		int layer = 0;
		foreach (Apparel ap in p.apparel.WornApparel)
		{
			bool hat = ap.def.apparel.LastLayer == ApparelLayerDefOf.Overhead || ap.def.apparel.LastLayer == ApparelLayerDefOf.EyeCover;
			PawnRenderNode parent = (hat ? head : body);
			if (parent != null)
			{
				PawnRenderNodeProperties props = new PawnRenderNodeProperties
				{
					debugLabel = ap.LabelCap,
					parentTagDef = (hat ? PawnRenderNodeTagDefOf.ApparelHead : PawnRenderNodeTagDefOf.ApparelBody),
					baseLayer = parent.Props.baseLayer + (float)layer++,
					workerClass = (hat ? typeof(PawnRenderNodeWorker_Apparel_Head) : typeof(PawnRenderNodeWorker_Gen1Apparel)),
					drawData = ap.def.apparel.drawData
				};
				yield return (node: new PawnRenderNode_Gen1Apparel(p, props, tree, ap), parent: parent);
			}
		}
	}
}
