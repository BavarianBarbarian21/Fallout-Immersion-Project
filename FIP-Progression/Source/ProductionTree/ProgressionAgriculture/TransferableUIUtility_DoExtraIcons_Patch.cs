using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ProgressionAgriculture;

[HarmonyPatch(typeof(TransferableUIUtility), "DoExtraIcons")]
public static class TransferableUIUtility_DoExtraIcons_Patch
{
	private static float IconWidth = 24f;

	public static void Postfix(Transferable trad, Rect rect, ref float curX)
	{
		CompProperties_UnlockCrop compProperties_UnlockCrop = trad?.ThingDef?.GetCompProperties<CompProperties_UnlockCrop>();
		if (compProperties_UnlockCrop != null && GameComponent_UnlockedCrops.Instance.IsCropUnlocked(compProperties_UnlockCrop.cropDef))
		{
			Rect rect2 = new Rect(curX - IconWidth, (rect.height - IconWidth) / 2f, IconWidth, IconWidth);
			GUI.DrawTexture(rect2, Widgets.GetCheckboxTexture(state: true));
			curX -= IconWidth;
			TooltipHandler.TipRegion(rect2, "PA.YouUnlockedSeed".Translate());
		}
	}
}
