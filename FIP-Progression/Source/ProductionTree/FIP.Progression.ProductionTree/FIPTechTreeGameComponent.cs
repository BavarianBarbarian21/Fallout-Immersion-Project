using System;
using HarmonyLib;
using Verse;

namespace FIP.Progression.ProductionTree;

public sealed class FIPTechTreeGameComponent : GameComponent
{
	private int layoutVersion;
	public FIPTechTreeGameComponent(Game game)
	{
	}

	public override void ExposeData()
	{
		LayoutSaveCompatibility.ExposeLayoutVersion(ref layoutVersion);
	}

	public override void FinalizeInit()
	{
		base.FinalizeInit();
		if (layoutVersion >= 7)
		{
			return;
		}

		Type type = AccessTools.TypeByName("FIP.Progression.State");
		if (type != null)
		{
			string[] array = new string[5]
			{
				"nodePositions",
				"anchoredNodes",
				"anchorPositions",
				"nodeScales",
				"seededLayoutKeys"
			};
			foreach (string name in array)
			{
				object obj = AccessTools.Field(type, name)?.GetValue(null);
				obj?.GetType().GetMethod("Clear", Type.EmptyTypes)?.Invoke(obj, null);
			}

			AccessTools.Field(type, "initialized")?.SetValue(null, false);
			AccessTools.Field(type, "seededDefaultAnchors")?.SetValue(null, false);
		}

		layoutVersion = 7;
	}
}
