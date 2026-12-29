using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using RimWorld;
using Verse;
using Verse.AI;

namespace FIP.RobCo;

public class CompAbilityReloadable : ThingComp
{
	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		if (!(parent is Pawn mech) || !mech.Faction.IsPlayerSafe())
			yield break;
		var ability = GetReloadableAbility(mech);
		if (ability?.Props.ammoDef == null)
			yield break;
		var command = new Command_Target
		{
			defaultLabel = "RobCo_Reload".Translate(),
			defaultDesc = "RobCo_ReloadMechAbility".Translate(mech.LabelShort, ability.Props.ammoDef.label),
			icon = ContentFinder<Texture2D>.Get("FIP-RobCo/Misc/RobCo_Reload"),
			targetingParams = TargetingParameters.ForColonist(),
			action = target =>
			{
				var option = CompFloatMenuOptions(target.Pawn).LastOrDefault();
				if (option?.action != null)
					option.action();
				else if (option != null)
					Messages.Message(option.Label, MessageTypeDefOf.RejectInput, false);
			}
		};
		if (ability.CurrentCharges >= ability.Props.maxCharges)
			command.Disable("RobCo_FullyLoaded".Translate());
		yield return command;
	}

	public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
	{
		ThingWithComps thingWithComps = parent;
		Pawn mech = thingWithComps as Pawn;
		if (mech == null || !mech.Faction.IsPlayerSafe())
		{
			yield break;
		}

		CompAbilityEffect_LaunchProjectileMultiple reloadableAbility = GetReloadableAbility(mech);
		if (reloadableAbility == null || reloadableAbility.Props.ammoDef == null || reloadableAbility.CurrentCharges >= reloadableAbility.Props.maxCharges)
		{
			yield break;
		}

		if (!selPawn.CanReach(mech, PathEndMode.Touch, Danger.Deadly))
		{
			yield return new FloatMenuOption("CannotReload".Translate() + ": " + "NoPath".Translate(), null);
			yield break;
		}

		int num = selPawn.inventory?.innerContainer.TotalStackCountOfDef(reloadableAbility.Props.ammoDef) ?? 0;
		int ammoNeeded = (reloadableAbility.Props.maxCharges - reloadableAbility.CurrentCharges) * reloadableAbility.Props.ammoCountPerCharge;
		if (num < reloadableAbility.Props.ammoCountPerCharge && GenClosest.ClosestThingReachable(selPawn.Position, selPawn.Map, ThingRequest.ForDef(reloadableAbility.Props.ammoDef), PathEndMode.ClosestTouch, TraverseParms.For(selPawn), 9999f, (Thing t) => !t.IsForbidden(selPawn) && selPawn.CanReserve(t)) == null)
		{
			yield return new FloatMenuOption("CannotReload".Translate() + ": " + "CommandReload_NoAmmo".Translate(reloadableAbility.Props.ammoDef.label), null);
			yield break;
		}

		string label = "RobCo_ReloadMechAbility".Translate(mech.LabelShort, reloadableAbility.Props.ammoDef.label);
		yield return FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(label, delegate
		{
			Job job = JobMaker.MakeJob(JobDefOf_FIPRobCo.RobCo_ReloadMechAbility, mech);
			job.count = ammoNeeded;
			selPawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
		}), selPawn, mech);
	}

	public override string CompInspectStringExtra()
	{
		if (!(parent is Pawn mech))
		{
			return null;
		}

		CompAbilityEffect_LaunchProjectileMultiple reloadableAbility = GetReloadableAbility(mech);
		if (reloadableAbility == null || reloadableAbility.Props.maxCharges <= 0)
		{
			return null;
		}

		return $"{reloadableAbility.Props.chargeNoun.CapitalizeFirst()}: {reloadableAbility.CurrentCharges} / {reloadableAbility.Props.maxCharges}";
	}

	private static CompAbilityEffect_LaunchProjectileMultiple GetReloadableAbility(Pawn mech)
	{
		if (mech.abilities?.abilities == null)
		{
			return null;
		}

		foreach (Ability ability in mech.abilities.abilities)
		{
			CompAbilityEffect_LaunchProjectileMultiple compAbilityEffect_LaunchProjectileMultiple = ability.CompOfType<CompAbilityEffect_LaunchProjectileMultiple>();
			if (compAbilityEffect_LaunchProjectileMultiple != null && compAbilityEffect_LaunchProjectileMultiple.Props.ammoDef != null)
			{
				return compAbilityEffect_LaunchProjectileMultiple;
			}
		}

		return null;
	}
}
