using Verse;

namespace FIP.RobCo;

public class CompDelayedDeathStrike : ThingComp
{
	public CompProperties_DelayedDeathStrike Props => (CompProperties_DelayedDeathStrike)props;

	public override void PostDestroy(DestroyMode mode, Map previousMap)
	{
		IntVec3 positionHeld = parent.PositionHeld;
		base.PostDestroy(mode, previousMap);
		if (mode == DestroyMode.KillFinalize && previousMap != null && positionHeld.IsValid)
		{
			RobCoDelayedDeathStrikeManager robCoDelayedDeathStrikeManager = previousMap.GetComponent<RobCoDelayedDeathStrikeManager>();
			if (robCoDelayedDeathStrikeManager == null)
			{
				robCoDelayedDeathStrikeManager = new RobCoDelayedDeathStrikeManager(previousMap);
				previousMap.components.Add(robCoDelayedDeathStrikeManager);
			}

			robCoDelayedDeathStrikeManager.QueueStrike(positionHeld, Props.delayTicks, Props.projectileDef, Props.orbitalStrikeDef);
		}
	}
}
