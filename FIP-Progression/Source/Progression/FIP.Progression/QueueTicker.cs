using Verse;

namespace FIP.Progression;

public class QueueTicker : GameComponent
{
	private static bool startNextPending;
	private int syncCounter;
	public QueueTicker(Game game)
	{
	}

	public static void RequestStartNext()
	{
		startNextPending = true;
	}

	public override void GameComponentTick()
	{
		if (++syncCounter >= 60)
		{
			syncCounter = 0;
			ResearchQueueGroups.Sync();
		}

		if (!startNextPending)
		{
			return;
		}

		startNextPending = false;
		if (Current.ProgramState == ProgramState.Playing && Find.ResearchManager != null && ResearchQueue.Count != 0)
		{
			if (Prefs.DevMode)
			{
				Log.Message("[FIP-Progression] deferred StartNext running, currentProj=" + (Find.ResearchManager.currentProj?.defName ?? "null"));
			}

			ResearchQueue.StartNext();
		}
	}
}
