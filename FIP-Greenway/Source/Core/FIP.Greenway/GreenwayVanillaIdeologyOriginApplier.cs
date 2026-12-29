using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.Greenway;

internal static class GreenwayVanillaIdeologyOriginApplier
{
	private sealed class MemeState
	{
		public bool Hidden;

		public float RandomizationWeight;
	}

	private static readonly string[] TargetMemeDefNames = new string[9] { "Structure_Ideological", "Structure_Animist", "Structure_OriginBuddhist", "Structure_Archist", "Structure_OriginIslamic", "Structure_OriginChristian", "Structure_TheistAbstract", "Structure_OriginHindu", "Structure_TheistEmbodied" };

	private static readonly Dictionary<string, MemeState> OriginalStatesByMemeDefName = new Dictionary<string, MemeState>();

	private static bool initialized;

	public static void Initialize()
	{
		string[] targetMemeDefNames = TargetMemeDefNames;
		for (int i = 0; i < targetMemeDefNames.Length; i++)
		{
			Capture(targetMemeDefNames[i]);
		}
		targetMemeDefNames = new string[2] { "VME_Structure_Serketist", "VME_Structure_SecularSpirituality" };
		for (int i = 0; i < targetMemeDefNames.Length; i++)
		{
			Capture(targetMemeDefNames[i]);
		}
		initialized = initialized || OriginalStatesByMemeDefName.Count > 0;
	}

	private static void Capture(string memeDefName)
	{
		if (!OriginalStatesByMemeDefName.ContainsKey(memeDefName))
		{
			MemeDef namedSilentFail = DefDatabase<MemeDef>.GetNamedSilentFail(memeDefName);
			if (namedSilentFail != null)
			{
				OriginalStatesByMemeDefName[memeDefName] = new MemeState
				{
					Hidden = namedSilentFail.hiddenInChooseMemes,
					RandomizationWeight = namedSilentFail.randomizationSelectionWeightFactor
				};
			}
		}
	}

	public static void Apply(bool hideVanillaIdeologyOrigins)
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
				namedSilentFail.hiddenInChooseMemes = hideVanillaIdeologyOrigins || memeState.Hidden;
				namedSilentFail.randomizationSelectionWeightFactor = (hideVanillaIdeologyOrigins ? 0f : memeState.RandomizationWeight);
			}
		}
	}

	internal static bool IsSuppressedOrigin(MemeDef memeDef)
	{
		if (memeDef?.defName == null)
		{
			return false;
		}
		if (!TargetMemeDefNames.Any((string defName) => string.Equals(defName, memeDef.defName, StringComparison.OrdinalIgnoreCase)) && !(memeDef.defName == "VME_Structure_Serketist"))
		{
			return memeDef.defName == "VME_Structure_SecularSpirituality";
		}
		return true;
	}
}
