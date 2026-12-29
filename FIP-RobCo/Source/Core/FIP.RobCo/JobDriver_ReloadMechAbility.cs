using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FIP.RobCo;

public class JobDriver_ReloadMechAbility : JobDriver
{
	private Pawn Mech => job.GetTarget(TargetIndex.A).Pawn;
	private Thing Ammo => job.GetTarget(TargetIndex.B).Thing;
	private CompAbilityEffect_LaunchProjectileMultiple Reloadable => Mech?.abilities?.abilities?.Find(a => a.CompOfType<CompAbilityEffect_LaunchProjectileMultiple>()?.Props.ammoDef != null)?.CompOfType<CompAbilityEffect_LaunchProjectileMultiple>();

	public override bool TryMakePreToilReservations(bool errorOnFailed) => pawn.Reserve(Mech, job, 1, -1, null, errorOnFailed);
	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDespawnedOrNull(TargetIndex.A);
		this.FailOnForbidden(TargetIndex.A);
		var select = new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Instant
		};
		var approach = Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
		select.initAction = () =>
		{
			var comp = Reloadable;
			if (comp?.Props.ammoDef == null || comp.Props.ammoCountPerCharge <= 0)
			{
				EndJobWith(JobCondition.Incompletable);
				return;
			}

			int held = pawn.inventory.innerContainer.TotalStackCountOfDef(comp.Props.ammoDef);
			int needed = (comp.Props.maxCharges - comp.CurrentCharges) * comp.Props.ammoCountPerCharge;
			Thing next = held >= needed ? null : GenClosest.ClosestThingReachable(pawn.Position, pawn.Map, ThingRequest.ForDef(comp.Props.ammoDef), PathEndMode.ClosestTouch, TraverseParms.For(pawn), 9999f, t => !t.IsForbidden(pawn) && pawn.CanReserve(t));
			job.SetTarget(TargetIndex.B, next);
			if (next != null)
				pawn.Reserve(next, job);
			else if (held < comp.Props.ammoCountPerCharge && comp.CurrentCharges < comp.Props.maxCharges)
				EndJobWith(JobCondition.Incompletable);
		};
		yield return select;
		yield return Toils_Jump.JumpIf(approach, () => Ammo == null);
		yield return Toils_Goto.GotoThing(TargetIndex.B, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.B);
		yield return new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Instant,
			initAction = () =>
			{
				var comp = Reloadable;
				var source = Ammo;
				if (comp == null || source == null)
				{
					EndJobWith(JobCondition.Incompletable);
					return;
				}

				int needed = (comp.Props.maxCharges - comp.CurrentCharges) * comp.Props.ammoCountPerCharge - pawn.inventory.innerContainer.TotalStackCountOfDef(comp.Props.ammoDef);
				if (needed <= 0)
				{
					pawn.Map.reservationManager.Release(source, pawn, job);
					return;
				}

				var taken = source.SplitOff(Math.Min(Math.Max(needed, 0), source.stackCount));
				if (!pawn.inventory.innerContainer.TryAdd(taken))
				{
					if (!taken.Destroyed)
						GenPlace.TryPlaceThing(taken, pawn.Position, pawn.Map, ThingPlaceMode.Near);
					EndJobWith(JobCondition.Incompletable);
				}

				pawn.Map.reservationManager.Release(source, pawn, job);
			}
		};
		yield return Toils_Jump.Jump(select);
		yield return approach;
		yield return new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Instant,
			initAction = () => Reloadable?.ReloadFromInventory(pawn)
		};
	}
}
