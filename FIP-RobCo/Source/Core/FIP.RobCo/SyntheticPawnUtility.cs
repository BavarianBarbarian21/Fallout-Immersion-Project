using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.RobCo;

public static class SyntheticPawnUtility
{
	private const string Gen1BodyPath = "FIP-RobCo/Robots/Synth/Gen1/RobCo_SynthT1";
	private const string Gen2BodyPath = "FIP-RobCo/Robots/Synth/Gen2/RobCo_SynthT2_body_Male";
	private const string Gen2HeadPath = "FIP-RobCo/Robots/Synth/Gen2/RobCo_SynthT2_head_Male";
	private const string ThinkTankPath = "FIP-RobCo/Robots/ThinkTank/RobCo_Thinktank";
	private static List<GeneDef> biogelColorDefs;
	public static bool HasActiveGene(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes != null && geneDef != null)
		{
			return pawn.genes.HasActiveGene(geneDef);
		}

		return false;
	}

	public static bool IsThinkTank(Pawn pawn)
	{
		return HasActiveGene(pawn, RobCoDefOf.RobCo_Gene_ThinkTankCore);
	}

	public static bool IsGen2Synth(Pawn pawn)
	{
		return HasActiveGene(pawn, RobCoDefOf.RobCo_Gene_SynthBody);
	}

	public static bool IsGen1Synth(Pawn pawn)
	{
		return pawn?.def == RobCoDefOf.RobCo_Gen1Synth;
	}

	public static void ConvertToThinkTank(Pawn pawn)
	{
		if (pawn?.genes == null || RobCoDefOf.RobCo_ThinkTank == null || IsThinkTank(pawn))
		{
			return;
		}

		LeaveBodyBehind(pawn);
		List<GeneDef> list = (
			from g in pawn.genes.GenesListForReading
			where g.Active && g.def.displayCategory?.defName == "WestTek_SPECIAL"
			select g.def).Distinct().ToList();
		foreach (Gene item in pawn.genes.GenesListForReading.ToList())
		{
			pawn.genes.RemoveGene(item);
		}

		pawn.genes.SetXenotype(RobCoDefOf.RobCo_ThinkTank);
		foreach (GeneDef item2 in list)
		{
			pawn.genes.AddGene(item2, xenogene: false);
		}

		BodyPartRecord brain = pawn.health.hediffSet.GetBrain();
		foreach (Hediff item3 in pawn.health.hediffSet.hediffs.Where((Hediff h) => h.Part != brain).ToList())
		{
			pawn.health.RemoveHediff(item3);
		}

		EnsureThinkTankState(pawn);
	}

	private static void LeaveBodyBehind(Pawn pawn)
	{
		if (pawn.MapHeld == null)
		{
			return;
		}

		int duplicateOf = pawn.duplicate?.duplicateOf ?? int.MinValue;
		Pawn pawn2 = Current.Game.GetComponent<GameComponent_PawnDuplicator>().Duplicate(pawn);
		if (pawn.duplicate != null)
		{
			pawn.duplicate.duplicateOf = duplicateOf;
		}

		if (pawn2.duplicate != null)
		{
			pawn2.duplicate.duplicateOf = int.MinValue;
		}

		foreach (Hediff hediff in pawn.health.hediffSet.hediffs.Where((Hediff h) => h.def.countsAsAddedPartOrImplant))
		{
			if (!pawn2.health.hediffSet.hediffs.Any((Hediff h) => h.def == hediff.def && h.Part == hediff.Part))
			{
				Hediff hediff2 = HediffMaker.MakeHediff(hediff.def, pawn2, hediff.Part);
				hediff2.CopyFrom(hediff);
				pawn2.health.AddHediff(hediff2, hediff.Part);
			}
		}

		pawn2.SetFaction(null);
		foreach (Apparel item in pawn.apparel.WornApparel.ToList())
		{
			pawn.apparel.Remove(item);
			pawn2.apparel.Wear(item, dropReplacedApparel: false);
		}

		BodyPartRecord brain = pawn2.health.hediffSet.GetBrain();
		if (brain != null)
		{
			pawn2.health.AddHediff(HediffDefOf.MissingBodyPart, brain);
		}

		if (!pawn2.Dead)
		{
			pawn2.Kill(null, null);
		}

		if (pawn2.Corpse != null)
		{
			GenPlace.TryPlaceThing(pawn2.Corpse, pawn.PositionHeld, pawn.MapHeld, ThingPlaceMode.Near);
		}
	}

	public static void EnsureThinkTankState(Pawn pawn)
	{
		if (pawn?.genes == null || !IsThinkTank(pawn))
		{
			return;
		}

		bool flag = false;
		if (pawn.story != null)
		{
			if (RobCoDefOf.RobCo_ThinkTankBodyType != null && pawn.story.bodyType != RobCoDefOf.RobCo_ThinkTankBodyType)
			{
				pawn.story.bodyType = RobCoDefOf.RobCo_ThinkTankBodyType;
				flag = true;
			}

			if (RobCoDefOf.RobCo_ThinkTankHead != null && pawn.story.headType != RobCoDefOf.RobCo_ThinkTankHead)
			{
				pawn.story.headType = RobCoDefOf.RobCo_ThinkTankHead;
				flag = true;
			}

			HairDef namedSilentFail = DefDatabase<HairDef>.GetNamedSilentFail("Bald");
			if (namedSilentFail != null && pawn.story.hairDef != namedSilentFail)
			{
				pawn.story.hairDef = namedSilentFail;
				flag = true;
			}
		}

		if (EnsureBiogelColor(pawn))
		{
			flag = true;
		}

		RemoveApparelAndImplants(pawn);
		if (flag)
		{
			RefreshGraphics(pawn);
		}
	}

	public static Color BiogelColorFor(Pawn pawn)
	{
		if (pawn?.genes != null)
		{
			foreach (Gene item in pawn.genes.GenesListForReading)
			{
				ThinkTankBiogelExtension modExtension = item.def.GetModExtension<ThinkTankBiogelExtension>();
				if (modExtension != null && item.Active)
				{
					return modExtension.color;
				}
			}
		}

		return new Color(0.55f, 0.28f, 0.82f);
	}

	public static Graphic Gen1BodyGraphic(Graphic original)
	{
		return GraphicDatabase.Get<Graphic_Multi>("FIP-RobCo/Robots/Synth/Gen1/RobCo_SynthT1", ShaderDatabase.Cutout, original?.drawSize ?? Vector2.one, Color.white);
	}

	public static Graphic Gen2BodyGraphic(Pawn pawn, Graphic original)
	{
		return GraphicDatabase.Get<Graphic_Multi>("FIP-RobCo/Robots/Synth/Gen2/RobCo_SynthT2_body_Male" + (pawn.ageTracker.AgeBiologicalYearsFloat >= 30f ? "Damaged" : ""), ShaderDatabase.Cutout, original?.drawSize ?? Vector2.one, Color.white);
	}

	public static Graphic Gen2HeadGraphic(Pawn pawn, Graphic original)
	{
		return GraphicDatabase.Get<Graphic_Multi>("FIP-RobCo/Robots/Synth/Gen2/RobCo_SynthT2_head_Male" + (pawn.ageTracker.AgeBiologicalYearsFloat >= 30f ? "Damaged" : ""), ShaderDatabase.Cutout, original?.drawSize ?? Vector2.one, Color.white);
	}

	public static Graphic ThinkTankGraphic(Pawn pawn, Graphic original)
	{
		return GraphicDatabase.Get<Graphic_Multi>("FIP-RobCo/Robots/ThinkTank/RobCo_Thinktank", ShaderDatabase.CutoutComplex, new Vector2(1.5f, 1.5f), BiogelColorFor(pawn), Color.white);
	}

	public static Graphic InvisibleGraphic(Graphic original)
	{
		return GraphicDatabase.Get<Graphic_Multi>("FIP-RobCo/Robots/Synth/Gen2/RobCo_SynthT2_body_Male", ShaderDatabase.Invisible, original?.drawSize ?? Vector2.one, Color.white);
	}

	public static void ExpandBiosphereImmunities()
	{
		GeneDef robCo_Gene_Biosphere = RobCoDefOf.RobCo_Gene_Biosphere;
		if (robCo_Gene_Biosphere == null)
		{
			return;
		}

		GeneDef geneDef = robCo_Gene_Biosphere;
		if (geneDef.makeImmuneTo == null)
		{
			geneDef.makeImmuneTo = new List<HediffDef>();
		}

		geneDef = robCo_Gene_Biosphere;
		if (geneDef.hediffGiversCannotGive == null)
		{
			geneDef.hediffGiversCannotGive = new List<HediffDef>();
		}

		foreach (HediffDef item in DefDatabase<HediffDef>.AllDefsListForReading)
		{
			List<HediffCompProperties> comps = item.comps;
			if (comps != null && comps.Any((HediffCompProperties comp) => comp is HediffCompProperties_Immunizable))
			{
				if (!robCo_Gene_Biosphere.makeImmuneTo.Contains(item))
				{
					robCo_Gene_Biosphere.makeImmuneTo.Add(item);
				}

				if (!robCo_Gene_Biosphere.hediffGiversCannotGive.Contains(item))
				{
					robCo_Gene_Biosphere.hediffGiversCannotGive.Add(item);
				}
			}
		}
	}

	public static void RefreshGraphics(Pawn pawn)
	{
		pawn?.Drawer?.renderer?.SetAllGraphicsDirty();
		if (pawn != null)
		{
			PortraitsCache.SetDirty(pawn);
		}
	}

	private static void AddGeneIfMissing(Pawn pawn, GeneDef geneDef)
	{
		if (pawn?.genes != null && geneDef != null && !pawn.genes.GenesListForReading.Any((Gene gene) => gene.def == geneDef))
		{
			pawn.genes.AddGene(geneDef, xenogene: false);
		}
	}

	private static bool EnsureBiogelColor(Pawn pawn)
	{
		if (pawn?.genes == null)
		{
			return false;
		}

		if (pawn.genes.GenesListForReading.Any((Gene gene) => gene.def.GetModExtension<ThinkTankBiogelExtension>() != null))
		{
			return false;
		}

		if (biogelColorDefs == null)
		{
			biogelColorDefs = DefDatabase<GeneDef>.AllDefsListForReading.Where((GeneDef def) => def.GetModExtension<ThinkTankBiogelExtension>() != null).ToList();
		}

		if (biogelColorDefs.Count == 0)
		{
			return false;
		}

		pawn.genes.AddGene(biogelColorDefs.RandomElement(), xenogene: false);
		return true;
	}

	private static void RemoveApparelAndImplants(Pawn pawn)
	{
		if (pawn != null)
		{
			Pawn_ApparelTracker apparel = pawn.apparel;
			if (apparel != null && apparel.AnyApparel)
			{
				pawn.apparel.DropAllOrMoveAllToInventory();
			}
		}

		if (pawn?.health?.hediffSet?.hediffs == null)
		{
			return;
		}

		foreach (Hediff item in pawn.health.hediffSet.hediffs.Where((Hediff hediff) => hediff.def.countsAsAddedPartOrImplant).ToList())
		{
			pawn.health.RemoveHediff(item);
		}
	}
}
