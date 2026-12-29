using System.Collections.Generic;
using System.Linq;
using Verse;

namespace FIP.WestTek;

public static class WestTekSpecialUtility
{
	private static readonly string[] GroupPrefixes = new string[7]
	{
		"WestTek_Strength_",
		"WestTek_Perception_",
		"WestTek_Endurance_",
		"WestTek_Charisma_",
		"WestTek_Intelligence_",
		"WestTek_Agility_",
		"WestTek_Luck_"
	};
	public static bool HasAnySpecialGene(Pawn pawn)
	{
		if (pawn.genes == null)
		{
			return false;
		}

		foreach (Gene item in pawn.genes.GenesListForReading)
		{
			if (item?.def != null && IsSpecialGene(item.def))
			{
				return true;
			}
		}

		return false;
	}

	public static bool ShouldAssignGeneratedSpecials(Pawn pawn)
	{
		if (pawn == null || pawn.genes == null || !pawn.RaceProps.Humanlike)
		{
			return false;
		}

		if (HasAnySpecialGene(pawn))
		{
			return false;
		}

		if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalTicks == 0L)
		{
			return false;
		}

		return true;
	}

	public static void AssignGeneratedSpecials(Pawn pawn)
	{
		if (!ShouldAssignGeneratedSpecials(pawn))
		{
			return;
		}

		string[] groupPrefixes = GroupPrefixes;
		for (int i = 0; i < groupPrefixes.Length; i++)
		{
			List<GeneDef> specialGroup = GetSpecialGroup(groupPrefixes[i]);
			if (specialGroup.Count != 0)
			{
				GeneDef geneDef = specialGroup.RandomElementByWeight((GeneDef gene) => gene.selectionWeight);
				pawn.genes.AddGene(geneDef, xenogene: false);
			}
		}
	}

	private static List<GeneDef> GetSpecialGroup(string prefix)
	{
		return (
			from gene in DefDatabase<GeneDef>.AllDefsListForReading
			where gene.defName != null && gene.defName.StartsWith(prefix)orderby gene.defName
			select gene).ToList();
	}

	public static bool IsSpecialGene(GeneDef gene)
	{
		string defName = gene.defName;
		if (defName == null)
		{
			return false;
		}

		string[] groupPrefixes = GroupPrefixes;
		foreach (string value in groupPrefixes)
		{
			if (defName.StartsWith(value))
			{
				return true;
			}
		}

		return false;
	}
}
