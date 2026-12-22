using RimWorld;
using Verse;

namespace FIP.Progression;

public class FIPProgressionSettings : ModSettings
{
	public bool restrictResearchToTechLevel;

	public bool restrictViewingFutureTechLevels;

	public bool restrictViewingFutureProjects;

	public bool enableTechAdvancement;

	public bool disableVFETribalsAdvancement;

	public bool startCollapsed;

	public bool neverCollapseFoundations = true;

	public bool dynamicScalingMode = true;

	public bool physicsEnabled = true;

	public bool showHistoricalPrerequisites = true;

	public bool zoomToCursor;

	public int bubbleColorScheme;

	public bool collapseOnCompletion;

	public int maxExpandedNodes = -1;

	public bool autoOpenMenuOnFinish = true;

	public bool forbidVanillaMenu;

	public bool hideUnlockedWithSection = true;

	public bool makeRecollapsedNodesRed = true;

	public bool exemptRecollapsedNodesFromAutoOpen = true;

	public AdvancementType advancementTiedTo;

	public float eraCompletionPercentage = 1f;

	public float autoOpenRate = 0.3f;

	public bool autoOpenEnabled;

	public bool discoveryEnabled = true;

	public bool discoveryForThings = true;

	public bool discoveryForPawns = true;

	public bool discoveryExcludeStartingScenario = true;

	public bool discoveryExcludeStartingXenotypes = true;

	public bool discoveryExcludeStartingAnimals = true;

	public bool discoveryPauseAfterClose;

	public int discoveryMuteDays;

	public bool revealAllInGodMode = true;

	public bool revealMysteryNodeOnHover;

	public bool enableEmergence;

	public bool hideFinishedEmergenceNodes = true;

	public float emergenceCostNeolithic = 500f;

	public float emergenceCostMedieval = 5000f;

	public float emergenceCostIndustrial = 10000f;

	public float emergenceCostSpacer = 20000f;

	public float emergenceCostUltra = 40000f;

	public float emergenceCostArchotech = 100000f;

	public float spacingForceMultiplier = 1.634f;

	public float contractingForceMultiplier = 1.09f;

	public float centerForceMultiplier = 1f;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref bubbleColorScheme, "bubbleColorScheme", 0);
		Scribe_Values.Look(ref startCollapsed, "startCollapsed", defaultValue: false);
		Scribe_Values.Look(ref neverCollapseFoundations, "neverCollapseFoundations", defaultValue: true);
		Scribe_Values.Look(ref dynamicScalingMode, "dynamicScalingMode", defaultValue: true);
		Scribe_Values.Look(ref physicsEnabled, "physicsEnabled", defaultValue: true);
		Scribe_Values.Look(ref showHistoricalPrerequisites, "showHistoricalPrerequisites", defaultValue: true);
		Scribe_Values.Look(ref zoomToCursor, "zoomToCursor", defaultValue: false);
		Scribe_Values.Look(ref collapseOnCompletion, "collapseOnCompletion", defaultValue: false);
		Scribe_Values.Look(ref maxExpandedNodes, "maxExpandedNodes", -1);
		Scribe_Values.Look(ref autoOpenMenuOnFinish, "autoOpenMenuOnFinish", defaultValue: true);
		Scribe_Values.Look(ref forbidVanillaMenu, "forbidVanillaMenu", defaultValue: false);
		Scribe_Values.Look(ref hideUnlockedWithSection, "hideUnlockedWithSection", defaultValue: true);
		Scribe_Values.Look(ref makeRecollapsedNodesRed, "makeRecollapsedNodesRed", defaultValue: true);
		Scribe_Values.Look(ref exemptRecollapsedNodesFromAutoOpen, "exemptRecollapsedNodesFromAutoOpen", defaultValue: true);
		Scribe_Values.Look(ref autoOpenRate, "autoOpenRate", 0.3f);
		Scribe_Values.Look(ref autoOpenEnabled, "autoOpenEnabled", defaultValue: false);
		Scribe_Values.Look(ref discoveryEnabled, "FIPProgression_DiscoveryEnabled", defaultValue: true);
		Scribe_Values.Look(ref discoveryForThings, "FIPProgression_DiscoveryForThings", defaultValue: true);
		Scribe_Values.Look(ref discoveryForPawns, "FIPProgression_DiscoveryForPawns", defaultValue: true);
		Scribe_Values.Look(ref discoveryExcludeStartingScenario, "FIPProgression_DiscoveryExcludeStartingScenario", defaultValue: true);
		Scribe_Values.Look(ref discoveryExcludeStartingXenotypes, "FIPProgression_DiscoveryExcludeStartingXenotypes", defaultValue: true);
		Scribe_Values.Look(ref discoveryExcludeStartingAnimals, "FIPProgression_DiscoveryExcludeStartingAnimals", defaultValue: true);
		Scribe_Values.Look(ref discoveryPauseAfterClose, "FIPProgression_DiscoveryPauseAfterClose", defaultValue: false);
		Scribe_Values.Look(ref discoveryMuteDays, "FIPProgression_DiscoveryMuteDays", 0);
		Scribe_Values.Look(ref revealAllInGodMode, "revealAllInGodMode", defaultValue: true);
		Scribe_Values.Look(ref revealMysteryNodeOnHover, "revealMysteryNodeOnHover", defaultValue: false);
		Scribe_Values.Look(ref spacingForceMultiplier, "spacingForceMultiplier", 1.634f);
		Scribe_Values.Look(ref contractingForceMultiplier, "contractingForceMultiplier", 1.09f);
		Scribe_Values.Look(ref centerForceMultiplier, "centerForceMultiplier", 1f);
	}

	public float GetEmergenceCost(TechLevel level)
	{
		return level switch
		{
			TechLevel.Neolithic => emergenceCostNeolithic, 
			TechLevel.Medieval => emergenceCostMedieval, 
			TechLevel.Industrial => emergenceCostIndustrial, 
			TechLevel.Spacer => emergenceCostSpacer, 
			TechLevel.Ultra => emergenceCostUltra, 
			TechLevel.Archotech => emergenceCostArchotech, 
			_ => 1000f, 
		};
	}
}
