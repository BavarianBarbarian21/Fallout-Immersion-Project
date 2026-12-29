using Verse;

namespace FIP.WestTek;

public sealed class Recipe_AdministerRefinedFEVDosage : Recipe_AdministerFEVBase
{
	protected override bool AllowsColonists => true;
	protected override bool AllowsPrisoners => true;
	protected override bool AllowsSlaves => true;

	protected override FEVMutationOutcome RollOutcome()
	{
		if (!Rand.Chance(0.5f))
		{
			return FEVMutationOutcome.SuperMutant;
		}

		return FEVMutationOutcome.Centaur;
	}
}
