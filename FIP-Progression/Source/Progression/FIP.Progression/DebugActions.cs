using System;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using LudeonTK;
using UnityEngine;
using Verse;

namespace FIP.Progression;

public static class DebugActions
{
	[DebugAction("FIP - Progression", "Log node icon diagnostics", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.Playing)]
	private static void LogNodeIconDiagnostics()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[FIP - Progression] UIScale " + Prefs.UIScale);
		AppendPatches(stringBuilder, AccessTools.Method(typeof(Widgets), "DrawTextureFitted", new Type[8]
		{
			typeof(Rect),
			typeof(Texture),
			typeof(float),
			typeof(Vector2),
			typeof(Rect),
			typeof(float),
			typeof(Material),
			typeof(float)
		}), "Widgets.DrawTextureFitted");
		AppendPatches(stringBuilder, AccessTools.Method(typeof(GUIUtility), "RotateAroundPivot"), "GUIUtility.RotateAroundPivot");
		foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
		{
			if (item.UnlockedDefs.FirstOrDefault() is ThingDef thingDef && (thingDef.uiIconAngle != 0f || !(thingDef.uiIconOffset == Vector2.zero) || thingDef.uiIconScale != 1f))
			{
				string[] obj = new string[19]
				{
					item.defName,
					" -> ",
					thingDef.defName,
					" angle ",
					thingDef.uiIconAngle.ToString(),
					" offset ",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				Vector2 uiIconOffset = thingDef.uiIconOffset;
				obj[6] = uiIconOffset.ToString();
				obj[7] = " scale ";
				obj[8] = thingDef.uiIconScale.ToString();
				obj[9] = " drawSize ";
				obj[10] = ((thingDef.graphicData != null) ? thingDef.graphicData.drawSize.ToString() : "none");
				obj[11] = " size ";
				IntVec2 size = thingDef.size;
				obj[12] = size.ToString();
				obj[13] = " rot ";
				Rot4 defaultPlacingRot = thingDef.defaultPlacingRot;
				obj[14] = defaultPlacingRot.ToString();
				obj[15] = " tex ";
				obj[16] = ((thingDef.uiIcon == null) ? "null" : ((thingDef.uiIcon == BaseContent.BadTex) ? "bad" : (thingDef.uiIcon.width + "x" + thingDef.uiIcon.height)));
				obj[17] = " mat ";
				obj[18] = (thingDef.uiIconMaterial != null).ToString();
				stringBuilder.AppendLine(string.Concat(obj));
			}
		}
		Log.Message(stringBuilder.ToString());
	}

	private static void AppendPatches(StringBuilder sb, MethodBase method, string label)
	{
		if (method == null)
		{
			sb.AppendLine(label + ": not found");
			return;
		}
		Patches patchInfo = Harmony.GetPatchInfo(method);
		if (patchInfo == null || patchInfo.Prefixes.NullOrEmpty())
		{
			sb.AppendLine(label + ": no prefixes");
			return;
		}
		sb.AppendLine(label + " prefixes: " + string.Join(", ", patchInfo.Prefixes.Select((Patch x) => x.owner + " " + x.PatchMethod.DeclaringType?.Name).ToArray()));
	}
}
