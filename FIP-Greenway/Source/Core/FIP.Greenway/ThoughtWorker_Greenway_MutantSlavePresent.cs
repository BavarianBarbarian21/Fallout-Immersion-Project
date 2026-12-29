using RimWorld;

namespace FIP.Greenway;

public class ThoughtWorker_Greenway_MutantSlavePresent : ThoughtWorker_MutantPolicyBase
{
	protected override ThoughtState CurrentStateForPlayerColony()
	{
		return MutantPolicyUtility.HasMutantSlave();
	}
}
