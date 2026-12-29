using RimWorld;
using Verse;

namespace FIP.RobCo;

public class CompProperties_AbilityLaunchProjectileMultiple : CompProperties_AbilityLaunchProjectile
{
	public new ThingDef projectileDef;
	public int burstShotCount = 1;
	public float forcedMissRadius = 2.9f;
	public int ticksBetweenBurstShots = 20;
	public int maxCharges = 1;
	public bool usesCharges = true;
	public ThingDef ammoDef;
	public int ammoCountPerCharge = 1;
	public SoundDef soundReload;
	public string chargeNoun = "charge";
	public CompProperties_AbilityLaunchProjectileMultiple()
	{
		compClass = typeof(CompAbilityEffect_LaunchProjectileMultiple);
	}
}
