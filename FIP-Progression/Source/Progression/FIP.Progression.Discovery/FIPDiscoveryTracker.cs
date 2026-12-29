using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.Progression.Discovery;

[HotSwappable]
public static class FIPDiscoveryTracker
{
	private static HashSet<string> discoveredThingDefNames = new HashSet<string>();
	private static HashSet<string> discoveredXenotypeDefNames = new HashSet<string>();
	private static HashSet<string> discoveredCustomXenotypes = new HashSet<string>();
	private static HashSet<string> discoveredFactionDefNames = new HashSet<string>();
	private static int snoozeUntilTick;
	public static bool IsSnoozed
	{
		get
		{
			if (Current.ProgramState == ProgramState.Playing)
			{
				return Find.TickManager.TicksGame < snoozeUntilTick;
			}

			return false;
		}
	}

	public static bool IsMuted()
	{
		if (Current.ProgramState != ProgramState.Playing)
		{
			return false;
		}

		if (IsSnoozed)
		{
			return true;
		}

		int discoveryMuteDays = FIPProgressionMod.settings.discoveryMuteDays;
		if (discoveryMuteDays > 0)
		{
			return Find.TickManager.TicksGame < discoveryMuteDays * 60000;
		}

		return false;
	}

	public static void Snooze(int ticks)
	{
		snoozeUntilTick = Find.TickManager.TicksGame + ticks;
	}

	public static void CancelSnooze()
	{
		snoozeUntilTick = 0;
	}

	public static bool TryDiscover(Thing thing, bool selectAfter = false)
	{
		if (!FIPProgressionMod.settings.discoveryEnabled || thing == null)
		{
			return false;
		}

		bool flag = false;
		Thing discoveryThing = GetDiscoveryThing(thing);
		if (discoveryThing != null && !IsDiscovered(discoveryThing) && !ShouldExcludeThing(discoveryThing))
		{
			Def def = discoveryThing.def;
			if (discoveryThing is Pawn pawn && pawn.genes?.Xenotype != null)
			{
				def = pawn.genes.Xenotype;
			}

			MarkDiscovered(discoveryThing);
			if (!IsMuted())
			{
				FIPDiscoveryQueue.Enqueue(def, discoveryThing);
				flag = true;
			}
		}

		Faction faction = discoveryThing?.Faction;
		if (faction?.def != null && !faction.IsPlayer && !IsFactionDiscovered(faction.def))
		{
			MarkFactionDiscovered(faction.def);
			if (!faction.def.factionIconPath.NullOrEmpty() && !IsMuted())
			{
				FIPDiscoveryQueue.Enqueue(faction.def, discoveryThing);
				flag = true;
			}
		}

		if (flag && selectAfter)
		{
			FIPDiscoveryQueue.StartDiscoverySequence(thing);
		}

		return flag;
	}

	public static void MarkStartingThingsDiscovered(List<Thing> startingThings)
	{
		if (!FIPProgressionMod.settings.discoveryExcludeStartingScenario || startingThings == null)
		{
			return;
		}

		if (Find.GameInitData?.startingAndOptionalPawns != null)
		{
			foreach (Pawn startingAndOptionalPawn in Find.GameInitData.startingAndOptionalPawns)
			{
				if (!startingThings.Contains(startingAndOptionalPawn))
				{
					startingThings.Add(startingAndOptionalPawn);
				}
			}
		}

		foreach (Thing startingThing in startingThings)
		{
			if (!(startingThing is Pawn pawn) || ((!pawn.RaceProps.Animal || FIPProgressionMod.settings.discoveryExcludeStartingAnimals) && (!pawn.RaceProps.Humanlike || FIPProgressionMod.settings.discoveryExcludeStartingXenotypes)))
			{
				MarkDiscovered(GetDiscoveryThing(startingThing));
			}
		}
	}

	public static void DiscoverHarvestedThing(Thing harvested)
	{
		if (harvested != null && TryDiscover(harvested))
		{
			FIPDiscoveryQueue.TryShowNext();
		}
	}

	public static void DiscoverCraftedProduct(Thing product)
	{
		Thing thing = ((product is MinifiedThing minifiedThing) ? minifiedThing.InnerThing : product);
		if (thing != null && TryDiscover(thing))
		{
			FIPDiscoveryQueue.TryShowNext();
		}
	}

	public static void DiscoverBoughtItems(Tradeable tradeable)
	{
		if (tradeable == null || tradeable.ActionToDo != TradeAction.PlayerBuys)
		{
			return;
		}

		bool flag = false;
		foreach (Thing item in tradeable.thingsTrader)
		{
			Thing thing = ((item is MinifiedThing minifiedThing) ? minifiedThing.InnerThing : item);
			if (thing != null && TryDiscover(thing))
			{
				flag = true;
			}
		}

		if (flag)
		{
			FIPDiscoveryQueue.TryShowNext();
		}
	}

	public static void ExposeData()
	{
		Scribe_Collections.Look(ref discoveredThingDefNames, "FIPProgression_DiscoveredThingDefNames", LookMode.Value);
		Scribe_Collections.Look(ref discoveredXenotypeDefNames, "FIPProgression_DiscoveredXenotypeDefNames", LookMode.Value);
		Scribe_Collections.Look(ref discoveredCustomXenotypes, "FIPProgression_DiscoveredCustomXenotypes", LookMode.Value);
		Scribe_Collections.Look(ref discoveredFactionDefNames, "FIPProgression_DiscoveredFactionDefNames", LookMode.Value);
		Scribe_Values.Look(ref snoozeUntilTick, "FIPProgression_DiscoverySnoozeUntilTick", 0);
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			HashSet<string> valueHashSet = null;
			HashSet<string> valueHashSet2 = null;
			HashSet<string> valueHashSet3 = null;
			HashSet<string> valueHashSet4 = null;
			Scribe_Collections.Look(ref valueHashSet, "discoveredThingDefNames", LookMode.Value);
			Scribe_Collections.Look(ref valueHashSet2, "discoveredXenotypeDefNames", LookMode.Value);
			Scribe_Collections.Look(ref valueHashSet3, "discoveredCustomXenotypes", LookMode.Value);
			Scribe_Collections.Look(ref valueHashSet4, "discoveredFactionDefNames", LookMode.Value);
			EnsureNotNull();
			if (valueHashSet != null)
			{
				discoveredThingDefNames.UnionWith(valueHashSet);
			}

			if (valueHashSet2 != null)
			{
				discoveredXenotypeDefNames.UnionWith(valueHashSet2);
			}

			if (valueHashSet3 != null)
			{
				discoveredCustomXenotypes.UnionWith(valueHashSet3);
			}

			if (valueHashSet4 != null)
			{
				discoveredFactionDefNames.UnionWith(valueHashSet4);
			}
		}

		EnsureNotNull();
	}

	public static void Reset()
	{
		EnsureNotNull();
		discoveredThingDefNames.Clear();
		discoveredXenotypeDefNames.Clear();
		discoveredCustomXenotypes.Clear();
		discoveredFactionDefNames.Clear();
		snoozeUntilTick = 0;
		FIPDiscoveryQueue.Clear();
	}

	private static Thing GetDiscoveryThing(Thing thing)
	{
		if (!(thing is Corpse { InnerPawn: not null } corpse))
		{
			return thing;
		}

		return corpse.InnerPawn;
	}

	private static bool ShouldExcludeThing(Thing thing)
	{
		if (thing == null || thing is Blueprint || thing is Frame || thing is MinifiedThing)
		{
			return true;
		}

		if (thing is Pawn)
		{
			return !FIPProgressionMod.settings.discoveryForPawns;
		}

		return !FIPProgressionMod.settings.discoveryForThings;
	}

	private static bool IsDiscovered(Thing thing)
	{
		EnsureNotNull();
		if (thing is Pawn pawn && pawn.RaceProps.Humanlike)
		{
			if (pawn.genes == null)
			{
				return true;
			}

			if (pawn.genes.Xenotype != null)
			{
				return discoveredXenotypeDefNames.Contains(pawn.genes.Xenotype.defName);
			}

			if (!pawn.genes.xenotypeName.NullOrEmpty())
			{
				return discoveredCustomXenotypes.Contains(pawn.genes.xenotypeName);
			}

			return true;
		}

		return discoveredThingDefNames.Contains(thing.def.defName);
	}

	private static void MarkDiscovered(Thing thing)
	{
		if (thing == null)
		{
			return;
		}

		EnsureNotNull();
		if (thing is Pawn pawn && pawn.RaceProps.Humanlike)
		{
			if (pawn.genes?.Xenotype != null)
			{
				discoveredXenotypeDefNames.Add(pawn.genes.Xenotype.defName);
				return;
			}

			Pawn_GeneTracker genes = pawn.genes;
			if (genes != null && !genes.xenotypeName.NullOrEmpty())
			{
				discoveredCustomXenotypes.Add(pawn.genes.xenotypeName);
			}
		}
		else
		{
			discoveredThingDefNames.Add(thing.def.defName);
		}
	}

	private static bool IsFactionDiscovered(FactionDef factionDef)
	{
		EnsureNotNull();
		return discoveredFactionDefNames.Contains(factionDef.defName);
	}

	private static void MarkFactionDiscovered(FactionDef factionDef)
	{
		EnsureNotNull();
		discoveredFactionDefNames.Add(factionDef.defName);
	}

	private static void EnsureNotNull()
	{
		if (discoveredThingDefNames == null)
		{
			discoveredThingDefNames = new HashSet<string>();
		}

		if (discoveredXenotypeDefNames == null)
		{
			discoveredXenotypeDefNames = new HashSet<string>();
		}

		if (discoveredCustomXenotypes == null)
		{
			discoveredCustomXenotypes = new HashSet<string>();
		}

		if (discoveredFactionDefNames == null)
		{
			discoveredFactionDefNames = new HashSet<string>();
		}
	}
}
