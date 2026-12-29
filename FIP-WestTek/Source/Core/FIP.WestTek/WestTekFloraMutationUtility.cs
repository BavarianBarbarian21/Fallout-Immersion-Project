using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

internal static class WestTekFloraMutationUtility
{
	private const int NumenRequiredImplantCount = 1;
	private const int OvergrownImplantThreshold = 3;
	public const int PlantRegrowthDelayTicks = 420000;
	public static bool IsEligibleForNumenMutation(Pawn pawn)
	{
		if (IsHumanFloraCandidate(pawn) && IsAllowedHumanXenotype(pawn.genes.Xenotype))
		{
			return CountFloraImplants(pawn) >= 1;
		}

		return false;
	}

	public static bool IsEligibleForSporeCarrierMutation(Pawn pawn)
	{
		if (IsHumanFloraCandidate(pawn))
		{
			return IsAllowedHumanXenotype(pawn.genes.Xenotype);
		}

		return false;
	}

	public static bool IsEligibleForOvergrownMutation(Pawn pawn)
	{
		if (IsHumanFloraCandidate(pawn))
		{
			return pawn.genes.Xenotype == WestTekDefOf.WestTek_Xenotype_Numen;
		}

		return false;
	}

	private static bool IsHumanFloraCandidate(Pawn pawn)
	{
		if (pawn?.genes != null && pawn.RaceProps.Humanlike)
		{
			return pawn.RaceProps.IsFlesh;
		}

		return false;
	}

	private static bool IsAllowedHumanXenotype(XenotypeDef xenotype)
	{
		if (xenotype == null)
		{
			return false;
		}

		switch (xenotype.defName)
		{
			case "WestTek_Xenotype_Atlantic":
			case "WestTek_Xenotype_Cascadia":
			case "Dirtmole":
			case "WestTek_Xenotype_Swamper":
			case "WestTek_Xenotype_Yangzi":
			case "Baseliner":
			case "WestTek_Xenotype_PureHumans":
			case "WestTek_Xenotype_VaultDweller":
			case "WestTek_Xenotype_NatL":
			case "WestTek_Xenotype_NuevoTexico":
			case "WestTek_Xenotype_TwoCalifornia":
				return true;
			default:
				return false;
		}
	}

	public static bool HasGene(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes == null || geneDef == null)
		{
			return false;
		}

		return pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == geneDef);
	}

	public static void AddEndogeneIfMissing(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes != null && geneDef != null && !HasGene(pawn, geneDef))
		{
			pawn.genes.AddGene(geneDef, xenogene: false);
		}
	}

	public static List<WestTekFloraImplantCategory> GetFloraImplantCategories(Pawn pawn)
	{
		List<WestTekFloraImplantCategory> list = new List<WestTekFloraImplantCategory>();
		if (pawn?.health?.hediffSet?.hediffs == null)
		{
			return list;
		}

		foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
		{
			WestTekFloraImplantExtension modExtension = hediff.def.GetModExtension<WestTekFloraImplantExtension>();
			if (modExtension != null)
			{
				list.Add(modExtension.category);
			}
		}

		return list;
	}

	public static int CountFloraImplants(Pawn pawn)
	{
		return GetFloraImplantCategories(pawn).Count;
	}

	public static bool HasEnoughFloraImplantsForOvergrown(Pawn pawn)
	{
		return CountFloraImplants(pawn) >= 3;
	}

	public static GeneDef GeneForCategory(WestTekFloraImplantCategory category)
	{
		return category switch
		{
			WestTekFloraImplantCategory.Senses => WestTekDefOf.WestTek_FEVSymbioticSenses,
			WestTekFloraImplantCategory.Motorics => WestTekDefOf.WestTek_FEVSymbioticMotorics,
			WestTekFloraImplantCategory.Organs => WestTekDefOf.WestTek_FEVSymbioticOrgans,
			_ => null,
		};
	}

	public static void ApplyRandomSymbiosisGeneFromImplants(Pawn pawn)
	{
		if (pawn?.genes?.Xenotype == WestTekDefOf.WestTek_Xenotype_Numen && !HasGene(pawn, WestTekDefOf.WestTek_FEVSymbioticSenses) && !HasGene(pawn, WestTekDefOf.WestTek_FEVSymbioticMotorics) && !HasGene(pawn, WestTekDefOf.WestTek_FEVSymbioticOrgans))
		{
			List<WestTekFloraImplantCategory> list = GetFloraImplantCategories(pawn).Distinct().ToList();
			if (list.Count != 0)
			{
				GeneDef geneDef = GeneForCategory(list.RandomElement());
				AddEndogeneIfMissing(pawn, geneDef);
			}
		}
	}

	public static void ApplyNumenMutation(Pawn pawn)
	{
		if (IsEligibleForNumenMutation(pawn))
		{
			WestTekMutationUtility.ReplaceXenotype(pawn, WestTekDefOf.WestTek_Xenotype_Numen);
			ApplyRandomSymbiosisGeneFromImplants(pawn);
			TryApplyOvergrownMutation(pawn);
			WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
			RefreshGraphics(pawn);
		}
	}

	public static void ApplySporeCarrierMutation(Pawn pawn)
	{
		if (IsEligibleForSporeCarrierMutation(pawn))
		{
			WestTekMutationUtility.ReplaceXenotype(pawn, WestTekDefOf.WestTek_Xenotype_SporeCarrier);
			WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
			RefreshGraphics(pawn);
		}
	}

	public static bool TryApplyOvergrownMutation(Pawn pawn)
	{
		if (!IsEligibleForOvergrownMutation(pawn) || !HasEnoughFloraImplantsForOvergrown(pawn))
		{
			return false;
		}

		WestTekMutationUtility.ReplaceXenotype(pawn, WestTekDefOf.WestTek_Xenotype_Overgrown);
		WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
		RefreshGraphics(pawn);
		return true;
	}

	public static List<HediffDef> GetRegrowthOptionsForPart(BodyPartDef bodyPartDef)
	{
		if (bodyPartDef == null)
		{
			return new List<HediffDef>();
		}

		return DefDatabase<HediffDef>.AllDefsListForReading.Where(delegate (HediffDef def)
		{
			WestTekPlantRegrowthExtension modExtension = def.GetModExtension<WestTekPlantRegrowthExtension>();
			return modExtension?.appliesToParts != null && modExtension.appliesToParts.Contains(bodyPartDef);
		}).ToList();
	}

	public static bool TryRegrowSymbiotePart(Pawn pawn, BodyPartRecord part)
	{
		if (pawn?.health == null || part?.def == null)
		{
			return false;
		}

		List<HediffDef> regrowthOptionsForPart = GetRegrowthOptionsForPart(part.def);
		if (regrowthOptionsForPart.Count == 0)
		{
			return false;
		}

		Hediff hediff = pawn.health.hediffSet.hediffs.FirstOrDefault((Hediff hediff3) => hediff3 is Hediff_MissingPart && hediff3.Part == part);
		if (hediff != null)
		{
			pawn.health.RemoveHediff(hediff);
		}

		Hediff hediff2 = HediffMaker.MakeHediff(regrowthOptionsForPart.RandomElement(), pawn, part);
		pawn.health.AddHediff(hediff2, part);
		ApplyRandomSymbiosisGeneFromImplants(pawn);
		TryApplyOvergrownMutation(pawn);
		return true;
	}

	public static bool IsUnderSunlight(Pawn pawn)
	{
		if (pawn == null || !pawn.Spawned || pawn.Map == null)
		{
			return false;
		}

		if (pawn.Position.Roofed(pawn.Map))
		{
			return false;
		}

		return pawn.Map.skyManager.CurSkyGlow > 0.35f;
	}

	public static bool IsOutside(Pawn pawn)
	{
		if (pawn == null || !pawn.Spawned || pawn.Map == null)
		{
			return false;
		}

		return !pawn.Position.Roofed(pawn.Map);
	}

	public static bool IsNearGauranlenTree(Pawn pawn, float radius = 12f)
	{
		if (pawn == null || !pawn.Spawned || pawn.Map == null)
		{
			return false;
		}

		foreach (Thing item in GenRadial.RadialDistinctThingsAround(pawn.Position, pawn.Map, radius, useCenter: true))
		{
			if (item.def?.defName == "Plant_TreeGauranlen")
			{
				return true;
			}
		}

		return false;
	}

	public static void RefreshGraphics(Pawn pawn)
	{
		pawn?.Drawer?.renderer?.SetAllGraphicsDirty();
		if (pawn != null)
		{
			PortraitsCache.SetDirty(pawn);
		}
	}
}
