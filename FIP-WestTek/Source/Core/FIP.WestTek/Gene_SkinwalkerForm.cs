using Verse;

namespace FIP.WestTek;

public sealed class Gene_SkinwalkerForm : Gene
{
	public override void PostAdd()
	{
		base.PostAdd();
		pawn.genes.GetGene(WestTekDefOf.WestTek_Gene_SLanterFeatures)?.OverrideBy(this);
	}

	public override void PostRemove()
	{
		base.PostRemove();
		pawn.genes.GetGene(WestTekDefOf.WestTek_Gene_SLanterFeatures)?.OverrideBy(null);
	}
}
