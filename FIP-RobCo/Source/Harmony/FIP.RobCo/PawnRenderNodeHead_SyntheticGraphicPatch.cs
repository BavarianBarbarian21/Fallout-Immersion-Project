using HarmonyLib;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(PawnRenderNode_Head), "GraphicFor")]
internal static class PawnRenderNodeHead_SyntheticGraphicPatch
{
	private static void Postfix(Pawn pawn, ref Graphic __result)
	{
		if (SyntheticPawnUtility.IsThinkTank(pawn))
		{
			__result = SyntheticPawnUtility.ThinkTankGraphic(pawn, __result);
		}
		else if (SyntheticPawnUtility.IsGen1Synth(pawn))
		{
			__result = SyntheticPawnUtility.InvisibleGraphic(__result);
		}
		else if (SyntheticPawnUtility.IsGen2Synth(pawn))
		{
			__result = SyntheticPawnUtility.Gen2HeadGraphic(pawn, __result);
		}
	}
}
