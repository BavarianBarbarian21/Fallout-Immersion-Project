using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public static class WestTekFaunaMutationUtility
{
	private const int SlanterAgeYears = 18;
	private static readonly string[] SlanterColors = new string[12]
	{
		"Cream",
		"Tan",
		"Red",
		"Rust",
		"DarkBrown",
		"Silver",
		"BlueGray",
		"Olive",
		"Moss",
		"Ash",
		"Golden",
		"Mint"
	};
	private static IEnumerable<GeneDef> SnuffyFurGenes
	{
		get
		{
			yield return WestTekDefOf.WestTek_White;
			yield return WestTekDefOf.WestTek_Gray;
			yield return WestTekDefOf.WestTek_Brown;
			yield return WestTekDefOf.WestTek_Purple;
			yield return WestTekDefOf.WestTek_Black;
			yield return WestTekDefOf.WestTek_Blonde;
			yield return WestTekDefOf.WestTek_Teal;
		}
	}

	private static IEnumerable<GeneDef> SlanterFurGenes => SlanterColors.Select((string c) => DefDatabase<GeneDef>.GetNamed("WestTek_" + c));
	private static IEnumerable<GeneDef> AllFurGenes => SnuffyFurGenes.Concat(SlanterFurGenes);

	private static IEnumerable<GeneDef> FaunaPackageGenes
	{
		get
		{
			yield return WestTekDefOf.WestTek_Gene_BAja;
			yield return WestTekDefOf.WestTek_Gene_MErowi;
			yield return WestTekDefOf.WestTek_Gene_RUffian;
			yield return WestTekDefOf.WestTek_Gene_ProcyonScrounger;
		}
	}

	public static bool IsRaccoon(Pawn pawn)
	{
		if (pawn == null)
		{
			return false;
		}

		if (!(pawn.def?.defName == "Raccoon"))
		{
			return pawn.kindDef?.defName == "Raccoon";
		}

		return true;
	}

	public static bool IsSLanter(Pawn pawn)
	{
		return pawn?.genes?.Xenotype == WestTekDefOf.WestTek_Xenotype_SLanter;
	}

	public static bool IsInSkinwalkerForm(Pawn pawn)
	{
		return HasActiveGene(pawn, WestTekDefOf.WestTek_Gene_SkinwalkerRaccoonShape);
	}

	public static bool IsSNuffy(Pawn pawn)
	{
		return pawn?.genes?.Xenotype == WestTekDefOf.WestTek_Xenotype_SNuffy;
	}

	public static bool IsGeneratedFaunaXenotype(XenotypeDef xenotype)
	{
		if (xenotype == null)
		{
			return false;
		}

		if (xenotype != WestTekDefOf.WestTek_Xenotype_SLanter && xenotype != WestTekDefOf.WestTek_Xenotype_SNuffy)
		{
			return xenotype.defName == "WestTek_Xenotype_SNuffy";
		}

		return true;
	}

	public static bool HasGene(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes == null || geneDef == null)
		{
			return false;
		}

		return pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == geneDef);
	}

	public static bool HasActiveGene(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes != null && geneDef != null)
		{
			return pawn.genes.HasActiveGene(geneDef);
		}

		return false;
	}

	public static bool HasSkinwalkerMutation(Pawn pawn)
	{
		return HasGene(pawn, WestTekDefOf.WestTek_Gene_SkinwalkerMutation);
	}

	public static bool CanUseSkinwalkerShift(Pawn pawn)
	{
		if (HasSkinwalkerMutation(pawn))
		{
			return IsSLanter(pawn);
		}

		return false;
	}

	private static bool CanReceiveFurGene(Pawn pawn)
	{
		bool flag = HasGene(pawn, WestTekDefOf.WestTek_Gene_Slanter);
		if ((IsSLanter(pawn) || IsSNuffy(pawn)) && flag)
		{
			return true;
		}

		return false;
	}

	public static bool HasAnyFurGene(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return false;
		}

		foreach (GeneDef allFurGene in AllFurGenes)
		{
			if (allFurGene != null && HasGene(pawn, allFurGene))
			{
				return true;
			}
		}

		return false;
	}

	public static bool HasAnyFaunaPackageGene(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return false;
		}

		foreach (GeneDef faunaPackageGene in FaunaPackageGenes)
		{
			if (faunaPackageGene != null && HasGene(pawn, faunaPackageGene))
			{
				return true;
			}
		}

		return false;
	}

	public static void AssignRandomFurGene(Pawn pawn)
	{
		if (pawn?.genes != null && CanReceiveFurGene(pawn) && !HasAnyFurGene(pawn))
		{
			List<GeneDef> list = (IsSNuffy(pawn) ? SnuffyFurGenes : SlanterFurGenes).Where((GeneDef gene) => gene != null).ToList();
			if (list.Count != 0)
			{
				GeneDef geneDef = list.RandomElement();
				pawn.genes.AddGene(geneDef, xenogene: false);
			}
		}
	}

	public static void AddEndogeneIfMissing(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes != null && geneDef != null && !HasGene(pawn, geneDef))
		{
			pawn.genes.AddGene(geneDef, xenogene: false);
		}
	}

	public static void AddEndogenesIfMissing(Pawn pawn, IEnumerable<GeneDef> genes)
	{
		if (pawn?.genes == null || genes == null)
		{
			return;
		}

		foreach (GeneDef gene in genes)
		{
			AddEndogeneIfMissing(pawn, gene);
		}
	}

	public static void SetExactBiologicalAndChronologicalAge(Pawn pawn, int years)
	{
		if (pawn?.ageTracker != null)
		{
			long num = years * 3600000;
			pawn.ageTracker.AgeBiologicalTicks = num;
			pawn.ageTracker.BirthAbsTicks = GenTicks.TicksAbs - num;
		}
	}

	public static Pawn TransformRaccoonIntoSLanter(Pawn raccoon)
	{
		if (raccoon == null || raccoon.MapHeld == null)
		{
			return null;
		}

		Map mapHeld = raccoon.MapHeld;
		IntVec3 positionHeld = raccoon.PositionHeld;
		Gender gender = raccoon.gender;
		Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist, Faction.OfPlayer);
		if (gender == Gender.Male || gender == Gender.Female)
		{
			pawn.gender = gender;
		}

		WestTekMutationUtility.ReplaceXenotype(pawn, WestTekDefOf.WestTek_Xenotype_SLanter);
		SetExactBiologicalAndChronologicalAge(pawn, 18);
		WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
		AssignRandomFurGene(pawn);
		raccoon.DeSpawnOrDeselect();
		raccoon.Destroy();
		GenSpawn.Spawn(pawn, positionHeld, mapHeld);
		RefreshGraphics(pawn);
		return pawn;
	}

	public static void ApplyExperimentalSkinwalkerMutation(Pawn pawn)
	{
		if (pawn?.genes != null)
		{
			AddEndogeneIfMissing(pawn, WestTekDefOf.WestTek_Gene_SkinwalkerMutation);
			WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
			AssignRandomFurGene(pawn);
			RefreshGraphics(pawn);
		}
	}

	public static void TransformSLanterIntoSNuffy(Pawn pawn)
	{
		if (pawn?.genes != null)
		{
			WestTekMutationUtility.ReplaceXenotype(pawn, WestTekDefOf.WestTek_Xenotype_SNuffy);
			WestTekSpecialUtility.AssignGeneratedSpecials(pawn);
			AssignRandomFurGene(pawn);
			RefreshGraphics(pawn);
		}
	}

	public static bool ToggleSkinwalkerForm(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return false;
		}

		if (!IsSLanter(pawn) || !HasSkinwalkerMutation(pawn))
		{
			return false;
		}

		Gene gene = pawn.genes.GetGene(WestTekDefOf.WestTek_Gene_SkinwalkerRaccoonShape);
		if (gene != null)
		{
			pawn.genes.RemoveGene(gene);
		}
		else
		{
			pawn.genes.AddGene(WestTekDefOf.WestTek_Gene_SkinwalkerRaccoonShape, xenogene: true);
		}

		RefreshGraphics(pawn);
		return true;
	}

	public static void RefreshGraphics(Pawn pawn)
	{
		if (pawn?.Drawer?.renderer != null)
		{
			pawn.Drawer.renderer.renderTree?.SetDirty();
			pawn.Drawer.renderer.SetAllGraphicsDirty();
		}

		if (pawn != null)
		{
			PortraitsCache.SetDirty(pawn);
		}
	}
}
