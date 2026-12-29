using RimWorld;

namespace FIP.Greenway;

public class ThoughtWorker_Greenway_MutantColonistPresent : ThoughtWorker_MutantPolicyBase
{
	protected override ThoughtState CurrentStateForPlayerColony()
	{
		return MutantPolicyUtility.HasMutantColonist();
	}
}
