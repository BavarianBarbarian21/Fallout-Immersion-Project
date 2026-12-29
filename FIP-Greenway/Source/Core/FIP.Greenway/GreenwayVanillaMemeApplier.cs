using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.Greenway;

internal static class GreenwayVanillaMemeApplier
{
	private sealed class MemeState
	{
		public bool Hidden;

		public float RandomizationWeight;
	}

	private static readonly Dictionary<string, MemeState> OriginalStatesByMemeDefName = new Dictionary<string, MemeState>();

	private static bool initialized;

	public static void Initialize()
	{
		foreach (MemeDef item in DefDatabase<MemeDef>.AllDefsListForReading)
		{
			if (item != null && !string.IsNullOrEmpty(item.defName) && item.category != MemeCategory.Structure && (IsTargetPackage(item.modContentPack?.PackageId) || !(item.defName != "VME_Anonymity")) && !OriginalStatesByMemeDefName.ContainsKey(item.defName))
			{
				OriginalStatesByMemeDefName[item.defName] = new MemeState
				{
					Hidden = item.hiddenInChooseMemes,
					RandomizationWeight = item.randomizationSelectionWeightFactor
				};
			}
		}
		initialized = initialized || OriginalStatesByMemeDefName.Count > 0;
	}

	public static void Apply(bool hideVanillaMemes)
	{
		Initialize();
		foreach (KeyValuePair<string, MemeState> item in OriginalStatesByMemeDefName)
		{
			GenCollection.Deconstruct(item, out var key, out var value);
			string defName = key;
			MemeState memeState = value;
			MemeDef namedSilentFail = DefDatabase<MemeDef>.GetNamedSilentFail(defName);
			if (namedSilentFail != null)
			{
				namedSilentFail.hiddenInChooseMemes = hideVanillaMemes || memeState.Hidden;
				namedSilentFail.randomizationSelectionWeightFactor = (hideVanillaMemes ? 0f : memeState.RandomizationWeight);
			}
		}
	}

	private static bool IsTargetPackage(string packageId)
	{
		if (!string.IsNullOrEmpty(packageId))
		{
			return packageId.StartsWith("ludeon.rimworld", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
