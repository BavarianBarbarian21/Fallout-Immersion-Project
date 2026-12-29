using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FIP.RobCo;

public class JobDriver_ReloadAbilityFromMap : JobDriver
{
	private const TargetIndex AmmoInd = TargetIndex.A;
	private Thing Ammo => job.GetTarget(TargetIndex.A).Thing;
	private Ability Ability => job.ability;

	public override bool TryMakePreToilReservations(bool errorOnFailed)
	{
		if (Ammo != null)
		{
			return pawn.Reserve(Ammo, job, 1, -1, null, errorOnFailed);
		}

		return true;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrNull(TargetIndex.A);
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Thing thing = FindAmmoOnMap();
			if (thing == null)
			{
				EndJobWith(JobCondition.Incompletable);
				Messages.Message("NoAmmoFound".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
			}
			else
			{
				job.SetTarget(TargetIndex.A, thing);
				pawn.Reserve(thing, job);
			}
		};
		yield return toil;
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.A);
		Toil toil2 = new Toil();
		toil2.initAction = delegate
		{
			Thing thing = Ammo.SplitOff(Math.Min(job.count, Ammo.stackCount));
			if (!pawn.inventory.innerContainer.TryAdd(thing))
			{
				thing.Destroy();
			}

			if (Ammo.Destroyed)
			{
				pawn.Map.reservationManager.Release(Ammo, pawn, job);
			}
		};
		toil2.defaultCompleteMode = ToilCompleteMode.Instant;
		yield return toil2;
		Toil toil3 = new Toil();
		toil3.initAction = delegate
		{
			Ability?.CompOfType<CompAbilityEffect_LaunchProjectileMultiple>()?.ReloadFromInventory();
		};
		toil3.defaultCompleteMode = ToilCompleteMode.Instant;
		yield return toil3;
	}

	private Thing FindAmmoOnMap()
	{
		CompAbilityEffect_LaunchProjectileMultiple compAbilityEffect_LaunchProjectileMultiple = Ability?.CompOfType<CompAbilityEffect_LaunchProjectileMultiple>();
		if (compAbilityEffect_LaunchProjectileMultiple?.Props.ammoDef == null)
		{
			return null;
		}

		return GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(compAbilityEffect_LaunchProjectileMultiple.Props.ammoDef), PathEndMode.ClosestTouch, TraverseParms.For(pawn), 9999f, (Thing t) => !t.IsForbidden(pawn) && pawn.CanReserve(t));
	}
}
