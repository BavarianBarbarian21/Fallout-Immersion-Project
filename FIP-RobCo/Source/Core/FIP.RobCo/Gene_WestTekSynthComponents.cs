using Verse;

namespace FIP.RobCo;

public sealed class Gene_WestTekSynthComponents : Gene
{
	private const float DailyGeneLossChance = 0.02f;
	public override void Tick()
	{
		base.Tick();
		if (pawn != null && pawn.IsHashIntervalTick(60000) && Rand.Chance(0.02f))
		{
			WestTekSynthGeneUtility.ResolveSynthComponentsDailyDecay(pawn, this);
		}
	}
}
