using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FIP.RobCo;

public class CompPawnNuzzler : ThingComp
{
	private int nextNuzzleTick = -1;
	public CompProperties_PawnNuzzler Props => (CompProperties_PawnNuzzler)props;

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		if (nextNuzzleTick < 0)
		{
			ScheduleNextNuzzleTick();
		}
	}

	public override void CompTick()
	{
		ThingWithComps thingWithComps = parent;
		if (thingWithComps is Pawn nuzzler && thingWithComps.Spawned && thingWithComps.Map != null && Find.TickManager.TicksGame >= nextNuzzleTick)
		{
			ScheduleNextNuzzleTick();
			TryStartNuzzleJob(nuzzler);
		}
	}

	private void TryStartNuzzleJob(Pawn nuzzler)
	{
		if (nuzzler.Faction != Faction.OfPlayer || nuzzler.Dead || nuzzler.Downed || nuzzler.InMentalState || !nuzzler.Awake() || nuzzler.Drafted || (nuzzler.jobs?.curDriver != null && !nuzzler.CurJobDef.casualInterruptible))
		{
			return;
		}

		Pawn pawn = FindTargetPawn(nuzzler);
		if (pawn != null)
		{
			JobDef namedSilentFail = DefDatabase<JobDef>.GetNamedSilentFail("Nuzzle");
			if (namedSilentFail != null)
			{
				Job job = JobMaker.MakeJob(namedSilentFail, pawn);
				nuzzler.jobs.TryTakeOrderedJob(job, JobTag.Misc);
			}
		}
	}

	private Pawn FindTargetPawn(Pawn nuzzler)
	{
		List<Pawn> list = new List<Pawn>();
		IReadOnlyList<Pawn> freeColonistsSpawned = nuzzler.Map.mapPawns.FreeColonistsSpawned;
		for (int i = 0; i < freeColonistsSpawned.Count; i++)
		{
			Pawn pawn = freeColonistsSpawned[i];
			if (pawn != nuzzler && !pawn.Dead && !pawn.Downed && pawn.RaceProps.Humanlike && !((float)pawn.Position.DistanceToSquared(nuzzler.Position) > Props.radius * Props.radius) && nuzzler.CanReach(pawn, PathEndMode.Touch, Danger.Deadly) && nuzzler.CanReserve(pawn))
			{
				list.Add(pawn);
			}
		}

		if (list.Count != 0)
		{
			return list.RandomElement();
		}

		return null;
	}

	private void ScheduleNextNuzzleTick()
	{
		int num = (int)(((Props.nuzzleMtbHours > 0f) ? Props.nuzzleMtbHours : ((parent as Pawn)?.RaceProps?.nuzzleMtbHours ?? 12f)) * 2500f);
		int minInclusive = num / 2;
		int maxInclusive = num + num / 2;
		nextNuzzleTick = Find.TickManager.TicksGame + Rand.RangeInclusive(minInclusive, maxInclusive);
	}
}
