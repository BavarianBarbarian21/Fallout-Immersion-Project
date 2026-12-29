using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public abstract class Recipe_AdministerFEVBase : Recipe_Surgery
{
	protected abstract bool AllowsColonists { get; }
	protected abstract bool AllowsPrisoners { get; }
	protected abstract bool AllowsSlaves { get; }

	protected abstract FEVMutationOutcome RollOutcome();
	public override bool AvailableOnNow(Thing thing, BodyPartRecord part = null)
	{
		if (!base.AvailableOnNow(thing, part))
		{
			return false;
		}

		if (!(thing is Pawn pawn))
		{
			return false;
		}

		if (!pawn.RaceProps.Humanlike || !pawn.RaceProps.IsFlesh)
		{
			return false;
		}

		if (WestTekMutationUtility.IsMutationBlockedXenotype(pawn))
		{
			return false;
		}

		bool isFreeColonist = pawn.IsFreeColonist;
		bool isPrisonerOfColony = pawn.IsPrisonerOfColony;
		bool isSlaveOfColony = pawn.IsSlaveOfColony;
		if ((!isFreeColonist || !AllowsColonists) && (!isPrisonerOfColony || !AllowsPrisoners))
		{
			if (isSlaveOfColony)
			{
				return AllowsSlaves;
			}

			return false;
		}

		return true;
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		if (pawn != null && pawn.MapHeld != null)
		{
			switch (RollOutcome())
			{
				case FEVMutationOutcome.Centaur:
					TransformIntoCentaur(pawn);
					break;
				case FEVMutationOutcome.SuperMutant:
					TransformIntoSuperMutant(pawn);
					break;
				default:
					DestroyBody(pawn);
					break;
			}
		}
	}

	private static void TransformIntoSuperMutant(Pawn pawn)
	{
		WestTekAppearanceMutation.ApplyXenotype(pawn, ChooseSuperMutantXenotype(pawn));
		pawn.Drawer?.renderer?.SetAllGraphicsDirty();
		PortraitsCache.SetDirty(pawn);
	}

	private static void TransformIntoCentaur(Pawn pawn)
	{
		Map mapHeld = pawn.MapHeld;
		IntVec3 positionHeld = pawn.PositionHeld;
		Faction faction = ResolveCentaurFaction(pawn);
		KillWithoutCorpse(pawn);
		Pawn pawn2 = PawnGenerator.GeneratePawn(WestTekDefOf.WestTek_Centaur, faction);
		GenSpawn.Spawn(pawn2, positionHeld, mapHeld);
		if (faction == Faction.OfPlayer && pawn2.training != null)
		{
			pawn2.training.Train(TrainableDefOf.Obedience, null, complete: true);
			pawn2.training.Train(TrainableDefOf.Release, null, complete: true);
		}
	}

	private static void DestroyBody(Pawn pawn)
	{
		Map mapHeld = pawn.MapHeld;
		IntVec3 positionHeld = pawn.PositionHeld;
		SpawnBloodBurst(positionHeld, mapHeld);
		KillWithoutCorpse(pawn);
		GenPlace.TryPlaceThing(ThingMaker.MakeThing(WestTekDefOf.WestTek_FEVProbe), positionHeld, mapHeld, ThingPlaceMode.Near);
	}

	private static void SpawnBloodBurst(IntVec3 center, Map map)
	{
		foreach (IntVec3 item in GenRadial.RadialCellsAround(center, 1.9f, useCenter: true))
		{
			if (item.InBounds(map))
			{
				GenPlace.TryPlaceThing(ThingMaker.MakeThing(ThingDefOf.Filth_Blood), item, map, ThingPlaceMode.Near);
			}
		}
	}

	private static void KillWithoutCorpse(Pawn pawn)
	{
		pawn.Kill(null, null);
		pawn.Corpse?.Destroy();
	}

	private static Faction ResolveCentaurFaction(Pawn pawn)
	{
		if (pawn.IsColonist || pawn.IsPrisonerOfColony || pawn.IsSlaveOfColony)
		{
			return Faction.OfPlayer;
		}

		return pawn.Faction;
	}

	private static XenotypeDef ChooseSuperMutantXenotype(Pawn pawn)
	{
		XenotypeDef xenotype = pawn.genes.Xenotype;
		if (xenotype == WestTekDefOf.WestTek_Xenotype_PureHumans || xenotype == WestTekDefOf.WestTek_Xenotype_VaultDweller)
		{
			return WestTekDefOf.WestTek_Xenotype_SuperMutantFirst;
		}

		return WestTekDefOf.WestTek_Xenotype_SuperMutantSecond;
	}
}
