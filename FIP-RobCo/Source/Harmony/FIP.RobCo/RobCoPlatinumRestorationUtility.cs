using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.RobCo;

internal static class RobCoPlatinumRestorationUtility
{
	private static readonly HashSet<string> UniquePrototypeMechKinds = new HashSet<string> { "RobCo_LibertyPrime", "RobCo_WarMachine", "RobCo_Pacificator", "RobCo_RoboScorpionQueen" };

	public static bool IsQuestCourserCorpse(Thing thing)
	{
		if (thing is Corpse { InnerPawn: var innerPawn } corpse && innerPawn?.kindDef?.defName == "RobCo_QuestCourser")
		{
			return corpse.InnerPawn.genes?.GenesListForReading.Exists((Gene gene) => gene.def?.defName == "RobCo_Gene_Courser") ?? false;
		}
		return false;
	}

	public static bool IsUniquePrototypeMechCorpse(Thing thing)
	{
		if (thing is Corpse { InnerPawn: { } innerPawn } corpse && innerPawn.RaceProps.IsMechanoid)
		{
			return UniquePrototypeMechKinds.Contains(corpse.InnerPawn.kindDef?.defName ?? string.Empty);
		}
		return false;
	}

	public static bool RequiresPlatinumRestoration(Thing thing)
	{
		if (!IsQuestCourserCorpse(thing))
		{
			return IsUniquePrototypeMechCorpse(thing);
		}
		return true;
	}

	public static void RejectAlternativeResurrection(Thing target)
	{
		Messages.Message(IsQuestCourserCorpse(target) ? "RobCoQuestCourserRequiresGantry".Translate() : "NotAllowed".Translate(), target, MessageTypeDefOf.RejectInput, historical: false);
	}
}
