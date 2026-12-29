using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class Gene_WestTekSaplingGrowth : Gene
{
	private Dictionary<string, int> trackedMissingParts = new Dictionary<string, int>();
	public override void Tick()
	{
		base.Tick();
		if (Active && pawn.IsHashIntervalTick(250))
		{
			UpdateMissingPartTimers(250);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref trackedMissingParts, "trackedMissingParts", LookMode.Value, LookMode.Value);
		if (trackedMissingParts == null)
		{
			trackedMissingParts = new Dictionary<string, int>();
		}
	}

	private void UpdateMissingPartTimers(int tickDelta)
	{
		if (pawn?.health?.hediffSet?.hediffs == null)
		{
			trackedMissingParts.Clear();
			return;
		}

		List<Hediff_MissingPart> list = (
			from hediff in pawn.health.hediffSet.hediffs.OfType<Hediff_MissingPart>()
			where hediff.Part?.def != null
			where WestTekFloraMutationUtility.GetRegrowthOptionsForPart(hediff.Part.def).Count > 0
			select hediff).ToList();
		HashSet<string> currentKeys = list.Select((Hediff_MissingPart hediff) => BodyPartKey(hediff.Part)).ToHashSet();
		foreach (string item in trackedMissingParts.Keys.Where((string item) => !currentKeys.Contains(item)).ToList())
		{
			trackedMissingParts.Remove(item);
		}

		foreach (Hediff_MissingPart item2 in list)
		{
			string key = BodyPartKey(item2.Part);
			trackedMissingParts.TryGetValue(key, out var value);
			value += tickDelta;
			if (value < 420000)
			{
				trackedMissingParts[key] = value;
			}
			else if (WestTekFloraMutationUtility.TryRegrowSymbiotePart(pawn, item2.Part))
			{
				trackedMissingParts.Remove(key);
				Messages.Message(pawn.LabelShortCap + "'s sapling growth replaces a missing " + item2.Part.Label + ".", pawn, MessageTypeDefOf.PositiveEvent);
			}
			else
			{
				trackedMissingParts[key] = value;
			}
		}
	}

	private static string BodyPartKey(BodyPartRecord part)
	{
		List<int> list = new List<int>();
		BodyPartRecord bodyPartRecord = part;
		while (bodyPartRecord != null)
		{
			BodyPartRecord parent = bodyPartRecord.parent;
			list.Add((parent?.parts?.IndexOf(bodyPartRecord)).GetValueOrDefault());
			bodyPartRecord = parent;
		}

		list.Reverse();
		return string.Join(".", list);
	}
}
