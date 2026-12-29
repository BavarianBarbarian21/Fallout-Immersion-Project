using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace FIP.Progression.ProductionTree;

[HarmonyPatch]
internal static class EmptyResearchCompletion
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		Type type = AccessTools.TypeByName("TriumphantResearch.Window_ResearchComplete");
		MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "DoWindowContents"));
		if (methodInfo != null)
		{
			yield return methodInfo;
		}
	}

	internal static string CompletionText(ResearchProjectDef project)
	{
		List<string> list = new List<string>
		{
			project.description ?? ""
		};
		list.AddRange((project.customUnlockTexts ?? new List<string>()).Select((string x) => x.Translate().ToString()));
		if (list.All(string.IsNullOrWhiteSpace))
		{
			list.Add("Research completed. This project advances a game mechanic rather than unlocking a craftable item.");
		}

		return string.Join("\n\n", list.Where((string x) => !string.IsNullOrWhiteSpace(x)));
	}

	private static bool Prefix(Window __instance, Rect inRect, List<Def> ___unlockedDefs, ResearchProjectDef ___project, ref Vector2 ___descriptionScrollable)
	{
		if (___unlockedDefs != null && ___unlockedDefs.Count > 0)
		{
			return true;
		}

		GameFont font = Text.Font;
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(inRect.x + 16f, inRect.y + 12f, inRect.width - 48f, 50f), ___project.LabelCap);
		Text.Font = GameFont.Small;
		Widgets.LabelScrollable(new Rect(inRect.x + 16f, inRect.y + 80f, inRect.width - 32f, inRect.height - 150f), CompletionText(___project), ref ___descriptionScrollable);
		if (Widgets.ButtonText(new Rect(inRect.xMax - 130f, inRect.yMax - 45f, 110f, 35f), "CloseButton".Translate()))
		{
			__instance.Close();
		}

		Text.Font = font;
		return false;
	}

	private static bool Prepare()
	{
		return ((IEnumerable)TargetMethods()).GetEnumerator().MoveNext();
	}
}
