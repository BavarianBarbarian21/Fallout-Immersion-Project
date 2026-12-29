using System;
using System.Linq;
using RimWorld;
using Verse;
using Verse.Sound;

namespace FIP.RobCo;

public class CompAbilityEffect_LaunchProjectileMultiple : CompAbilityEffect
{
	private int currentCharges;
	public new CompProperties_AbilityLaunchProjectileMultiple Props => (CompProperties_AbilityLaunchProjectileMultiple)props;
	public int CurrentCharges => currentCharges;
	public override bool CanCast => !Props.usesCharges || currentCharges > 0;

	public override void Initialize(AbilityCompProperties props)
	{
		base.Initialize(props);
		currentCharges = Props.maxCharges;
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref currentCharges, "currentCharges", Props.maxCharges);
	}

	public void AddCharges(int amount)
	{
		if (Props.usesCharges)
		{
			currentCharges = Math.Min(currentCharges + amount, Props.maxCharges);
		}
	}

	public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
	{
		base.Apply(target, dest);
		if (!Props.usesCharges || currentCharges > 0)
		{
			if (Props.usesCharges)
			{
				currentCharges--;
			}

			if (Props.projectileDef != null)
			{
				LaunchProjectile(target);
			}
		}
	}

	public override bool GizmoDisabled(out string reason)
	{
		if (!Props.usesCharges || currentCharges > 0)
		{
			reason = null;
			return false;
		}

		reason = ((Props.ammoDef != null) ? "CommandReload_NoAmmo".Translate(Props.ammoDef.label) : "NoCharges".Translate());
		return true;
	}

	public override string ExtraLabelMouseAttachment(LocalTargetInfo target)
	{
		if (!Props.usesCharges || Props.maxCharges <= 1)
		{
			return null;
		}

		return $"{Props.chargeNoun.CapitalizeFirst()}: {currentCharges} / {Props.maxCharges}";
	}

	public void ReloadFromInventory(Pawn reloader = null)
	{
		if (!Props.usesCharges)
		{
			return;
		}

		Pawn pawn = reloader ?? parent.pawn;
		if (pawn?.inventory == null)
		{
			return;
		}

		int num = Props.maxCharges - currentCharges;
		if (num <= 0)
		{
			return;
		}

		if (Props.ammoDef == null)
		{
			currentCharges = Props.maxCharges;
			Props.soundReload?.PlayOneShot(new TargetInfo(parent.pawn.Position, parent.pawn.Map));
			return;
		}

		int cost = Props.ammoCountPerCharge;
		if (cost <= 0)
		{
			return;
		}

		var inventory = pawn.inventory.innerContainer;
		int charges = Math.Min(num, inventory.TotalStackCountOfDef(Props.ammoDef) / cost);
		int remaining = charges * cost;
		foreach (Thing item in inventory.Where(t => t.def == Props.ammoDef).ToList())
		{
			if (remaining == 0)
				break;
			int take = Math.Min(remaining, item.stackCount);
			inventory.Take(item, take).Destroy();
			remaining -= take;
		}

		if (charges > 0 && remaining == 0)
		{
			currentCharges += charges;
			if (Props.soundReload != null)
			{
				Props.soundReload.PlayOneShot(new TargetInfo(parent.pawn.Position, parent.pawn.Map));
			}
		}
	}

	private void LaunchProjectile(LocalTargetInfo target)
	{
		Pawn pawn = parent.pawn;
		if (Props.ticksBetweenBurstShots > 0 && Props.burstShotCount > 1)
		{
			BurstFireManager burstFireManager = pawn.Map.GetComponent<BurstFireManager>();
			if (burstFireManager == null)
			{
				burstFireManager = new BurstFireManager(pawn.Map);
				pawn.Map.components.Add(burstFireManager);
			}

			burstFireManager.QueueBurst(pawn, target, Props.projectileDef, Props.burstShotCount, Props.forcedMissRadius, Props.ticksBetweenBurstShots, parent.verb.preventFriendlyFire);
		}
		else
		{
			for (int i = 0; i < Props.burstShotCount; i++)
			{
				BurstFireManager.FireSingleProjectile(pawn, target, Props.projectileDef, Props.forcedMissRadius, parent.verb.preventFriendlyFire);
			}
		}
	}
}
