using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FIP.RobCo;

public class RobCoCourierCamp : Site
{
	public string branchDefName;
	public int expirationTick;
	public int targetThingId = -1;
	public bool mapInitialized;
	public bool succeeded;
	public bool failed;
	public bool vaultQueued;
	public bool rewardPending;
	public bool fallbackPending;
	public bool rewardDelivered;
	private Pawn targetPawn;
	private Thing pendingChip;
	private Caravan rewardCaravan;
	private RobCoPlatinumQuestBranchDef Branch => DefDatabase<RobCoPlatinumQuestBranchDef>.GetNamedSilentFail(branchDefName);

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref branchDefName, "branchDefName");
		Scribe_Values.Look(ref expirationTick, "expirationTick", 0);
		Scribe_Values.Look(ref targetThingId, "targetThingId", -1);
		Scribe_Values.Look(ref mapInitialized, "mapInitialized", defaultValue: false);
		Scribe_Values.Look(ref succeeded, "succeeded", defaultValue: false);
		Scribe_Values.Look(ref failed, "failed", defaultValue: false);
		Scribe_Values.Look(ref vaultQueued, "vaultQueued", defaultValue: false);
		Scribe_Values.Look(ref rewardPending, "rewardPending", defaultValue: false);
		Scribe_Values.Look(ref fallbackPending, "fallbackPending", defaultValue: false);
		Scribe_Values.Look(ref rewardDelivered, "rewardDelivered", defaultValue: false);
		Scribe_References.Look(ref targetPawn, "targetPawn");
		Scribe_Deep.Look(ref pendingChip, "pendingChip");
		Scribe_References.Look(ref rewardCaravan, "rewardCaravan");
	}

	protected override void Tick()
	{
		base.Tick();
		if (succeeded)
		{
			QueueVaultIfNeeded();
			if (!base.HasMap)
			{
				RobCoQuestUtility.DestroyWorldObject(this);
			}

			return;
		}

		if (failed)
		{
			if (!base.HasMap)
			{
				RobCoQuestUtility.DestroyWorldObject(this);
			}

			return;
		}

		Map map = (base.HasMap ? base.Map : null);
		if (map != null && !mapInitialized)
		{
			EnsureMapInitialized(map);
		}

		if (!succeeded && !failed && map != null && mapInitialized)
		{
			if (rewardPending)
			{
				TryCompletePendingReward(map, mapBeingRemoved: false);
			}
			else
			{
				CheckCourierState(map, mapBeingRemoved: false);
			}
		}
		else if (!succeeded && !failed && rewardPending && Find.TickManager.TicksGame % 250 == 0)
		{
			TryCompletePendingReward(null, mapBeingRemoved: false);
		}

		if (succeeded)
		{
			QueueVaultIfNeeded();
			if (!base.HasMap)
			{
				RobCoQuestUtility.DestroyWorldObject(this);
			}
		}
		else if (Find.TickManager.TicksGame % 250 == 0 && !failed && !succeeded && !rewardPending && expirationTick > 0 && Find.TickManager.TicksGame >= expirationTick)
		{
			FailCourier();
			if (!base.HasMap)
			{
				RobCoQuestUtility.DestroyWorldObject(this);
			}
		}
	}

	public override string GetInspectString()
	{
		string text = base.GetInspectString();
		if (expirationTick > 0 && !succeeded && !failed)
		{
			int num = expirationTick - Find.TickManager.TicksGame;
			if (num > 0)
			{
				text = text + (text.NullOrEmpty() ? string.Empty : "\n") + "RobCoQuestCourierWindow".Translate(num.ToStringTicksToPeriod()).Resolve();
			}
		}

		return text;
	}

	public override void Notify_MyMapAboutToBeRemoved()
	{
		try
		{
			Map map = (base.HasMap ? base.Map : null);
			if (!succeeded && !failed)
			{
				if (rewardPending)
				{
					TryCompletePendingReward(map, mapBeingRemoved: true);
				}
				else if (map != null && mapInitialized)
				{
					CheckCourierState(map, mapBeingRemoved: true);
				}
				else
				{
					FailCourier();
				}
			}

			if (succeeded)
			{
				QueueVaultIfNeeded();
			}
		}
		finally
		{
			base.Notify_MyMapAboutToBeRemoved();
		}
	}

	public override void Notify_MyMapRemoved(Map map)
	{
		if (succeeded)
		{
			QueueVaultIfNeeded();
		}

		base.Notify_MyMapRemoved(map);
		if (succeeded || failed)
		{
			RobCoQuestUtility.DestroyWorldObject(this);
		}
	}

	private void EnsureMapInitialized(Map map)
	{
		mapInitialized = true;
		Pawn pawn;
		try
		{
			pawn = GenerateCourierTarget();
		}
		catch (Exception arg)
		{
			Log.Error(string.Format("RobCo courier pawn generation failed for {0}: {1}", base.Faction?.Name ?? "<no faction>", arg));
			pawn = null;
		}

		if (pawn == null)
		{
			BeginFallbackReward(map, mapBeingRemoved: false);
			return;
		}

		IntVec3 loc = CellFinder.RandomClosewalkCellNear(map.Center, map, 12);
		try
		{
			GenSpawn.Spawn(pawn, loc, map);
			targetPawn = pawn;
			targetThingId = pawn.thingIDNumber;
		}
		catch (Exception arg2)
		{
			Log.Error($"RobCo courier could not be spawned; using the quest fallback: {arg2}");
			if (!pawn.Destroyed)
			{
				pawn.Discard(silentlyRemoveReferences: true);
			}

			BeginFallbackReward(map, mapBeingRemoved: false);
		}
	}

	private Pawn GenerateCourierTarget()
	{
		if (base.Faction == null)
		{
			return null;
		}

		List<Pawn> list = PawnGroupMakerUtility.GeneratePawns(new PawnGroupMakerParms { groupKind = PawnGroupKindDefOf.Combat, tile = base.Tile, faction = base.Faction, points = (Branch?.stage1TargetPoints ?? 600f), generateFightersOnly = true }).ToList();
		Pawn pawn = list.OrderByDescending((Pawn pawn2) => pawn2.kindDef?.combatPower ?? 0f).FirstOrDefault();
		foreach (Pawn item in list)
		{
			if (item != pawn && !item.Destroyed)
			{
				item.Discard(silentlyRemoveReferences: true);
			}
		}

		return pawn;
	}

	public void EnsureSitePart()
	{
		if (parts == null || parts.Count <= 0)
		{
			parts = new List<SitePart>
			{
				new SitePart(this, RobCoQuestDefOf.RobCo_CourierTrail, new SitePartParams())
			};
		}
	}

	private void CheckCourierState(Map map, bool mapBeingRemoved)
	{
		ResolveTargetReference(map);
		if (targetPawn == null)
		{
			FailCourier();
		}
		else if (!targetPawn.Dead)
		{
			if (mapBeingRemoved)
			{
				FailCourier();
			}
		}
		else
		{
			rewardPending = true;
			fallbackPending = false;
			TryCompletePendingReward(map, mapBeingRemoved);
		}
	}

	private void ResolveTargetReference(Map map)
	{
		if (targetPawn != null || targetThingId < 0)
		{
			return;
		}

		targetPawn = map.mapPawns.AllPawns.FirstOrDefault((Pawn pawn) => pawn.thingIDNumber == targetThingId);
		if (targetPawn == null)
		{
			targetPawn = (
				from corpse in map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse).OfType<Corpse>()select corpse.InnerPawn).FirstOrDefault((Pawn pawn) => pawn?.thingIDNumber == targetThingId);
		}
	}

	private void BeginFallbackReward(Map map, bool mapBeingRemoved)
	{
		if (!succeeded && !failed)
		{
			rewardPending = true;
			fallbackPending = true;
			TryCompletePendingReward(map, mapBeingRemoved);
		}
	}

	private void TryCompletePendingReward(Map map, bool mapBeingRemoved)
	{
		if (!rewardPending || succeeded || failed)
		{
			return;
		}

		IntVec3 preferredCell = map?.Center ?? IntVec3.Invalid;
		if (!fallbackPending && map != null)
		{
			Pawn pawn = targetPawn;
			if (pawn != null)
			{
				Corpse corpse = pawn.Corpse;
				if (corpse != null && corpse.PositionHeld.IsValid)
				{
					preferredCell = targetPawn.Corpse.PositionHeld;
				}
			}
		}

		Thing thing = TryDeliverPendingChip(map, preferredCell, mapBeingRemoved);
		if (thing != null)
		{
			bool flag = fallbackPending;
			pendingChip = null;
			rewardCaravan = null;
			rewardDelivered = true;
			rewardPending = false;
			fallbackPending = false;
			succeeded = true;
			if (!flag)
			{
				base.Faction?.TryAffectGoodwillWith(Faction.OfPlayer, -100);
			}

			QueueVaultIfNeeded();
			LookTargets lookTargets = (thing.Destroyed ? new LookTargets(this) : new LookTargets(thing));
			RobCoQuestUtility.SendLetter((flag ? "RobCoQuestCourierFledLabel" : "RobCoQuestChipRecoveredLabel").Translate().Resolve(), flag ? "RobCoQuestCourierFledText".Translate().Resolve() : "RobCoQuestChipRecoveredText".Translate(base.Faction?.Name ?? "RobCoQuestBuyersFallback".Translate().Resolve()).Resolve(), LetterDefOf.PositiveEvent, lookTargets);
		}
	}

	private Thing TryDeliverPendingChip(Map map, IntVec3 preferredCell, bool mapBeingRemoved)
	{
		if (pendingChip == null)
		{
			pendingChip = ThingMaker.MakeThing(RobCoQuestDefOf.RobCo_PlatinumChip);
		}

		Thing thing = pendingChip;
		if (mapBeingRemoved || map == null)
		{
			Caravan caravan = rewardCaravan;
			if (caravan == null || caravan.Destroyed)
			{
				caravan = (rewardCaravan = Find.WorldObjects.PlayerControlledCaravanAt(base.Tile));
			}

			if (caravan != null && TryGiveToCaravan(thing, caravan))
			{
				return thing;
			}
		}

		if (map != null && !mapBeingRemoved && TryPlaceChip(thing, map, preferredCell.IsValid ? preferredCell : map.Center))
		{
			return thing;
		}

		Map anyPlayerHomeMap = Find.AnyPlayerHomeMap;
		if (anyPlayerHomeMap != null && anyPlayerHomeMap != map)
		{
			try
			{
				IntVec3 cell = CellFinder.RandomClosewalkCellNear(anyPlayerHomeMap.Center, anyPlayerHomeMap, 8);
				if (TryPlaceChip(thing, anyPlayerHomeMap, cell))
				{
					return thing;
				}
			}
			catch (Exception arg)
			{
				Log.Warning($"RobCo could not find a safe home-map cell for the pending platinum chip: {arg}");
			}
		}

		return null;
	}

	private static bool TryGiveToCaravan(Thing chip, Caravan caravan)
	{
		try
		{
			CaravanInventoryUtility.GiveThing(caravan, chip);
			return true;
		}
		catch (Exception arg)
		{
			Log.Warning($"RobCo could not give the pending platinum chip to the departing caravan: {arg}");
		}

		return ChipHasOwnerOrWasMerged(chip);
	}

	private static bool TryPlaceChip(Thing chip, Map map, IntVec3 cell)
	{
		try
		{
			if (GenPlace.TryPlaceThing(chip, cell, map, ThingPlaceMode.Near))
			{
				return true;
			}
		}
		catch (Exception arg)
		{
			Log.Warning($"RobCo could not place the pending platinum chip on {map}: {arg}");
		}

		return ChipHasOwnerOrWasMerged(chip);
	}

	private static bool ChipHasOwnerOrWasMerged(Thing chip)
	{
		if (!chip.Destroyed && !chip.Spawned)
		{
			return chip.ParentHolder != null;
		}

		return true;
	}

	private void QueueVaultIfNeeded()
	{
		if (succeeded && rewardDelivered && !vaultQueued && Branch != null)
		{
			RobCoQuestGameComponent robCoQuestGameComponent = Current.Game?.GetComponent<RobCoQuestGameComponent>();
			if (robCoQuestGameComponent != null)
			{
				robCoQuestGameComponent.QueueVaultSite(Branch);
				vaultQueued = true;
			}
		}
	}

	private void FailCourier()
	{
		if (!failed && !succeeded)
		{
			rewardPending = false;
			fallbackPending = false;
			failed = true;
			RobCoQuestUtility.SendLetter("RobCoQuestCourierEscapedLabel".Translate().Resolve(), "RobCoQuestCourierEscapedText".Translate().Resolve(), LetterDefOf.NegativeEvent, new LookTargets(this));
		}
	}
}
