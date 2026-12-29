using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.Greenway;

internal static class GreenwayVanillaExpandedFactionMemeApplier
{
	private sealed class FactionMemeState
	{
		public List<MemeDef> AllowedMemes;

		public List<MemeDef> DisallowedMemes;

		public List<MemeWeight> StructureMemeWeights;
	}

	private static readonly Dictionary<string, FactionMemeState> OriginalStatesByFactionDefName = new Dictionary<string, FactionMemeState>();

	public static void Initialize()
	{
		foreach (FactionDef item in DefDatabase<FactionDef>.AllDefsListForReading)
		{
			if (item != null && item.defName != null && !OriginalStatesByFactionDefName.ContainsKey(item.defName))
			{
				OriginalStatesByFactionDefName[item.defName] = new FactionMemeState
				{
					AllowedMemes = ((item.allowedMemes == null) ? null : new List<MemeDef>(item.allowedMemes)),
					DisallowedMemes = ((item.disallowedMemes == null) ? null : new List<MemeDef>(item.disallowedMemes)),
					StructureMemeWeights = ((item.structureMemeWeights == null) ? null : new List<MemeWeight>(item.structureMemeWeights))
				};
			}
		}
	}

	public static void Apply(bool hideVanillaExpandedMemes, bool hideVanillaExpandedOrigins)
	{
		Initialize();
		List<MemeDef> curatedStructureMemes = DefDatabase<MemeDef>.AllDefsListForReading.Where(IsCuratedStructureMeme).ToList();
		List<MemeDef> list = DefDatabase<MemeDef>.AllDefsListForReading.Where(GreenwayVanillaIdeologyOriginApplier.IsSuppressedOrigin).ToList();
		foreach (KeyValuePair<string, FactionMemeState> item in OriginalStatesByFactionDefName)
		{
			GenCollection.Deconstruct(item, out var key, out var value);
			string defName = key;
			FactionMemeState factionMemeState = value;
			FactionDef namedSilentFail = DefDatabase<FactionDef>.GetNamedSilentFail(defName);
			if (namedSilentFail == null)
			{
				continue;
			}
			namedSilentFail.allowedMemes = ((factionMemeState.AllowedMemes == null) ? null : new List<MemeDef>(factionMemeState.AllowedMemes));
			namedSilentFail.disallowedMemes = ((factionMemeState.DisallowedMemes == null) ? null : new List<MemeDef>(factionMemeState.DisallowedMemes));
			namedSilentFail.structureMemeWeights = ((factionMemeState.StructureMemeWeights == null) ? null : new List<MemeWeight>(factionMemeState.StructureMemeWeights));
			if (hideVanillaExpandedMemes)
			{
				namedSilentFail.allowedMemes?.RemoveAll((MemeDef meme) => meme?.defName == "VME_Anonymity");
			}
			if (!hideVanillaExpandedOrigins)
			{
				continue;
			}
			namedSilentFail.structureMemeWeights?.RemoveAll((MemeWeight weight) => GreenwayVanillaIdeologyOriginApplier.IsSuppressedOrigin(weight?.meme));
			FactionDef factionDef = namedSilentFail;
			if (factionDef.disallowedMemes == null)
			{
				factionDef.disallowedMemes = new List<MemeDef>();
			}
			foreach (MemeDef item2 in list)
			{
				if (!namedSilentFail.disallowedMemes.Contains(item2))
				{
					namedSilentFail.disallowedMemes.Add(item2);
				}
			}
			EnsureCuratedStructureMemeAvailable(namedSilentFail, curatedStructureMemes);
		}
	}

	private static bool IsCuratedStructureMeme(MemeDef memeDef)
	{
		if (memeDef != null && memeDef.category == MemeCategory.Structure && memeDef.randomizationSelectionWeightFactor > 0f)
		{
			return string.Equals(memeDef.modContentPack?.PackageId, "FIP.Greenway", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static void EnsureCuratedStructureMemeAvailable(FactionDef factionDef, List<MemeDef> curatedStructureMemes)
	{
		if (curatedStructureMemes.Count == 0 || curatedStructureMemes.Any((MemeDef meme) => IdeoUtility.IsMemeAllowedFor(meme, factionDef)))
		{
			return;
		}
		FactionDef factionDef2 = factionDef;
		if (factionDef2.structureMemeWeights == null)
		{
			factionDef2.structureMemeWeights = new List<MemeWeight>();
		}
		foreach (MemeDef memeDef in curatedStructureMemes)
		{
			if (!factionDef.structureMemeWeights.Any((MemeWeight weight) => weight?.meme == memeDef && weight.selectionWeight > 0f))
			{
				factionDef.structureMemeWeights.Add(new MemeWeight
				{
					meme = memeDef,
					selectionWeight = 1f
				});
			}
		}
	}
}
