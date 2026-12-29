using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class RecipeWorker_MakeFloater : RecipeWorker
{
	public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
	{
		base.Notify_IterationCompleted(billDoer, ingredients);
		Map map = billDoer?.MapHeld;
		if (map == null)
		{
			return;
		}

		IntVec3 loc = CellFinder.RandomClosewalkCellNear(billDoer.PositionHeld, map, 2);
		Pawn pawn = PawnGenerator.GeneratePawn(WestTekDefOf.WestTek_Floater, Faction.OfPlayer);
		GenSpawn.Spawn(pawn, loc, map);
		if (pawn.training != null)
		{
			foreach (TrainableDef item in DefDatabase<TrainableDef>.AllDefsListForReading)
			{
				if (pawn.training.CanAssignToTrain(item).Accepted)
				{
					pawn.training.Train(item, null, complete: true);
				}
			}
		}

		Messages.Message("A tame floater lurches out of the culture vat and recognizes the colony as its home.", pawn, MessageTypeDefOf.PositiveEvent);
	}
}
