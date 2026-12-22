using System;
using System.Collections.Generic;
using Verse;
using Verse.Sound;

namespace FIP.Progression.Discovery;

public static class FIPDiscoveryQueue
{
	private static readonly Queue<Action> windowQueue = new Queue<Action>();

	private static Thing thingToReselect;

	public static void StartDiscoverySequence(Thing thing)
	{
		thingToReselect = thing;
	}

	public static void Enqueue(Def def, Thing context = null)
	{
		windowQueue.Enqueue(delegate
		{
			DefsOf.FIPProgression_Discovery.PlayOneShotOnCamera();
			Find.WindowStack.Add(new Window_FIPDiscovery(def, context));
		});
	}

	public static void Clear()
	{
		windowQueue.Clear();
		thingToReselect = null;
	}

	public static void TryShowNext()
	{
		if (windowQueue.Count > 0)
		{
			windowQueue.Dequeue()();
		}
		else if (thingToReselect != null)
		{
			if (!thingToReselect.Destroyed && thingToReselect.Spawned && thingToReselect.Map == Find.CurrentMap)
			{
				Find.Selector.Select(thingToReselect);
			}
			thingToReselect = null;
		}
	}
}
