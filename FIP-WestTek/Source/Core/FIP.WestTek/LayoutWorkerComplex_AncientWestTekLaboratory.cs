using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public class LayoutWorkerComplex_AncientWestTekLaboratory : LayoutWorkerComplex
{
	private static readonly IntRange RandomSubjectCorpseAge = new IntRange(0, 360000000);
	private readonly List<CellRect> tmpAllRoomRects = new List<CellRect>();
	public LayoutWorkerComplex_AncientWestTekLaboratory(LayoutDef def) : base(def)
	{
	}

	public override Faction GetFixedHostileFactionForThreats()
	{
		return Faction.OfMechanoids;
	}

	protected override void PreSpawnThreats(List<LayoutRoom> rooms, Map map, List<Thing> allSpawnedThings)
	{
		base.PreSpawnThreats(rooms, map, allSpawnedThings);
		tmpAllRoomRects.Clear();
		tmpAllRoomRects.AddRange(rooms.Where((LayoutRoom room) => room.requiredDef == null).SelectMany((LayoutRoom room) => room.rects));
		if (tmpAllRoomRects.Count == 0)
		{
			return;
		}

		CellRect bounds = tmpAllRoomRects[0];
		for (int num = 1; num < tmpAllRoomRects.Count; num++)
		{
			bounds = bounds.Encapsulate(tmpAllRoomRects[num]);
		}

		bool flag = false;
		foreach (CellRect item in tmpAllRoomRects.OrderBy((CellRect rect) => rect.Contains(bounds.CenterCell) ? 0f : rect.CenterCell.DistanceTo(bounds.CenterCell)))
		{
			if (TryPlaceWestTekCache(item, map, out var casket))
			{
				allSpawnedThings.Add(casket);
				flag = true;
				break;
			}
		}

		if (!flag)
		{
			Log.Error("Failed to place FEV cache in ancient West Tek laboratory.");
		}

		tmpAllRoomRects.Clear();
	}

	private bool TryPlaceWestTekCache(CellRect room, Map map, out Building_AncientCryptosleepPod casket)
	{
		foreach (IntVec3 item in room.Cells.InRandomOrder())
		{
			if (CanPlaceCasketAt(item, map))
			{
				casket = (Building_AncientCryptosleepPod)GenSpawn.Spawn(ThingDefOf.AncientCryptosleepPod, item, map);
				casket.openedSignal = "WestTekLaboratoryCacheOpened" + Find.UniqueIDsManager.GetNextSignalTagID();
				Pawn pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.SpaceRefugee, Faction.OfAncients, PawnGenerationContext.NonPlayer, null, forceGenerateNewPawn: false, allowDead: false, allowDowned: false, canGeneratePawnRelations: true, mustBeCapableOfViolence: false, 1f, forceAddFreeWarmLayerIfNeeded: false, allowGay: true, allowPregnant: false, allowFood: true, allowAddictions: true, inhabitant: false, certainlyBeenInCryptosleep: true, forceRedressWorldPawnIfFormerColonist: false, worldPawnFactionDoesntMatter: false, 0f, 0f, null, 1f, null, null, null, null, null, null, null, null, null, null, null, null, forceNoIdeo: false, forceNoBackstory: false, forbidAnyTitle: false, forceDead: true));
				HediffDef namedSilentFail = DefDatabase<HediffDef>.GetNamedSilentFail("MechlinkImplant");
				Hediff hediff = ((namedSilentFail == null) ? null : pawn.health?.hediffSet?.GetFirstHediffOfDef(namedSilentFail));
				if (hediff != null)
				{
					pawn.health.RemoveHediff(hediff);
				}

				pawn.Corpse.Age = RandomSubjectCorpseAge.RandomInRange;
				pawn.relations.hidePawnRelations = true;
				CompRottable comp = pawn.Corpse.GetComp<CompRottable>();
				if (comp != null)
				{
					comp.RotProgress += pawn.Corpse.Age;
				}

				casket.TryAcceptThing(pawn.Corpse, allowSpecialEffects: false);
				TriggerUnfogged triggerUnfogged = (TriggerUnfogged)ThingMaker.MakeThing(ThingDefOf.TriggerUnfogged);
				triggerUnfogged.signalTag = "WestTekLaboratoryCacheUnfogged" + Find.UniqueIDsManager.GetNextSignalTagID();
				GenSpawn.Spawn(triggerUnfogged, casket.Position, map);
				SignalAction_Message obj = (SignalAction_Message)ThingMaker.MakeThing(ThingDefOf.SignalAction_Message);
				obj.signalTag = triggerUnfogged.signalTag;
				obj.message = "You have located a sealed ancient West Tek cryopod. It likely contains FEV research material.";
				obj.messageType = MessageTypeDefOf.PositiveEvent;
				obj.lookTargets = casket;
				GenSpawn.Spawn(obj, casket.Position, map);
				SignalAction_Message obj2 = (SignalAction_Message)ThingMaker.MakeThing(ThingDefOf.SignalAction_Message);
				obj2.signalTag = casket.openedSignal;
				obj2.message = "The ancient West Tek cache has been opened. Recover the FEV probes and unstable dosages inside.";
				obj2.messageType = MessageTypeDefOf.PositiveEvent;
				obj2.lookTargets = casket;
				GenSpawn.Spawn(obj2, casket.Position, map);
				ScatterDebrisUtility.ScatterFilthAroundThing(casket, map, ThingDefOf.Filth_MachineBits);
				SpawnLootNear(casket.Position, map, WestTekDefOf.WestTek_FEVProbe, Rand.RangeInclusive(2, 4));
				SpawnLootNear(casket.Position, map, WestTekDefOf.WestTek_UnrefinedFEVDosage, Rand.RangeInclusive(1, 2));
				return true;
			}
		}

		casket = null;
		return false;
	}

	private static bool CanPlaceCasketAt(IntVec3 cell, Map map)
	{
		foreach (IntVec3 item in GenAdj.OccupiedRect(cell, Rot4.North, ThingDefOf.AncientCryptosleepPod.Size).ExpandedBy(1))
		{
			if (item.GetEdifice(map) != null)
			{
				return false;
			}
		}

		return true;
	}

	private static void SpawnLootNear(IntVec3 center, Map map, ThingDef def, int stackCount)
	{
		foreach (IntVec3 item in GenRadial.RadialCellsAround(center, 2.9f, useCenter: true))
		{
			if (item.InBounds(map) && item.Standable(map))
			{
				Thing thing = ThingMaker.MakeThing(def);
				thing.stackCount = stackCount;
				GenSpawn.Spawn(thing, item, map);
				return;
			}
		}

		Thing thing2 = ThingMaker.MakeThing(def);
		thing2.stackCount = stackCount;
		GenSpawn.Spawn(thing2, center, map);
	}
}
