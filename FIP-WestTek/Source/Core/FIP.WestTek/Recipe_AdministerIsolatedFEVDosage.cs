namespace FIP.WestTek;

public sealed class Recipe_AdministerIsolatedFEVDosage : Recipe_AdministerFEVBase
{
	protected override bool AllowsColonists => true;
	protected override bool AllowsPrisoners => false;
	protected override bool AllowsSlaves => true;

	protected override FEVMutationOutcome RollOutcome()
	{
		return FEVMutationOutcome.SuperMutant;
	}
}
