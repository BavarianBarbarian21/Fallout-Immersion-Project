using System.Linq;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.WestTek;

public static class WestTekFloraGeneUtility
{
	private static readonly FieldInfo SkillRecordPawnField = typeof(SkillRecord).GetField("pawn", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
	public static bool HasGene(Pawn pawn, string defName)
	{
		if (pawn?.genes == null || defName == null)
		{
			return false;
		}

		return pawn.genes.GenesListForReading.Any((Gene gene) => gene.Active && gene.def?.defName == defName);
	}

	public static bool HasGene(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes == null || geneDef == null)
		{
			return false;
		}

		return pawn.genes.GenesListForReading.Any((Gene gene) => gene.Active && gene.def == geneDef);
	}

	public static Pawn GetPawnFromSkillRecord(SkillRecord record)
	{
		return SkillRecordPawnField?.GetValue(record) as Pawn;
	}

	public static float GetSkillLossMultiplier(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return 1f;
		}

		foreach (Gene item in pawn.genes.GenesListForReading.Where((Gene g) => g.Active))
		{
			WestTekFloraGeneExtension modExtension = item.def.GetModExtension<WestTekFloraGeneExtension>();
			if (modExtension != null && modExtension.skillLossMultiplier != 1f)
			{
				return modExtension.skillLossMultiplier;
			}
		}

		return 1f;
	}

	public static void TickRareEffects(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return;
		}

		bool flag = false;
		bool flag2 = false;
		foreach (Gene item in pawn.genes.GenesListForReading.Where((Gene g) => g.Active))
		{
			if (item.def == WestTekDefOf.WestTek_Gene_SolarPowered)
			{
				flag = true;
			}

			WestTekFloraGeneExtension modExtension = item.def.GetModExtension<WestTekFloraGeneExtension>();
			if (modExtension != null && modExtension.skillDegradation)
			{
				flag2 = true;
			}

			if (flag && flag2)
			{
				break;
			}
		}

		if (flag && WestTekFloraMutationUtility.IsUnderSunlight(pawn) && pawn.needs?.food != null)
		{
			pawn.needs.food.CurLevel = Mathf.Min(pawn.needs.food.MaxLevel, pawn.needs.food.CurLevel + 0.006f);
		}

		if (!flag2 || pawn.skills == null)
		{
			return;
		}

		foreach (SkillRecord skill in pawn.skills.skills)
		{
			if (!skill.TotallyDisabled && skill.Level < 10)
			{
				skill.Learn(-0.05f, direct: true);
			}
		}
	}
}
