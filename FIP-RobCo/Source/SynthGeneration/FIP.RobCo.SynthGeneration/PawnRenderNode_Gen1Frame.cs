using UnityEngine;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class PawnRenderNode_Gen1Frame : PawnRenderNode
{
	public PawnRenderNode_Gen1Frame(Pawn p, PawnRenderNodeProperties props, PawnRenderTree tree) : base(p, props, tree)
	{
	}

	public override Graphic GraphicFor(Pawn p)
	{
		return GraphicDatabase.Get<Graphic_Multi>("FIP-RobCo/Robots/Synth/Gen1/RobCo_SynthT1", ShaderDatabase.Cutout, Vector2.one, Color.white);
	}

	public override GraphicMeshSet MeshSetFor(Pawn p)
	{
		return HumanlikeMeshPoolUtility.GetHumanlikeBodySetForPawn(p);
	}
}
