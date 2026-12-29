using Verse;

namespace FIP.RobCo;

public class CompProperties_DelayedDeathStrike : CompProperties
{
	public int delayTicks = 180;
	public ThingDef projectileDef;
	public ThingDef orbitalStrikeDef;
	public CompProperties_DelayedDeathStrike()
	{
		compClass = typeof(CompDelayedDeathStrike);
	}
}
