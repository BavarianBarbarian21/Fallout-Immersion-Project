using Verse;

namespace FIP.WestTek;

public sealed class Recipe_AdministerUnrefinedFEVDosage : Recipe_AdministerFEVBase
{
	protected override bool AllowsColonists => false;
	protected override bool AllowsPrisoners => true;
	protected override bool AllowsSlaves => true;

	protected override FEVMutationOutcome RollOutcome()
	{
		return (FEVMutationOutcome)Rand.RangeInclusive(0, 2);
	}
}
