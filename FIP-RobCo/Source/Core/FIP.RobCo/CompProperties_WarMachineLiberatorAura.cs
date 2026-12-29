namespace FIP.RobCo;

public class CompProperties_WarMachineLiberatorAura : CompProperties_NonHostilePawnAura
{
	public CompProperties_WarMachineLiberatorAura()
	{
		compClass = typeof(CompWarMachineLiberatorAura);
		targetThingDefName = "RobCo_Liberator";
		toolUserOnly = false;
		sameFactionOnly = true;
	}
}
