using Verse;

namespace FIP.RobCo;

public sealed class RobCoModSettings : ModSettings
{
	public bool onlyImmersiveMechanoids = true;
	public override void ExposeData()
	{
		Scribe_Values.Look(ref onlyImmersiveMechanoids, "onlyImmersiveMechanoids", defaultValue: true);
	}
}
