using RimWorld;

namespace FIP.Greenway;

public class ThoughtWorker_Greenway_NonMutantSlavePresent : ThoughtWorker_MutantPolicyBase
{
	protected override ThoughtState CurrentStateForPlayerColony()
	{
		return MutantPolicyUtility.HasNonMutantSlave();
	}
}
