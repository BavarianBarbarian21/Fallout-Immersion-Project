using RimWorld;

namespace FIP.Greenway;

public class ThoughtWorker_Greenway_MutantSlaveStatus : ThoughtWorker_MutantPolicyBase
{
	protected override ThoughtState CurrentStateForPlayerColony()
	{
		if (!MutantPolicyUtility.HasMutantSlave())
		{
			return ThoughtState.ActiveAtStage(1);
		}
		return ThoughtState.ActiveAtStage(0);
	}
}
