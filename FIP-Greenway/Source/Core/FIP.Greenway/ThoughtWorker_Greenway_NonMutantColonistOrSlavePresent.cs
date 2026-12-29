using RimWorld;

namespace FIP.Greenway;

public class ThoughtWorker_Greenway_NonMutantColonistOrSlavePresent : ThoughtWorker_MutantPolicyBase
{
	protected override ThoughtState CurrentStateForPlayerColony()
	{
		return MutantPolicyUtility.HasNonMutantColonistOrSlave();
	}
}
