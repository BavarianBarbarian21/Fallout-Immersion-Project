using System;
using System.Collections.Generic;
using FIP.Progression.Discovery;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace FIP.Progression;

[HotSwappable]
public class FIPProgressionMod : Mod
{
	private enum SettingsTab
	{
		General,
		Graph,
		Emergence,
		Interface,
		Discovery
	}

	public static FIPProgressionSettings settings;
	public static FIPProgressionMod instance;
	public static Action<Listing_Standard> BubbleSettingsDrawer;
	private SettingsTab activeTab;
	private readonly List<TabRecord> tabRecords = new List<TabRecord>();
	private Vector2 scrollPos;
	private float scrollHeight = 9999999f;
	public FIPProgressionMod(ModContentPack pack) : base(pack)
	{
		settings = GetSettings<FIPProgressionSettings>();
		instance = this;
		new Harmony("FIPProgressionMod").PatchAll();
		Type type = AccessTools.TypeByName("FIP.Progression.ProductionTree.FIPTechTreeMod");
		if (type == null)
		{
			throw new InvalidOperationException("FIP Progression production module is missing.");
		}

		AccessTools.Method(type, "Initialize").Invoke(null, new object[1] { pack });
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Rect rect = new Rect(inRect.x, inRect.yMax - 34f, inRect.width, 30f);
		Rect rect2 = inRect;
		rect2.yMin += 32f;
		rect2.yMax -= 40f;
		tabRecords.Clear();
		AddTab(SettingsTab.General, "FIPProgression_TabGeneral");
		AddTab(SettingsTab.Graph, "FIPProgression_TabGraph");
		AddTab(SettingsTab.Interface, "FIPProgression_TabInterface");
		AddTab(SettingsTab.Discovery, "FIPProgression_TabDiscovery");
		Widgets.DrawMenuSection(rect2);
		TabDrawer.DrawTabs(rect2, tabRecords);
		Rect outRect = rect2.ContractedBy(12f);
		Rect rect3 = new Rect(0f, 0f, outRect.width - 30f, scrollHeight);
		Widgets.BeginScrollView(outRect, ref scrollPos, rect3);
		Listing_Standard listing_Standard = new Listing_Standard();
		listing_Standard.maxOneColumn = true;
		listing_Standard.Begin(rect3);
		float curY = ((Listing)listing_Standard).curY;
		switch (activeTab)
		{
			case SettingsTab.General:
				DoGeneralTab(listing_Standard);
				break;
			case SettingsTab.Graph:
				DoGraphTab(listing_Standard);
				break;
			case SettingsTab.Discovery:
				DoDiscoveryTab(listing_Standard);
				break;
			default:
				DoInterfaceTab(listing_Standard);
				break;
		}

		scrollHeight = ((Listing)listing_Standard).curY - curY;
		listing_Standard.End();
		Widgets.EndScrollView();
		DoResetButton(rect);
	}

	private void AddTab(SettingsTab tab, string labelKey)
	{
		tabRecords.Add(new TabRecord(labelKey.Translate(), delegate
		{
			if (activeTab != tab)
			{
				activeTab = tab;
				scrollPos = Vector2.zero;
				scrollHeight = 9999999f;
			}
		}, activeTab == tab));
	}

	private void DoGeneralTab(Listing_Standard ls)
	{
		ls.CheckboxLabeled("FIPProgression_ExemptRecollapsedNodesFromAutoOpen".Translate(), ref settings.exemptRecollapsedNodesFromAutoOpen);
		ls.Label("FIPProgression_AutoOpenRate".Translate(settings.autoOpenRate.ToString("F1")));
		settings.autoOpenRate = ls.Slider(settings.autoOpenRate, 0f, 1f);
		ls.Gap();
		ls.CheckboxLabeled("FIPProgression_RevealAllInGodMode".Translate(), ref settings.revealAllInGodMode);
		ls.CheckboxLabeled("FIPProgression_RevealMysteryNodeOnHover".Translate(), ref settings.revealMysteryNodeOnHover);
		ls.Gap();
	}

	private void DoGraphTab(Listing_Standard ls)
	{
		ls.CheckboxLabeled("FIPProgression_DynamicScalingMode".Translate(), ref settings.dynamicScalingMode, "FIPProgression_DynamicScalingModeDesc".Translate());
		ls.CheckboxLabeled("FIPProgression_ShowHistoricalPrerequisites".Translate(), ref settings.showHistoricalPrerequisites, "FIPProgression_ShowHistoricalPrerequisitesDesc".Translate());
		ls.CheckboxLabeled("FIPProgression_ZoomToCursor".Translate(), ref settings.zoomToCursor, "FIPProgression_ZoomToCursorDesc".Translate());
		ls.Gap();
		ls.CheckboxLabeled("FIPProgression_StartCollapsed".Translate(), ref settings.startCollapsed);
		ls.CheckboxLabeled("FIPProgression_CollapseOnCompletion".Translate(), ref settings.collapseOnCompletion);
		ls.CheckboxLabeled("FIPProgression_MakeRecollapsedNodesRed".Translate(), ref settings.makeRecollapsedNodesRed);
		string text = ((settings.maxExpandedNodes <= 0) ? "FIPProgression_Infinite".Translate().ToString() : settings.maxExpandedNodes.ToString());
		ls.Label("FIPProgression_MaxExpandedNodes".Translate(text));
		settings.maxExpandedNodes = (int)ls.Slider(settings.maxExpandedNodes, -1f, 100f);
	}

	private void DoEmergenceTab(Listing_Standard ls)
	{
		ls.CheckboxLabeled("FIPProgression_EnableTechAdvancement".Translate(), ref settings.enableTechAdvancement);
		if (ls.ButtonText("FIPProgression_AdvancementTiedTo".Translate(settings.advancementTiedTo switch
		{
			AdvancementType.Foundations => "FIPProgression_Foundations".Translate().ToString(),
			AdvancementType.EraCompletion => "FIPProgression_EraCompletion".Translate().ToString(),
			_ => settings.advancementTiedTo.ToString(),
		})))
		{
			Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption> { new FloatMenuOption("FIPProgression_Foundations".Translate(), delegate
			{
				settings.advancementTiedTo = AdvancementType.Foundations;
			}), new FloatMenuOption("FIPProgression_EraCompletion".Translate(), delegate
			{
				settings.advancementTiedTo = AdvancementType.EraCompletion;
			}) }));
		}

		if (settings.advancementTiedTo == AdvancementType.EraCompletion)
		{
			ls.Label("FIPProgression_EraCompletionPercentage".Translate(settings.eraCompletionPercentage.ToStringPercent()));
			settings.eraCompletionPercentage = ls.Slider(settings.eraCompletionPercentage, 0.1f, 1f);
		}

		if (ModCompat.IsActive("OskarPotocki.VFE.Tribals"))
		{
			ls.Gap();
			ls.CheckboxLabeled("FIPProgression_DisableVFETribalsAdvancement".Translate(), ref settings.disableVFETribalsAdvancement);
		}

		ls.Gap();
		ls.CheckboxLabeled("FIPProgression_EnableEmergence".Translate(), ref settings.enableEmergence);
		if (settings.enableEmergence)
		{
			ls.CheckboxLabeled("FIPProgression_HideFinishedEmergenceNodes".Translate(), ref settings.hideFinishedEmergenceNodes, "FIPProgression_HideFinishedEmergenceNodesDesc".Translate());
			ls.Gap();
			EmergenceCostField(ls, "FIPProgression_EmergenceCostNeolithic", ref settings.emergenceCostNeolithic);
			EmergenceCostField(ls, "FIPProgression_EmergenceCostMedieval", ref settings.emergenceCostMedieval);
			EmergenceCostField(ls, "FIPProgression_EmergenceCostIndustrial", ref settings.emergenceCostIndustrial);
			EmergenceCostField(ls, "FIPProgression_EmergenceCostSpacer", ref settings.emergenceCostSpacer);
			EmergenceCostField(ls, "FIPProgression_EmergenceCostUltra", ref settings.emergenceCostUltra);
			EmergenceCostField(ls, "FIPProgression_EmergenceCostArchotech", ref settings.emergenceCostArchotech);
		}
	}

	private static void EmergenceCostField(Listing_Standard ls, string labelKey, ref float value)
	{
		ls.Label(labelKey.Translate());
		string buffer = value.ToString();
		ls.TextFieldNumeric(ref value, ref buffer);
	}

	private void DoDiscoveryTab(Listing_Standard ls)
	{
		ls.Label("FIPProgression_Discovery_Description".Translate());
		ls.Gap();
		ls.CheckboxLabeled("FIPProgression_Discovery_Enable".Translate(), ref settings.discoveryEnabled);
		ls.CheckboxLabeled("FIPProgression_Discovery_ForThings".Translate(), ref settings.discoveryForThings);
		ls.CheckboxLabeled("FIPProgression_Discovery_ForPawns".Translate(), ref settings.discoveryForPawns);
		ls.CheckboxLabeled("FIPProgression_Discovery_ExcludeStartingScenario".Translate(), ref settings.discoveryExcludeStartingScenario);
		ls.CheckboxLabeled("FIPProgression_Discovery_ExcludeStartingXenotypes".Translate(), ref settings.discoveryExcludeStartingXenotypes);
		ls.CheckboxLabeled("FIPProgression_Discovery_ExcludeStartingAnimals".Translate(), ref settings.discoveryExcludeStartingAnimals);
		ls.CheckboxLabeled("FIPProgression_Discovery_PauseAfterClose".Translate(), ref settings.discoveryPauseAfterClose);
		ls.Gap();
		string label = ((settings.discoveryMuteDays == 0) ? "FIPProgression_Discovery_MuteDaysOff".Translate() : "FIPProgression_Discovery_MuteDaysOn".Translate(settings.discoveryMuteDays));
		ls.Label(label);
		settings.discoveryMuteDays = Mathf.RoundToInt(ls.Slider(settings.discoveryMuteDays, 0f, 30f));
		if (ls.ButtonText(FIPDiscoveryTracker.IsSnoozed ? "FIPProgression_Discovery_CancelSnoozeOn".Translate() : "FIPProgression_Discovery_CancelSnoozeOff".Translate()))
		{
			FIPDiscoveryTracker.CancelSnooze();
		}

		if (Current.Game?.World != null && ls.ButtonText("FIPProgression_Discovery_ResetSave".Translate()))
		{
			Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("FIPProgression_Discovery_ResetConfirm".Translate(), FIPDiscoveryTracker.Reset));
		}
	}

	private void DoInterfaceTab(Listing_Standard ls)
	{
		ls.CheckboxLabeled("FIPProgression_AutoOpenMenuOnFinish".Translate(), ref settings.autoOpenMenuOnFinish);
		ls.CheckboxLabeled("FIPProgression_ForbidVanillaMenu".Translate(), ref settings.forbidVanillaMenu);
		ls.CheckboxLabeled("FIPProgression_HideUnlockedWithSection".Translate(), ref settings.hideUnlockedWithSection);
		BubbleSettingsDrawer?.Invoke(ls);
	}

	private void DoResetButton(Rect rect)
	{
		if (Widgets.ButtonText(new Rect(rect.xMax - 220f, rect.y, 220f, rect.height), "FIPProgression_ResetToDefault".Translate()))
		{
			Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption> { new FloatMenuOption("FIPProgression_ResetThisTab".Translate(TabLabel(activeTab)), delegate
			{
				ResetTab(activeTab);
				settings.Write();
			}), new FloatMenuOption("FIPProgression_ResetAll".Translate(), ConfirmResetAll) }));
		}
	}

	private static void ConfirmResetAll()
	{
		Dialog_MessageBox dialog_MessageBox = Dialog_MessageBox.CreateConfirmation("FIPProgression_ResetAllConfirm".Translate(), ResetAll, destructive: true);
		dialog_MessageBox.layer = WindowLayer.Super;
		Find.WindowStack.Add(dialog_MessageBox);
	}

	private static string TabLabel(SettingsTab tab)
	{
		return tab switch
		{
			SettingsTab.General => "FIPProgression_TabGeneral".Translate(),
			SettingsTab.Graph => "FIPProgression_TabGraph".Translate(),
			SettingsTab.Emergence => "FIPProgression_TabEmergence".Translate(),
			SettingsTab.Discovery => "FIPProgression_TabDiscovery".Translate(),
			_ => "FIPProgression_TabInterface".Translate(),
		};
	}

	private static void ResetAll()
	{
		foreach (SettingsTab value in Enum.GetValues(typeof(SettingsTab)))
		{
			ResetTab(value);
		}

		settings.Write();
	}

	private static void ResetTab(SettingsTab tab)
	{
		FIPProgressionSettings fIPProgressionSettings = new FIPProgressionSettings();
		switch (tab)
		{
			case SettingsTab.General:
				settings.restrictResearchToTechLevel = fIPProgressionSettings.restrictResearchToTechLevel;
				settings.restrictViewingFutureTechLevels = fIPProgressionSettings.restrictViewingFutureTechLevels;
				settings.restrictViewingFutureProjects = fIPProgressionSettings.restrictViewingFutureProjects;
				settings.exemptRecollapsedNodesFromAutoOpen = fIPProgressionSettings.exemptRecollapsedNodesFromAutoOpen;
				settings.autoOpenRate = fIPProgressionSettings.autoOpenRate;
				settings.revealAllInGodMode = fIPProgressionSettings.revealAllInGodMode;
				settings.revealMysteryNodeOnHover = fIPProgressionSettings.revealMysteryNodeOnHover;
				break;
			case SettingsTab.Graph:
				settings.dynamicScalingMode = fIPProgressionSettings.dynamicScalingMode;
				settings.showHistoricalPrerequisites = fIPProgressionSettings.showHistoricalPrerequisites;
				settings.zoomToCursor = fIPProgressionSettings.zoomToCursor;
				settings.startCollapsed = fIPProgressionSettings.startCollapsed;
				settings.neverCollapseFoundations = fIPProgressionSettings.neverCollapseFoundations;
				settings.collapseOnCompletion = fIPProgressionSettings.collapseOnCompletion;
				settings.makeRecollapsedNodesRed = fIPProgressionSettings.makeRecollapsedNodesRed;
				settings.maxExpandedNodes = fIPProgressionSettings.maxExpandedNodes;
				break;
			case SettingsTab.Emergence:
				settings.enableTechAdvancement = fIPProgressionSettings.enableTechAdvancement;
				settings.advancementTiedTo = fIPProgressionSettings.advancementTiedTo;
				settings.eraCompletionPercentage = fIPProgressionSettings.eraCompletionPercentage;
				settings.disableVFETribalsAdvancement = fIPProgressionSettings.disableVFETribalsAdvancement;
				settings.enableEmergence = fIPProgressionSettings.enableEmergence;
				settings.hideFinishedEmergenceNodes = fIPProgressionSettings.hideFinishedEmergenceNodes;
				settings.emergenceCostNeolithic = fIPProgressionSettings.emergenceCostNeolithic;
				settings.emergenceCostMedieval = fIPProgressionSettings.emergenceCostMedieval;
				settings.emergenceCostIndustrial = fIPProgressionSettings.emergenceCostIndustrial;
				settings.emergenceCostSpacer = fIPProgressionSettings.emergenceCostSpacer;
				settings.emergenceCostUltra = fIPProgressionSettings.emergenceCostUltra;
				settings.emergenceCostArchotech = fIPProgressionSettings.emergenceCostArchotech;
				break;
			case SettingsTab.Discovery:
				settings.discoveryEnabled = fIPProgressionSettings.discoveryEnabled;
				settings.discoveryForThings = fIPProgressionSettings.discoveryForThings;
				settings.discoveryForPawns = fIPProgressionSettings.discoveryForPawns;
				settings.discoveryExcludeStartingScenario = fIPProgressionSettings.discoveryExcludeStartingScenario;
				settings.discoveryExcludeStartingXenotypes = fIPProgressionSettings.discoveryExcludeStartingXenotypes;
				settings.discoveryExcludeStartingAnimals = fIPProgressionSettings.discoveryExcludeStartingAnimals;
				settings.discoveryPauseAfterClose = fIPProgressionSettings.discoveryPauseAfterClose;
				settings.discoveryMuteDays = fIPProgressionSettings.discoveryMuteDays;
				break;
			default:
				settings.autoOpenMenuOnFinish = fIPProgressionSettings.autoOpenMenuOnFinish;
				settings.forbidVanillaMenu = fIPProgressionSettings.forbidVanillaMenu;
				settings.hideUnlockedWithSection = fIPProgressionSettings.hideUnlockedWithSection;
				settings.bubbleColorScheme = fIPProgressionSettings.bubbleColorScheme;
				break;
		}
	}

	public override void WriteSettings()
	{
		base.WriteSettings();
	}

	public override string SettingsCategory()
	{
		return base.Content.Name;
	}
}
