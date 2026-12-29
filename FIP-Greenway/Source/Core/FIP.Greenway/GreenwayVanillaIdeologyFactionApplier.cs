using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.Greenway;

internal static class GreenwayVanillaIdeologyFactionApplier
{
	private sealed class FactionVisibilityState
	{
		public bool Hidden;

		public bool DisplayInFactionSelection;

		public int MaxConfigurableAtWorldCreation;
	}

	private static readonly string[] TargetFactionDefNames = new string[3] { "TribeCannibal", "NudistTribe", "CannibalPirate" };

	private static readonly Dictionary<string, FactionVisibilityState> OriginalStatesByFactionDefName = new Dictionary<string, FactionVisibilityState>();

	private static bool initialized;

	public static void Initialize()
	{
		string[] targetFactionDefNames = TargetFactionDefNames;
		foreach (string text in targetFactionDefNames)
		{
			if (!OriginalStatesByFactionDefName.ContainsKey(text))
			{
				FactionDef namedSilentFail = DefDatabase<FactionDef>.GetNamedSilentFail(text);
				if (namedSilentFail != null)
				{
					OriginalStatesByFactionDefName[text] = new FactionVisibilityState
					{
						Hidden = namedSilentFail.hidden,
						DisplayInFactionSelection = namedSilentFail.displayInFactionSelection,
						MaxConfigurableAtWorldCreation = namedSilentFail.maxConfigurableAtWorldCreation
					};
				}
			}
		}
		initialized = initialized || OriginalStatesByFactionDefName.Count > 0;
	}

	public static void Apply(bool hideVanillaIdeologyFactions)
	{
		Initialize();
		foreach (KeyValuePair<string, FactionVisibilityState> item in OriginalStatesByFactionDefName)
		{
			GenCollection.Deconstruct(item, out var key, out var value);
			string defName = key;
			FactionVisibilityState factionVisibilityState = value;
			FactionDef namedSilentFail = DefDatabase<FactionDef>.GetNamedSilentFail(defName);
			if (namedSilentFail != null)
			{
				namedSilentFail.hidden = hideVanillaIdeologyFactions || factionVisibilityState.Hidden;
				namedSilentFail.displayInFactionSelection = !hideVanillaIdeologyFactions && factionVisibilityState.DisplayInFactionSelection;
				namedSilentFail.maxConfigurableAtWorldCreation = ((!hideVanillaIdeologyFactions) ? factionVisibilityState.MaxConfigurableAtWorldCreation : 0);
			}
		}
	}
}
