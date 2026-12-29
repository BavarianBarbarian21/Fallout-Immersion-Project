using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.Sound;

namespace FIP.Progression;

public static class ResearchQueue
{
	public static List<string> DefNames => State.researchQueue ?? (State.researchQueue = new List<string>());
	public static int Count => DefNames.Count;

	public static bool Contains(ResearchProjectDef def)
	{
		if (def != null)
		{
			return DefNames.Contains(def.defName);
		}

		return false;
	}

	public static bool CanQueue(ResearchProjectDef def, out string reason)
	{
		reason = null;
		if (def == null)
		{
			return false;
		}

		if (def.IsFinished)
		{
			reason = "FIPProgression_QueueAlreadyFinished".Translate(def.LabelCap);
			return false;
		}

		if (def == Find.ResearchManager.currentProj)
		{
			reason = "FIPProgression_QueueAlreadyActive".Translate(def.LabelCap);
			return false;
		}

		if (ModsConfig.AnomalyActive && def.knowledgeCategory != null)
		{
			reason = "FIPProgression_QueueNoAnomaly".Translate();
			return false;
		}

		return true;
	}

	public static void Add(ResearchProjectDef def)
	{
		if (def != null && !Contains(def))
		{
			DefNames.Add(def.defName);
		}
	}

	public static void InsertFront(ResearchProjectDef def)
	{
		if (def != null)
		{
			DefNames.Remove(def.defName);
			DefNames.Insert(0, def.defName);
		}
	}

	public static void Remove(ResearchProjectDef def)
	{
		if (def != null)
		{
			DefNames.Remove(def.defName);
		}
	}

	public static void Prune()
	{
		ResearchManager researchManager = Current.Game?.researchManager;
		if (researchManager == null)
		{
			return;
		}

		ResearchProjectDef currentProj = researchManager.currentProj;
		for (int num = DefNames.Count - 1; num >= 0; num--)
		{
			ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(DefNames[num]);
			if (namedSilentFail == null || namedSilentFail.IsFinished || namedSilentFail == currentProj)
			{
				DefNames.RemoveAt(num);
			}
		}
	}

	public static List<ResearchProjectDef> Projects()
	{
		Prune();
		List<ResearchProjectDef> list = new List<ResearchProjectDef>(DefNames.Count);
		for (int i = 0; i < DefNames.Count; i++)
		{
			ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(DefNames[i]);
			if (namedSilentFail != null)
			{
				list.Add(namedSilentFail);
			}
		}

		return list;
	}

	public static bool StartNext()
	{
		bool devMode = Prefs.DevMode;
		if (devMode)
		{
			Log.Message("[FIP-Progression] StartNext entry: current=" + (Find.ResearchManager.currentProj?.defName ?? "null") + " queue=[" + string.Join(", ", DefNames) + "]");
		}

		Prune();
		if (devMode)
		{
			Log.Message("[FIP-Progression] StartNext after prune: queue=[" + string.Join(", ", DefNames) + "]");
		}

		for (int i = 0; i < DefNames.Count; i++)
		{
			ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(DefNames[i]);
			if (namedSilentFail == null)
			{
				if (devMode)
				{
					Log.Message("[FIP-Progression]   " + DefNames[i] + ": def not found");
				}

				continue;
			}

			if (!namedSilentFail.CanStartNow)
			{
				if (devMode)
				{
					Log.Message($"[FIP-Progression]   {namedSilentFail.defName}: CanStartNow=false (techLevel={namedSilentFail.techLevel} factionTech={Faction.OfPlayer.def.techLevel} prereqsDone={namedSilentFail.PrerequisitesCompleted} finished={namedSilentFail.IsFinished})");
				}

				continue;
			}

			if (devMode)
			{
				Log.Message("[FIP-Progression]   " + namedSilentFail.defName + ": starting");
			}

			DefNames.RemoveAt(i);
			State.queueActive = namedSilentFail.defName;
			Find.ResearchManager.SetCurrentProject(namedSilentFail);
			SoundDefOf.ResearchStart.PlayOneShotOnCamera();
			TutorSystem.Notify_Event("StartResearchProject");
			Messages.Message("FIPProgression_QueueStarted".Translate(namedSilentFail.LabelCap), MessageTypeDefOf.PositiveEvent, historical: false);
			return true;
		}

		if (devMode)
		{
			Log.Message("[FIP-Progression] StartNext: nothing startable");
		}

		return false;
	}
}
