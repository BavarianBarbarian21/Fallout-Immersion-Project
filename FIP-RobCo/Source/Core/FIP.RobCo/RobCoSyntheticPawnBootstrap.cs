using Verse;

namespace FIP.RobCo;

[StaticConstructorOnStartup]
internal static class RobCoSyntheticPawnBootstrap
{
	static RobCoSyntheticPawnBootstrap()
	{
		LongEventHandler.ExecuteWhenFinished(SyntheticPawnUtility.ExpandBiosphereImmunities);
	}
}
