using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.Greenway;

internal static class MutantPolicyUtility
{
	private static readonly Dictionary<string, string> RequiredPreceptDefNamesByThoughtDefName = new Dictionary<string, string>
	{
		["Greenway_MutantCitizenship_ColonistPresent"] = "Greenway_Precept_MutantCitizenship",
		["Greenway_SecondClassMutants_MutantSlavePresent"] = "Greenway_Precept_SecondClassMutants",
		["Greenway_MutantSlaves_SlaveStatus"] = "Greenway_Precept_MutantSlaves",
		["Greenway_MutantSlaves_MutantColonistPresent"] = "Greenway_Precept_MutantSlaves",
		["Greenway_MutantPurge_MutantColonistPresent"] = "Greenway_Precept_MutantPurge",
		["Greenway_MutantPurge_MutantSlavePresent"] = "Greenway_Precept_MutantPurge",
		["Greenway_MutantMasters_MutantColonistPresent"] = "Greenway_Precept_MutantMasters",
		["Greenway_MutantMasters_NonMutantSlavePresent"] = "Greenway_Precept_MutantMasters",
		["Greenway_Utobitha_MutantColonistPresent"] = "Greenway_Precept_Utobitha",
		["Greenway_Utobitha_NonMutantPresent"] = "Greenway_Precept_Utobitha"
	};

	private static readonly HashSet<string> MutantXenotypeDefNames = new HashSet<string> { "WestTek_Xenotype_SuperMutant", "WestTek_Xenotype_Numen", "WestTek_Xenotype_Ghoul", "FCP_Xenotype_Ghoul", "WestTek_Xenotype_SLanter" };

	public static IEnumerable<Pawn> PlayerFactionPawns()
	{
		if (Faction.OfPlayer == null)
		{
			yield break;
		}
		foreach (Map map in Find.Maps)
		{
			foreach (Pawn item in map.mapPawns.PawnsInFaction(Faction.OfPlayer))
			{
				if (item.RaceProps?.Humanlike ?? false)
				{
					yield return item;
				}
			}
		}
	}

	public static bool HasMutantColonist()
	{
		return PlayerFactionPawns().Any(IsMutantColonist);
	}

	public static bool HasMutantSlave()
	{
		return PlayerFactionPawns().Any(IsMutantSlave);
	}

	public static bool HasNonMutantSlave()
	{
		return PlayerFactionPawns().Any(IsNonMutantSlave);
	}

	public static bool HasNonMutantColonistOrSlave()
	{
		return PlayerFactionPawns().Any(IsNonMutantColonistOrSlave);
	}

	public static bool PawnHasRequiredPolicy(Pawn pawn, ThoughtDef thoughtDef)
	{
		if (!ModsConfig.IdeologyActive || pawn?.Ideo == null || thoughtDef == null || !RequiredPreceptDefNamesByThoughtDefName.TryGetValue(thoughtDef.defName, out var value))
		{
			return false;
		}
		PreceptDef namedSilentFail = DefDatabase<PreceptDef>.GetNamedSilentFail(value);
		if (namedSilentFail != null)
		{
			return pawn.Ideo.HasPrecept(namedSilentFail);
		}
		return false;
	}

	private static bool IsMutantColonist(Pawn pawn)
	{
		if (pawn.IsColonist && !pawn.IsSlave)
		{
			return IsMutant(pawn);
		}
		return false;
	}

	private static bool IsMutantSlave(Pawn pawn)
	{
		if (pawn.IsSlave)
		{
			return IsMutant(pawn);
		}
		return false;
	}

	private static bool IsNonMutantSlave(Pawn pawn)
	{
		if (pawn.IsSlave)
		{
			return !IsMutant(pawn);
		}
		return false;
	}

	private static bool IsNonMutantColonistOrSlave(Pawn pawn)
	{
		if (!pawn.IsColonist && !pawn.IsSlave)
		{
			return false;
		}
		return !IsMutant(pawn);
	}

	private static bool IsMutant(Pawn pawn)
	{
		if (!ModsConfig.BiotechActive)
		{
			return false;
		}
		string text = pawn.genes?.Xenotype?.defName;
		if (text != null)
		{
			return MutantXenotypeDefNames.Contains(text);
		}
		return false;
	}
}
