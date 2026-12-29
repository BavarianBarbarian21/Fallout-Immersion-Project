using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class SynthGameComponent : GameComponent
{
	public SynthGameComponent(Game game)
	{
	}

	public override void FinalizeInit()
	{
		foreach (Pawn item in PawnsFinder.AllMapsWorldAndTemporary_Alive)
		{
			if (SynthRules.Gen1(item))
			{
				SynthRules.CleanMech(item);
				continue;
			}

			SynthRules.Normalize(item);
			SynthRules.SyncFactory(item);
		}
	}

	public override void GameComponentTick()
	{
		if (Find.TickManager.TicksGame % 60000 != 0)
		{
			return;
		}

		foreach (Pawn item in PawnsFinder.AllMapsWorldAndTemporary_Alive)
		{
			if (!item.Suspended && SynthRules.Has(item, "RobCo_Gene_SynthComponents") && Rand.Chance(0.02f))
			{
				SynthRules.GeneLossEvent(item);
			}
		}
	}
}
