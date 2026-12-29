using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.RobCo;

public class RobCoDelayedDeathStrikeManager : MapComponent
{
	private sealed class PendingStrike : IExposable
	{
		public IntVec3 cell = IntVec3.Invalid;
		public int triggerTick = -1;
		public ThingDef projectileDef;
		public ThingDef orbitalStrikeDef;
		public void ExposeData()
		{
			Scribe_Values.Look(ref cell, "cell", IntVec3.Invalid);
			Scribe_Values.Look(ref triggerTick, "triggerTick", -1);
			Scribe_Defs.Look(ref projectileDef, "projectileDef");
			Scribe_Defs.Look(ref orbitalStrikeDef, "orbitalStrikeDef");
		}
	}

	private List<PendingStrike> pendingStrikes = new List<PendingStrike>();
	public RobCoDelayedDeathStrikeManager(Map map) : base(map)
	{
	}

	public void QueueStrike(IntVec3 cell, int delayTicks, ThingDef projectileDef, ThingDef orbitalStrikeDef)
	{
		pendingStrikes.Add(new PendingStrike { cell = cell, triggerTick = Find.TickManager.TicksGame + delayTicks, projectileDef = projectileDef, orbitalStrikeDef = orbitalStrikeDef });
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref pendingStrikes, "pendingStrikes", LookMode.Deep);
		if (pendingStrikes == null)
		{
			pendingStrikes = new List<PendingStrike>();
		}
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		int ticksGame = Find.TickManager.TicksGame;
		for (int num = pendingStrikes.Count - 1; num >= 0; num--)
		{
			PendingStrike pendingStrike = pendingStrikes[num];
			if (pendingStrike == null)
			{
				pendingStrikes.RemoveAt(num);
			}
			else if (ticksGame >= pendingStrike.triggerTick)
			{
				TriggerStrike(pendingStrike);
				pendingStrikes.RemoveAt(num);
			}
		}
	}

	private void TriggerStrike(PendingStrike strike)
	{
		if (strike.cell.IsValid && strike.cell.InBounds(map))
		{
			if (strike.projectileDef?.projectile != null)
			{
				TriggerProjectileExplosion(strike.cell, strike.projectileDef);
			}
			else if (strike.orbitalStrikeDef != null)
			{
				TriggerOrbitalStrike(strike.cell, strike.orbitalStrikeDef);
			}
		}
	}

	private void TriggerProjectileExplosion(IntVec3 cell, ThingDef projectileDef)
	{
		ProjectileProperties projectile = projectileDef.projectile;
		if (projectile == null)
		{
			return;
		}

		if (projectile.explosionEffect != null)
		{
			Effecter effecter = projectile.explosionEffect.Spawn();
			if (projectile.explosionEffectLifetimeTicks != 0)
			{
				base.map.effecterMaintainer.AddEffecterToMaintain(effecter, cell, projectile.explosionEffectLifetimeTicks);
			}
			else
			{
				effecter.Trigger(new TargetInfo(cell, base.map), new TargetInfo(cell, base.map));
				effecter.Cleanup();
			}
		}

		Map map = base.map;
		float explosionRadius = projectile.explosionRadius;
		DamageDef damageDef = projectile.damageDef;
		int damageAmount = projectile.GetDamageAmount(null);
		float armorPenetration = projectile.GetArmorPenetration();
		SoundDef soundExplode = projectile.soundExplode;
		ThingDef postExplosionSpawnThingDef = projectile.postExplosionSpawnThingDef ?? (projectile.explosionSpawnsSingleFilth ? null : projectile.filth);
		ThingDef postExplosionSpawnThingDefWater = projectile.postExplosionSpawnThingDefWater;
		float postExplosionSpawnChance = projectile.postExplosionSpawnChance;
		int postExplosionSpawnThingCount = projectile.postExplosionSpawnThingCount;
		GasType? postExplosionGasType = projectile.postExplosionGasType;
		ThingDef preExplosionSpawnThingDef = projectile.preExplosionSpawnThingDef;
		float preExplosionSpawnChance = projectile.preExplosionSpawnChance;
		int preExplosionSpawnThingCount = projectile.preExplosionSpawnThingCount;
		bool applyDamageToExplosionCellsNeighbors = projectile.applyDamageToExplosionCellsNeighbors;
		float explosionChanceToStartFire = projectile.explosionChanceToStartFire;
		bool explosionDamageFalloff = projectile.explosionDamageFalloff;
		float expolosionPropagationSpeed = projectile.damageDef.expolosionPropagationSpeed;
		float screenShakeFactor = projectile.screenShakeFactor;
		bool doExplosionVFX = projectile.doExplosionVFX;
		ThingDef preExplosionSpawnSingleThingDef = projectile.preExplosionSpawnSingleThingDef;
		ThingDef postExplosionSpawnSingleThingDef = projectile.postExplosionSpawnSingleThingDef;
		GenExplosion.DoExplosion(cell, map, explosionRadius, damageDef, null, damageAmount, armorPenetration, soundExplode, null, projectileDef, null, postExplosionSpawnThingDef, postExplosionSpawnChance, postExplosionSpawnThingCount, postExplosionGasType, null, 255, applyDamageToExplosionCellsNeighbors, preExplosionSpawnThingDef, preExplosionSpawnChance, preExplosionSpawnThingCount, explosionChanceToStartFire, explosionDamageFalloff, null, null, null, doExplosionVFX, expolosionPropagationSpeed, 0f, doSoundEffects: true, postExplosionSpawnThingDefWater, screenShakeFactor, null, null, postExplosionSpawnSingleThingDef, preExplosionSpawnSingleThingDef);
		if (projectile.explosionSpawnsSingleFilth && projectile.filth != null && projectile.filthCount.TrueMax > 0 && Rand.Chance(projectile.filthChance) && !cell.Filled(base.map))
		{
			FilthMaker.TryMakeFilth(cell, base.map, projectile.filth, projectile.filthCount.RandomInRange);
		}
	}

	private void TriggerOrbitalStrike(IntVec3 cell, ThingDef orbitalStrikeDef)
	{
		Thing thing = GenSpawn.Spawn(ThingMaker.MakeThing(orbitalStrikeDef), cell, map);
		if (thing is Bombardment bombardment)
		{
			bombardment.StartStrike();
		}
		else if (thing is PowerBeam powerBeam)
		{
			powerBeam.StartStrike();
		}
	}
}
