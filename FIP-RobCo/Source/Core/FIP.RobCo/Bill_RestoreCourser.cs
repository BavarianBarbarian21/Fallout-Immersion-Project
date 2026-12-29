using System;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FIP.RobCo;

public sealed class Bill_RestoreCourser : Bill_Mech
{
	public override float BandwidthCost => 0f;

	public Bill_RestoreCourser()
	{
	}

	public Bill_RestoreCourser(RecipeDef recipe, Precept_ThingStyle precept = null) : base(recipe, precept)
	{
	}

	public override bool IsFixedOrAllowedIngredient(Thing thing)
	{
		if (!base.IsFixedOrAllowedIngredient(thing))
		{
			return false;
		}

		if (!(thing is Corpse { InnerPawn: var innerPawn }))
		{
			return true;
		}

		if (innerPawn?.kindDef?.defName == "RobCo_QuestCourser")
		{
			return innerPawn.genes?.GenesListForReading.Any((Gene gene) => gene.def == RobCoDefOf.RobCo_Gene_Courser) ?? false;
		}

		return false;
	}

	public override Thing CreateProducts()
	{
		Pawn pawn = (base.Gestator?.ResurrectingMechCorpse)?.InnerPawn;
		if (pawn == null || !IsCourser(pawn))
		{
			throw new InvalidOperationException("RobCo Courser restoration completed without its quest Courser corpse.");
		}

		if (pawn.Faction != Faction.OfPlayer)
		{
			pawn.SetFaction(Faction.OfPlayer);
		}

		if (!ResurrectionUtility.TryResurrect(pawn, new ResurrectionParams { dontSpawn = true, removeDiedThoughts = true }))
		{
			throw new InvalidOperationException("RimWorld rejected the RobCo Courser resurrection.");
		}

		if (pawn.IsWorldPawn())
		{
			Find.WorldPawns.RemovePawn(pawn);
		}

		return pawn;
	}

	private static bool IsCourser(Pawn pawn)
	{
		if (pawn?.kindDef?.defName == "RobCo_QuestCourser")
		{
			return pawn.genes?.GenesListForReading.Any((Gene gene) => gene.def == RobCoDefOf.RobCo_Gene_Courser) ?? false;
		}

		return false;
	}
}
