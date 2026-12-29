using HarmonyLib;
using Verse;

namespace FIP.RobCo;

[HarmonyPatch(typeof(PawnRenderNode_Body), "GraphicFor")]
internal static class PawnRenderNodeBody_SyntheticGraphicPatch
{
	private static void Postfix(Pawn pawn, ref Graphic __result)
	{
		if (SyntheticPawnUtility.IsThinkTank(pawn))
		{
			__result = SyntheticPawnUtility.InvisibleGraphic(__result);
		}
		else if (SyntheticPawnUtility.IsGen1Synth(pawn))
		{
			__result = SyntheticPawnUtility.Gen1BodyGraphic(__result);
		}
		else if (SyntheticPawnUtility.IsGen2Synth(pawn))
		{
			__result = SyntheticPawnUtility.Gen2BodyGraphic(pawn, __result);
		}
	}
}
