using System.Collections.Generic;
using Verse;

namespace FIP.RobCo;

public class BurstFireManager : MapComponent
{
	private sealed class BurstData
	{
		public Pawn caster;
		public LocalTargetInfo target;
		public ThingDef projectileDef;
		public int shotsRemaining;
		public float forcedMissRadius;
		public int ticksBetweenShots;
		public bool preventFriendlyFire;
		public int ticksUntilNextShot;
	}

	private readonly List<BurstData> activeBursts = new List<BurstData>();
	public BurstFireManager(Map map) : base(map)
	{
	}

	public void QueueBurst(Pawn caster, LocalTargetInfo target, ThingDef projectileDef, int burstShotCount, float forcedMissRadius, int ticksBetweenBurstShots, bool preventFriendlyFire)
	{
		activeBursts.Add(new BurstData { caster = caster, target = target, projectileDef = projectileDef, shotsRemaining = burstShotCount, forcedMissRadius = forcedMissRadius, ticksBetweenShots = ticksBetweenBurstShots, preventFriendlyFire = preventFriendlyFire, ticksUntilNextShot = 0 });
	}

	public override void MapComponentTick()
	{
		base.MapComponentTick();
		for (int num = activeBursts.Count - 1; num >= 0; num--)
		{
			BurstData burstData = activeBursts[num];
			if (burstData.caster == null || burstData.caster.Dead || burstData.caster.Map != map)
			{
				activeBursts.RemoveAt(num);
			}
			else
			{
				burstData.ticksUntilNextShot--;
				if (burstData.ticksUntilNextShot <= 0)
				{
					FireSingleProjectile(burstData.caster, burstData.target, burstData.projectileDef, burstData.forcedMissRadius, burstData.preventFriendlyFire);
					burstData.shotsRemaining--;
					if (burstData.shotsRemaining <= 0)
					{
						activeBursts.RemoveAt(num);
					}
					else
					{
						burstData.ticksUntilNextShot = burstData.ticksBetweenShots;
					}
				}
			}
		}
	}

	public static void FireSingleProjectile(Pawn pawn, LocalTargetInfo target, ThingDef projectileDef, float forcedMissRadius, bool preventFriendlyFire)
	{
		LocalTargetInfo usedTarget = target;
		if (forcedMissRadius > 0.5f)
		{
			IntVec3 cell = target.Cell + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(forcedMissRadius))];
			usedTarget = new LocalTargetInfo(cell);
		}

		((Projectile)GenSpawn.Spawn(projectileDef, pawn.Position, pawn.Map)).Launch(pawn, pawn.DrawPos, usedTarget, target, ProjectileHitFlags.IntendedTarget, preventFriendlyFire);
	}
}
