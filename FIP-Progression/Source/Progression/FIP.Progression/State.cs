using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.Progression;

[HotSwappable]
public static class State
{
	public static Dictionary<string, NodeState> nodeStates = new Dictionary<string, NodeState>();

	public static Dictionary<string, Vector2> nodePositions = new Dictionary<string, Vector2>();

	public static List<string> expandedNodeOrder = new List<string>();

	public static HashSet<string> openedNodes = new HashSet<string>();

	public static HashSet<string> anchoredNodes = new HashSet<string>();

	public static Dictionary<string, Vector2> anchorPositions = new Dictionary<string, Vector2>();

	public static Dictionary<string, float> nodeScales = new Dictionary<string, float>();

	public static HashSet<string> seededLayoutKeys = new HashSet<string>();

	public static List<string> researchQueue = new List<string>();

	public static List<string> queueGroupRoots = new List<string>();

	public static Dictionary<string, string> queueGroupOf = new Dictionary<string, string>();

	public static HashSet<string> queueGroupsCollapsed = new HashSet<string>();

	public static string queueActive;

	public static HashSet<string> snoozedNodes = new HashSet<string>();

	public static TechLevel startingScenarioTechLevel = TechLevel.Undefined;

	public static bool initialized = false;

	public static bool seededDefaultAnchors = false;

	public static bool seenNodeTutorial = false;

	public static HashSet<string> announcedNodes = new HashSet<string>();

	public static bool seenAnimalResearchTip = false;

	public static bool seenRepublicResearchTip = false;

	public static bool fullscreen = false;

	public static void Clear()
	{
		nodeStates = new Dictionary<string, NodeState>();
		nodePositions = new Dictionary<string, Vector2>();
		expandedNodeOrder = new List<string>();
		openedNodes = new HashSet<string>();
		anchoredNodes = new HashSet<string>();
		anchorPositions = new Dictionary<string, Vector2>();
		nodeScales = new Dictionary<string, float>();
		seededLayoutKeys = new HashSet<string>();
		researchQueue = new List<string>();
		queueGroupRoots = new List<string>();
		queueGroupOf = new Dictionary<string, string>();
		queueGroupsCollapsed = new HashSet<string>();
		queueActive = null;
		snoozedNodes = new HashSet<string>();
		startingScenarioTechLevel = TechLevel.Undefined;
		initialized = false;
		seededDefaultAnchors = false;
		seenNodeTutorial = false;
		announcedNodes = new HashSet<string>();
		seenAnimalResearchTip = false;
		seenRepublicResearchTip = false;
		fullscreen = false;
	}

	public static void EnsureDefaultAnchors()
	{
		if (!seededDefaultAnchors)
		{
			if (anchoredNodes == null)
			{
				anchoredNodes = new HashSet<string>();
			}
			anchoredNodes.Add("VFET_Fire");
			anchoredNodes.Add("BasicGravtech");
			seededDefaultAnchors = true;
		}
	}

	public static void ExposeData()
	{
		Scribe_Collections.Look(ref nodeStates, "FIPProgression_NodeStates", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref nodePositions, "FIPProgression_NodePositions", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref expandedNodeOrder, "FIPProgression_ExpandedNodeOrder", LookMode.Value);
		Scribe_Collections.Look(ref openedNodes, "FIPProgression_OpenedNodes", LookMode.Value);
		Scribe_Collections.Look(ref anchoredNodes, "FIPProgression_AnchoredNodes", LookMode.Value);
		Scribe_Collections.Look(ref anchorPositions, "FIPProgression_AnchorPositions", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref nodeScales, "FIPProgression_NodeScales", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref seededLayoutKeys, "FIPProgression_SeededLayoutKeys", LookMode.Value);
		Scribe_Collections.Look(ref researchQueue, "FIPProgression_ResearchQueue", LookMode.Value);
		Scribe_Collections.Look(ref queueGroupRoots, "FIPProgression_QueueGroupRoots", LookMode.Value);
		Scribe_Collections.Look(ref queueGroupOf, "FIPProgression_QueueGroupOf", LookMode.Value, LookMode.Value);
		Scribe_Collections.Look(ref queueGroupsCollapsed, "FIPProgression_QueueGroupsCollapsed", LookMode.Value);
		Scribe_Values.Look(ref queueActive, "FIPProgression_QueueActive");
		Scribe_Collections.Look(ref snoozedNodes, "FIPProgression_SnoozedNodes", LookMode.Value);
		Scribe_Values.Look(ref startingScenarioTechLevel, "FIPProgression_StartingScenarioTechLevel", TechLevel.Undefined);
		Scribe_Values.Look(ref initialized, "FIPProgression_Initialized", defaultValue: false);
		Scribe_Values.Look(ref seededDefaultAnchors, "FIPProgression_SeededDefaultAnchors", defaultValue: false);
		Scribe_Values.Look(ref seenNodeTutorial, "FIPProgression_SeenNodeTutorial", defaultValue: false);
		Scribe_Collections.Look(ref announcedNodes, "FIPProgression_AnnouncedNodes", LookMode.Value);
		Scribe_Values.Look(ref seenAnimalResearchTip, "FIPProgression_SeenAnimalResearchTip", defaultValue: false);
		Scribe_Values.Look(ref seenRepublicResearchTip, "FIPProgression_SeenRepublicResearchTip", defaultValue: false);
		Scribe_Values.Look(ref fullscreen, "FIPProgression_Fullscreen", defaultValue: false);
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			if (nodeStates == null)
			{
				nodeStates = new Dictionary<string, NodeState>();
			}
			if (nodePositions == null)
			{
				nodePositions = new Dictionary<string, Vector2>();
			}
			if (expandedNodeOrder == null)
			{
				expandedNodeOrder = new List<string>();
			}
			if (openedNodes == null)
			{
				openedNodes = new HashSet<string>();
			}
			if (anchoredNodes == null)
			{
				anchoredNodes = new HashSet<string>();
			}
			if (anchorPositions == null)
			{
				anchorPositions = new Dictionary<string, Vector2>();
			}
			if (nodeScales == null)
			{
				nodeScales = new Dictionary<string, float>();
			}
			if (seededLayoutKeys == null)
			{
				seededLayoutKeys = new HashSet<string>();
			}
			if (researchQueue == null)
			{
				researchQueue = new List<string>();
			}
			if (queueGroupRoots == null)
			{
				queueGroupRoots = new List<string>();
			}
			if (queueGroupOf == null)
			{
				queueGroupOf = new Dictionary<string, string>();
			}
			if (queueGroupsCollapsed == null)
			{
				queueGroupsCollapsed = new HashSet<string>();
			}
			if (snoozedNodes == null)
			{
				snoozedNodes = new HashSet<string>();
			}
			if (announcedNodes == null)
			{
				announcedNodes = new HashSet<string>();
			}
			if (startingScenarioTechLevel == TechLevel.Undefined && Faction.OfPlayer != null)
			{
				startingScenarioTechLevel = Faction.OfPlayer.def.techLevel;
			}
			EnsureDefaultAnchors();
		}
	}
}
