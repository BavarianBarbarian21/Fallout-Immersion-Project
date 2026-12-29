using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FIP.RobCo;

public class RobCoVaultSite : Site
{
	public string branchDefName;
	public bool mapInitialized;
	public bool defensesInitialized;
	public bool objectiveInitialized;
	public int defenseGenerationFailureCount;
	public bool completed;
	public int rewardCorpseThingId = -1;
	private Corpse rewardCorpse;
	public RobCoPlatinumQuestBranchDef Branch => DefDatabase<RobCoPlatinumQuestBranchDef>.GetNamedSilentFail(branchDefName);

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref branchDefName, "branchDefName");
		Scribe_Values.Look(ref mapInitialized, "mapInitialized", defaultValue: false);
		Scribe_Values.Look(ref defensesInitialized, "defensesInitialized", defaultValue: false);
		Scribe_Values.Look(ref objectiveInitialized, "objectiveInitialized", defaultValue: false);
		Scribe_Values.Look(ref defenseGenerationFailureCount, "defenseGenerationFailureCount", 0);
		Scribe_Values.Look(ref completed, "completed", defaultValue: false);
		Scribe_Values.Look(ref rewardCorpseThingId, "rewardCorpseThingId", -1);
		Scribe_References.Look(ref rewardCorpse, "rewardCorpse");
	}

	protected override void Tick()
	{
		base.Tick();
		if (!mapInitialized && base.HasMap && Find.TickManager.TicksGame % 250 == 0)
		{
			EnsureMapInitialized(base.Map);
		}

		if (base.HasMap && mapInitialized && Find.TickManager.TicksGame % 250 == 0)
		{
			ResolveRewardCorpse(base.Map);
			if (rewardCorpse != null && !rewardCorpse.Destroyed)
			{
				Current.Game.GetComponent<RobCoQuestGameComponent>()?.RegisterProtectedQuestCorpse(rewardCorpse);
			}

			TryMarkCompleted(base.Map);
		}
	}

	public override void Notify_MyMapAboutToBeRemoved()
	{
		TryMarkCompleted(base.Map);
		base.Notify_MyMapAboutToBeRemoved();
	}

	public override void Notify_MyMapRemoved(Map map)
	{
		base.Notify_MyMapRemoved(map);
		RobCoQuestUtility.DestroyWorldObject(this);
	}

	public void EnsureMapInitialized(Map map)
	{
		if (mapInitialized || Branch == null || map == null)
		{
			return;
		}

		if (!defensesInitialized)
		{
			float stage2ThreatPoints = Branch.stage2ThreatPoints;
			float num = map.mapPawns.AllPawnsSpawned.Where((Pawn pawn2) => !pawn2.Dead && pawn2.Faction == Faction.OfMechanoids).Sum((Pawn pawn2) => Math.Max(1f, pawn2.kindDef?.combatPower ?? 0f));
			int num2 = 0;
			while (num < stage2ThreatPoints && num2 < 256)
			{
				num2++;
				Pawn pawn = null;
				try
				{
					pawn = PawnGenerator.GeneratePawn(Branch.stage2EnemyPawnKind, Faction.OfMechanoids);
					IntVec3 loc = CellFinder.RandomClosewalkCellNear(map.Center, map, 45);
					GenSpawn.Spawn(pawn, loc, map);
					num += Math.Max(1f, pawn.kindDef?.combatPower ?? 0f);
				}
				catch (Exception arg)
				{
					defenseGenerationFailureCount++;
					Log.ErrorOnce($"RobCo vault enemy generation failed for {Branch.defName}; it will retry: {arg}", Gen.HashCombineInt(ID, 18042027));
					if (pawn != null && !pawn.Destroyed)
					{
						pawn.Discard(silentlyRemoveReferences: true);
					}

					break;
				}
			}

			defensesInitialized = num >= stage2ThreatPoints || num2 >= 256;
			if (!defensesInitialized && defenseGenerationFailureCount >= 3)
			{
				Log.WarningOnce("RobCo vault defense generation failed repeatedly for " + Branch.defName + "; continuing with the defenders that were created.", Gen.HashCombineInt(ID, 18042028));
				defensesInitialized = true;
			}
		}

		if (!objectiveInitialized && TryGenerateRecoveryCorpse(map, null, out var generatedCorpse))
		{
			rewardCorpse = generatedCorpse;
			rewardCorpseThingId = rewardCorpse.thingIDNumber;
			objectiveInitialized = true;
		}

		mapInitialized = defensesInitialized && objectiveInitialized;
	}

	private bool TryGenerateRecoveryCorpse(Map map, IntVec3? preferredCell, out Corpse generatedCorpse)
	{
		generatedCorpse = null;
		Pawn pawn = null;
		Corpse corpse = null;
		try
		{
			Faction faction = (Branch.stage2CorpsePawnKind.RaceProps.IsMechanoid ? Faction.OfMechanoids : null);
			pawn = PawnGenerator.GeneratePawn(Branch.stage2CorpsePawnKind, faction);
			pawn.Kill(null, null);
			corpse = pawn.Corpse;
			if (corpse == null)
			{
				Log.ErrorOnce("RobCo vault could not create a corpse for " + Branch.stage2CorpsePawnKind.defName + "; it will retry.", Gen.HashCombineInt(ID, 18042029));
				if (!pawn.Destroyed)
				{
					pawn.Discard(silentlyRemoveReferences: true);
				}

				return false;
			}

			PrepareRecoveryCorpse(corpse);
			IntVec3 loc = ((preferredCell.HasValue && preferredCell.Value.InBounds(map)) ? preferredCell.Value : map.Center);
			GenSpawn.Spawn(corpse, loc, map);
			generatedCorpse = corpse;
			return true;
		}
		catch (Exception arg)
		{
			Log.ErrorOnce($"RobCo vault recovery-target generation failed for {Branch.defName}: {arg}", Gen.HashCombineInt(ID, 18042026));
			if (corpse == null)
			{
				corpse = pawn?.Corpse;
			}

			if (corpse != null && corpse.Spawned && corpse.MapHeld == map)
			{
				PrepareRecoveryCorpse(corpse);
				generatedCorpse = corpse;
				return true;
			}

			if (corpse != null && !corpse.Destroyed && !corpse.Spawned)
			{
				corpse.Discard(silentlyRemoveReferences: true);
			}
			else if (pawn != null && !pawn.Destroyed && pawn.Corpse == null)
			{
				pawn.Discard(silentlyRemoveReferences: true);
			}

			return false;
		}
	}

	private void ResolveRewardCorpse(Map map)
	{
		if (map == null)
		{
			return;
		}

		if (rewardCorpse != null)
		{
			PrepareRecoveryCorpse(rewardCorpse);
			return;
		}

		IEnumerable<Corpse> source = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse).OfType<Corpse>();
		if (rewardCorpseThingId >= 0)
		{
			rewardCorpse = source.FirstOrDefault((Corpse corpse) => corpse.thingIDNumber == rewardCorpseThingId);
		}

		if (rewardCorpse != null)
		{
			rewardCorpseThingId = rewardCorpse.thingIDNumber;
			objectiveInitialized = true;
			mapInitialized = defensesInitialized;
			PrepareRecoveryCorpse(rewardCorpse);
		}
		else if (objectiveInitialized || rewardCorpseThingId >= 0)
		{
			rewardCorpseThingId = -1;
			objectiveInitialized = false;
			mapInitialized = false;
		}
	}

	private static void PrepareRecoveryCorpse(Corpse corpse)
	{
		Current.Game.GetComponent<RobCoQuestGameComponent>()?.RegisterProtectedQuestCorpse(corpse);
	}

	private void TryMarkCompleted(Map map)
	{
		if (!completed && map != null && mapInitialized)
		{
			ResolveRewardCorpse(map);
			if (rewardCorpse != null && !rewardCorpse.Destroyed)
			{
				Current.Game.GetComponent<RobCoQuestGameComponent>()?.RegisterProtectedQuestCorpse(rewardCorpse);
			}

			bool num = map.mapPawns.AllPawnsSpawned.Any((Pawn pawn) => !pawn.Dead && pawn.Faction != null && pawn.Faction.HostileTo(Faction.OfPlayer));
			bool flag = rewardCorpse != null && !rewardCorpse.Destroyed && rewardCorpse.MapHeld != map;
			if (!num && flag)
			{
				completed = true;
				RobCoQuestUtility.SendLetter("RobCoQuestVaultClearedLabel".Translate().Resolve(), "RobCoQuestVaultClearedText".Translate().Resolve(), LetterDefOf.PositiveEvent);
			}
		}
	}

	public override bool ShouldRemoveMapNow(out bool alsoRemoveWorldObject)
	{
		ResolveRewardCorpse(base.Map);
		if (rewardCorpse != null && !rewardCorpse.Destroyed && rewardCorpse.MapHeld == base.Map)
		{
			alsoRemoveWorldObject = false;
			return false;
		}

		return base.ShouldRemoveMapNow(out alsoRemoveWorldObject);
	}
}
