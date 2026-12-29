using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace FIP.Progression;

[HotSwappable]
[StaticConstructorOnStartup]
public class MainTabWindow_FIPProgression : MainTabWindow_Research
{
	public class CachedProjInfo
	{
		public bool hasEmergence;
		public TechLevel emergenceLevel;
		public bool hasCustomIcon;
		public Texture2D customTex;
		public Texture2D markerTex;
		public Def iconDef;
	}

	private struct QueueRow
	{
		public ResearchProjectDef def;
		public string groupRoot;
		public bool isHeader;
		public bool isCurrent;
		public int hiddenCount;
	}

	private static Texture2D TexBubble;
	private static Texture2D TexGreenBubble;
	private static Texture2D TexOrangeBubble;
	private static Texture2D TexSquare;
	private static Texture2D TexGreenSquare;
	private static Texture2D TexOrangeSquare;
	private static readonly Texture2D TexBarBg;
	private static readonly Texture2D TexBarFill;
	private static Texture2D TexCenter;
	private static Texture2D TexSpacing;
	private static Texture2D TexContracting;
	private static Texture2D TexPhysics;
	private static Texture2D TexVanilla;
	private static Texture2D TexSettings;
	private static Texture2D TexFullscreen;
	private static Texture2D TexAutoOpen;
	private static Texture2D TexAnchor;
	private static Texture2D TexScale;
	private static Texture2D TexPreviousResult;
	private static Texture2D TexNextResult;
	private static Texture2D texGradient;
	public static Dictionary<TechLevel, Texture2D> TechLevelIcons;
	private static Type gravtechType;
	private static FieldInfo currentGravtechProjectField;
	private const float ControlBtnSize = 24f;
	private const float ControlBtnGap = 8f;
	private const float ZoomThreshold = 0.1f;
	private const float ZoomFalloffStart = 1f;
	private const float HistoricalNodeScale = 0.75f;
	private static Color ColorHistoricalBubble;
	private static Color ColorHistoricalIcon;
	private static Color ColorHistoricalLabel;
	private const float HubPairRepulsion = 25f;
	private const float HubCenterWeight = 1.1f;
	private const float BaseCollisionBuffer = 34f;
	public static List<TechLevel> AllTechLevels;
	private float RightPanelWidth = 300f;
	private float NodeSizeExpanded = 104f;
	public static bool SuppressUnlockedWithGroups;
	private float NodeSizeMinimized = 56f;
	private float NodeSizeDot = 30f;
	private static Color ColorBoxBackground;
	private static Color ColorGraphBackground;
	private static Color ColorAnomalyBackground;
	private static Color ColorVGEBackground;
	private static Color ColorEdgeFinished;
	private static Color ColorEdgeUnfinished;
	private static Color ColorNodeDot;
	private static Color ColorNodeMinimized;
	private static Color ColorNodeCollapsedOpened;
	private static Color ColorBubbleProgress;
	private static Color ColorTechLevelTab;
	private static Color ColorTechLevelTabSelected;
	private static Color ColorLeftBarBackground;
	private static Color ColorNodeStateSummary;
	private const int NodeStateSummaryFontSize = 7;
	private static GUIStyle nodeStateSummaryStyle;
	private const float NodeStateCountInterval = 0.5f;
	private int nodesReadyToPop;
	private int nodesSnoozed;
	private int nodesLocked;
	private float lastNodeStateCountTime = -99f;
	private float ThicknessFinished = 3f;
	private float ThicknessUnfinished = 2f;
	private const float MinEdgeThickness = 0.34f;
	private float IconPadding = 12f;
	private const float QueueEntrySize = 36f;
	private const float QueuePad = 5f;
	private Rect queueStripRect;
	private Rect queueHoverRect;
	private bool queueExpanded;
	private Rect queueCompactRect;
	private const float QueueExtensionWidth = 230f;
	private const float QueueGroupIndent = 14f;
	private static Color ColorQueueGroupTie;
	private static Color ColorQueueGroupHeader;
	private static Color ColorQueueCurrentRow;
	private ResearchProjectDef lastAutoPoppedProj;
	private int queueDragIndex = -1;
	private bool queueDragMoved;
	private float queueDragStartY;
	private float queueDragGrabOffset;
	private float physicsTemperature;
	private int fastForwardTicks;
	private const int LayoutMaxTicks = 5000;
	private const int FastForwardTicksPerFrame = 400;
	private const int FastForwardTotalTicks = 8000;
	private const float FastForwardTempDecay = 0.9992f;
	private const int FastForwardMinTicks = 300;
	private const int FastForwardQuietTicksNeeded = 120;
	private int fastForwardQuietTicks;
	private const float LayoutFrameBudgetMs = 5f;
	private const float FastForwardFrameBudgetMs = 24f;
	private int layoutTicksRemaining;
	private int layoutTicksDone;
	private int layoutActiveCount;
	private bool pendingCameraFit;
	private static bool pendingFastForward;
	private const float HintFadeIn = 0.8f;
	private const float HintHold = 4f;
	private const float HintFadeOut = 1.1f;
	private const float HintGap = 0.5f;
	private const float HintSegment = 6.4f;
	private static readonly List<string> hintQueue;
	private static float hintStartTime;
	private static float tutorialEndTime;
	private bool[] adjacencyMatrixFlat;
	private static bool[] isHiddenCache;
	private static bool[] isCollapsedCache;
	private static float[] hubFactorCache;
	private static float[] weightCache;
	private static float[] radiusCache;
	private static float[] pX;
	private static float[] pY;
	private static float[] centerForceBaseCache;
	private static int[] parentCountCache;
	private static float[] invMassCache;
	private bool isPanning;
	private static Vector2 cameraOffset;
	private float zoom = 1f;
	private int lastStateCheckHash = -1;
	private ResearchTabDef lastCurTab;
	private static TechLevel currentEra;
	private List<ResearchNode> nodes = new List<ResearchNode>();
	private List<ResearchEdge> edges = new List<ResearchEdge>();
	private ResearchNode selectedNode;
	private bool selectionLocked;
	private Vector2 dragOffset;
	private Vector2 dragStartMousePos;
	private bool wasDraggingNode;
	private bool hasSignificantDrag;
	private Rect graphRect;
	private float prevPanelWidth;
	private Vector2 lastMousePos;
	private static Color currentBgColor;
	private static Dictionary<string, Vector2> cachedCameraOffsets;
	private float autoOpenTimer;
	private List<ResearchNode> currentSearchResults = new List<ResearchNode>();
	private int currentSearchIndex;
	private Vector2 searchResultsScroll = Vector2.zero;
	private Rect searchResultsRect;
	private const float SearchResultRowHeight = 26f;
	private const int SearchResultsMaxVisible = 10;
	private const float SearchResultsWidth = 250f;
	private static Color ColorSearchResultsBg;
	private static Color ColorSearchResultSelected;
	private static Color ColorSearchResultHover;
	private static Color ColorSearchResultCost;
	public static bool sessionInitialized;
	private static Dictionary<ResearchProjectDef, List<Def>> cachedUnlockedDefs;
	private static Dictionary<ResearchProjectDef, CachedProjInfo> projInfoCache;
	private static Dictionary<string, Texture2D> cachedCustomTextures;
	private Dictionary<TechLevel, (List<ResearchProjectDef> all, int finished)> topBarDataCache = new Dictionary<TechLevel, (List<ResearchProjectDef>, int)>();
	private int topBarCacheStateHash = -1;
	private List<ResearchProjectDef> activeProjectsCache;
	private bool activeProjectsCacheDirty = true;
	private bool lastGodMode;
	private Dictionary<string, NodeState> godModeStateSnapshot;
	private Dictionary<ResearchProjectDef, float> descHeightCache = new Dictionary<ResearchProjectDef, float>();
	private List<TechLevel> cachedErasWithProjects;
	private ResearchTabDef lastErasTab;
	private string lastFilterText = "";
	private float lastSearchTypingTime;
	private bool searchPending;
	private float velocitySum;
	private const int ParallelNodeThreshold = 250;
	private const int MaxRepulsionPartitions = 16;
	private const int RepulsionRowChunk = 8;
	private int repRowCursor;
	private float[] repAccXFlat;
	private float[] repAccYFlat;
	private float[] repSumX;
	private float[] repSumY;
	private int repAccStride;
	private int tickPartitions;
	private const int JitterNoiseCount = 1024;
	private static float[] jitterNoise;
	private int tickNodeCount;
	private float tickBaseRep;
	private float tickContForce;
	private float tickCenterForceMul;
	private float tickGraphRadiusBound;
	private float tickGraphRadiusBoundSq;
	private float tickHubBufferSpan;
	private float tickDt;
	private bool tickIgnoreSettings;
	private HashSet<(ResearchNode, ResearchNode)> phantomEdgeSet = new HashSet<(ResearchNode, ResearchNode)>();
	private readonly List<QueueRow> queueRows = new List<QueueRow>();
	private float TopBarHeight
	{
		get
		{
			if (base.CurTab != DefsOf.Main)
			{
				return 0f;
			}

			return 45f;
		}
	}

	private float BottomBarHeight
	{
		get
		{
			if (GetActiveProjectsCached(base.CurTab).Count <= 0)
			{
				return 40f;
			}

			return 80f;
		}
	}

	public static bool GodModeReveal
	{
		get
		{
			if (FIPProgressionMod.settings.revealAllInGodMode)
			{
				return DebugSettings.godMode;
			}

			return false;
		}
	}

	private Rect SearchResultsWindowRect
	{
		get
		{
			if (!(searchResultsRect.width <= 0f))
			{
				return new Rect(searchResultsRect.x + graphRect.x, searchResultsRect.y + graphRect.y, searchResultsRect.width, searchResultsRect.height);
			}

			return default(Rect);
		}
	}

	private bool isFullscreen
	{
		get
		{
			return State.fullscreen;
		}

		set
		{
			State.fullscreen = value;
		}
	}

	private bool autoOpenEnabled
	{
		get
		{
			return FIPProgressionMod.settings.autoOpenEnabled;
		}

		set
		{
			FIPProgressionMod.settings.autoOpenEnabled = value;
		}
	}

	public override float Margin
	{
		get
		{
			return 0f;
		}
	}

	public override Vector2 InitialSize
	{
		get
		{
			if (isFullscreen)
			{
				return new Vector2(UI.screenWidth, UI.screenHeight);
			}

			Vector2 requestedTabSize = RequestedTabSize;
			requestedTabSize.x = UI.screenWidth;
			requestedTabSize.y *= 1.3f;
			if (requestedTabSize.y > (float)(UI.screenHeight - 35))
			{
				requestedTabSize.y = UI.screenHeight - 35;
			}

			return requestedTabSize;
		}
	}

	private bool LeftBarVisible => base.CurTab == DefsOf.Main;

	static MainTabWindow_FIPProgression()
	{
		TexBubble = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Bubble");
		TexGreenBubble = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_GreenBubble");
		TexOrangeBubble = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_OrangeBubble");
		TexSquare = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Square");
		TexGreenSquare = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_GreenSquare");
		TexOrangeSquare = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_OrangeSquare");
		TexBarBg = SolidColorMaterials.NewSolidColorTexture(new Color(0.1f, 0.1f, 0.1f));
		TexBarFill = SolidColorMaterials.NewSolidColorTexture(new ColorInt(125, 183, 96).ToColor);
		TexCenter = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_CenterSlider");
		TexSpacing = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_SpacingSlider");
		TexContracting = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_ContractingSlider");
		TexPhysics = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_PhysicsToggle");
		TexVanilla = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_TreeToggle");
		TexSettings = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Settings");
		TexFullscreen = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Fullscreen");
		TexAutoOpen = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Auto");
		TexAnchor = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_anchor");
		TexScale = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Scale");
		TexPreviousResult = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_PreviousResult");
		TexNextResult = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_NextResult");
		TechLevelIcons = new Dictionary<TechLevel, Texture2D>
		{
			{
				TechLevel.Undefined,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_AllTab")
			},
			{
				TechLevel.Animal,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Animal")
			},
			{
				TechLevel.Neolithic,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Neolithic")
			},
			{
				TechLevel.Medieval,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Medieval")
			},
			{
				TechLevel.Industrial,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Industrial")
			},
			{
				TechLevel.Spacer,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Spacer")
			},
			{
				TechLevel.Ultra,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Ultra")
			},
			{
				TechLevel.Archotech,
				ContentFinder<Texture2D>.Get("FIP-Progression/UI/TechLevels/Progression_Archotech")
			}
		};
		ColorHistoricalBubble = new Color(0.42f, 0.44f, 0.5f, 0.7f);
		ColorHistoricalIcon = new Color(0.5f, 0.52f, 0.58f, 0.85f);
		ColorHistoricalLabel = new Color(0.62f, 0.64f, 0.7f, 0.85f);
		AllTechLevels = (
			from TechLevel tl in Enum.GetValues(typeof(TechLevel))
			where tl != TechLevel.Undefined
			select tl).ToList();
		ColorBoxBackground = new ColorInt(38, 36, 36).ToColor;
		ColorGraphBackground = new ColorInt(15, 20, 26).ToColor;
		ColorAnomalyBackground = new ColorInt(45, 25, 25).ToColor;
		ColorVGEBackground = new ColorInt(25, 45, 45).ToColor;
		ColorEdgeFinished = new ColorInt(95, 99, 102).ToColor;
		ColorEdgeUnfinished = new ColorInt(95, 99, 102).ToColor;
		ColorNodeDot = new ColorInt(95, 99, 102).ToColor;
		ColorNodeMinimized = new ColorInt(95, 99, 102).ToColor;
		ColorNodeCollapsedOpened = new ColorInt(118, 82, 82).ToColor;
		ColorBubbleProgress = new ColorInt(125, 183, 96).ToColor;
		ColorTechLevelTab = new ColorInt(29, 34, 38).ToColor;
		ColorTechLevelTabSelected = new ColorInt(89, 94, 98).ToColor;
		ColorLeftBarBackground = new ColorInt(73, 78, 96).ToColor;
		ColorNodeStateSummary = new Color(1f, 1f, 1f, 0.42f);
		ColorQueueGroupTie = new ColorInt(120, 140, 175).ToColor;
		ColorQueueGroupHeader = new ColorInt(150, 175, 215).ToColor;
		ColorQueueCurrentRow = new ColorInt(92, 74, 40).ToColor;
		pendingFastForward = false;
		hintQueue = new List<string>();
		hintStartTime = -1f;
		tutorialEndTime = -1f;
		isHiddenCache = new bool[1000];
		isCollapsedCache = new bool[1000];
		hubFactorCache = new float[1000];
		weightCache = new float[1000];
		radiusCache = new float[1000];
		pX = new float[1000];
		pY = new float[1000];
		centerForceBaseCache = new float[1000];
		parentCountCache = new int[1000];
		invMassCache = new float[1000];
		currentEra = TechLevel.Undefined;
		currentBgColor = new ColorInt(15, 20, 26).ToColor;
		cachedCameraOffsets = new Dictionary<string, Vector2>();
		ColorSearchResultsBg = new ColorInt(28, 29, 32).ToColor;
		ColorSearchResultSelected = new ColorInt(70, 92, 68).ToColor;
		ColorSearchResultHover = new ColorInt(58, 60, 66).ToColor;
		ColorSearchResultCost = new ColorInt(150, 170, 200).ToColor;
		sessionInitialized = false;
		cachedUnlockedDefs = new Dictionary<ResearchProjectDef, List<Def>>();
		projInfoCache = new Dictionary<ResearchProjectDef, CachedProjInfo>();
		cachedCustomTextures = new Dictionary<string, Texture2D>();
		texGradient = new Texture2D(1, 2);
		texGradient.SetPixels(new Color[2] { Color.black, Color.white });
		texGradient.Apply();
		if (ModsConfig.IsActive("vanillaexpanded.gravship"))
		{
			gravtechType = AccessTools.TypeByName("VanillaGravshipExpanded.World_ExposeData_Patch");
			if (gravtechType != null)
			{
				currentGravtechProjectField = AccessTools.Field(gravtechType, "currentGravtechProject");
			}
			else
			{
				Log.Error("Failed to find currentGravtechProject in VanillaGravshipExpanded.World_ExposeData_Patch");
			}
		}
	}

	private static bool HasAccessToAnomalyTab()
	{
		if (Find.Anomaly.HighestLevelReached <= 0)
		{
			if (!Find.Anomaly.GenerateMonolith)
			{
				return Find.Storyteller.difficulty.AnomalyPlaystyleDef.enableAnomalyContent;
			}

			return false;
		}

		return true;
	}

	public static void ResetSession()
	{
		currentEra = TechLevel.Undefined;
		cachedCameraOffsets.Clear();
		sessionInitialized = false;
		hintQueue.Clear();
		hintStartTime = -1f;
		tutorialEndTime = -1f;
	}

	public override void SetInitialSizeAndPosition()
	{
		base.SetInitialSizeAndPosition();
		if (isFullscreen)
		{
			windowRect = new Rect(0f, 0f, UI.screenWidth, UI.screenHeight);
		}
	}

	private string GetCacheKey(ResearchNode node)
	{
		if (!node.isGroupNode)
		{
			if (!node.isHistorical)
			{
				if (!node.isPhantom)
				{
					return GetCacheKey(node.def);
				}

				return $"phantom_{(int)node.phantomEra}_{(int)currentEra}";
			}

			return $"hist_{node.def.defName}_{(int)currentEra}";
		}

		return $"group_{node.groupNodeDef.defName}_{(int)currentEra}";
	}

	private string GetCacheKey(ResearchProjectDef def)
	{
		return $"{def.defName}_{currentEra}";
	}

	private static List<Def> GetCachedUnlockedDefs(ResearchProjectDef proj)
	{
		if (!cachedUnlockedDefs.TryGetValue(proj, out var value))
		{
			try
			{
				value = proj.UnlockedDefs.ToList();
			}
			catch (Exception ex)
			{
				Log.ErrorOnce("[FIP.Progression] Failed to get unlocked defs for " + proj.defName + ". This project is likely broken by a mod conflict: " + ex, proj.defName.GetHashCode());
				value = new List<Def>();
			}

			cachedUnlockedDefs[proj] = value;
		}

		return value;
	}

	private static bool IsCollapsedOpenedNode(ResearchNode node)
	{
		if (node != null && !node.isPhantom && !node.isGroupNode && node.state == NodeState.Minimized)
		{
			return State.openedNodes?.Contains(node.def.defName) ?? false;
		}

		return false;
	}

	private static bool ShouldTintCollapsedOpenedNode(ResearchNode node)
	{
		if (FIPProgressionMod.settings.makeRecollapsedNodesRed)
		{
			return IsCollapsedOpenedNode(node);
		}

		return false;
	}

	private static bool ShouldExemptFromAutoOpen(ResearchNode node)
	{
		if (FIPProgressionMod.settings.exemptRecollapsedNodesFromAutoOpen)
		{
			return IsCollapsedOpenedNode(node);
		}

		return false;
	}

	private static bool WasEverOpened(ResearchNode node)
	{
		if (node != null && !node.isPhantom && !node.isGroupNode)
		{
			return State.openedNodes?.Contains(node.def.defName) ?? false;
		}

		return false;
	}

	private static Texture2D GetCachedCustomTexture(string texPath)
	{
		if (!cachedCustomTextures.TryGetValue(texPath, out var value))
		{
			value = ContentFinder<Texture2D>.Get(texPath);
			cachedCustomTextures[texPath] = value;
		}

		return value;
	}

	private static string BuildNodeSubLabel(ResearchNode node)
	{
		TaggedString taggedString = "FIPProgression_Points".Translate(node.def.Cost);
		if (node.isFoundation)
		{
			return taggedString + "\n" + "FIPProgression_Foundation".Translate();
		}

		if (node.isEmergence)
		{
			return taggedString + "\n" + "FIPProgression_Emergence".Translate();
		}

		return taggedString;
	}

	private static CachedProjInfo GetProjInfo(ResearchProjectDef def)
	{
		if (!projInfoCache.TryGetValue(def, out var value))
		{
			value = new CachedProjInfo();
			ResearchIconExtension modExtension = def.GetModExtension<ResearchIconExtension>();
			if (modExtension != null)
			{
				if (!modExtension.texPath.NullOrEmpty())
				{
					value.hasCustomIcon = true;
					value.customTex = GetCachedCustomTexture(modExtension.texPath);
				}

				if (!modExtension.markerTexPath.NullOrEmpty())
				{
					value.markerTex = GetCachedCustomTexture(modExtension.markerTexPath);
				}
			}

			EmergenceExtension modExtension2 = def.GetModExtension<EmergenceExtension>();
			if (modExtension2 != null)
			{
				value.hasEmergence = true;
				value.emergenceLevel = modExtension2.targetLevel;
			}

			List<Def> list = GetCachedUnlockedDefs(def);
			if (list.Count > 0)
			{
				value.iconDef = list[0];
			}

			projInfoCache[def] = value;
		}

		return value;
	}

	private (List<ResearchProjectDef> all, int finished) GetTopBarData(TechLevel techLevel)
	{
		if (topBarCacheStateHash != lastStateCheckHash)
		{
			topBarDataCache.Clear();
			topBarCacheStateHash = lastStateCheckHash;
		}

		if (!topBarDataCache.TryGetValue(techLevel, out (List<ResearchProjectDef>, int) value))
		{
			List<ResearchProjectDef> list = DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => (techLevel == TechLevel.Undefined || x.techLevel == techLevel || (x.techLevel == TechLevel.Undefined && techLevel == Faction.OfPlayer.def.techLevel)) && x.tab == base.CurTab && !x.HasModExtension<EmergenceExtension>()).ToList();
			value = (list, list.Count((ResearchProjectDef x) => x.IsFinished));
			topBarDataCache[techLevel] = value;
		}

		return value;
	}

	private List<ResearchProjectDef> GetActiveProjectsCached(ResearchTabDef tab)
	{
		if (!activeProjectsCacheDirty)
		{
			return activeProjectsCache;
		}

		activeProjectsCache = GetActiveProjectsForTab(tab);
		activeProjectsCacheDirty = false;
		return activeProjectsCache;
	}

	private List<ResearchProjectDef> GetActiveProjectsForTab(ResearchTabDef tab)
	{
		List<ResearchProjectDef> list = new List<ResearchProjectDef>();
		if (tab == DefsOf.Anomaly)
		{
			if (Find.ResearchManager.CurrentAnomalyKnowledgeProjects != null)
			{
				foreach (ResearchManager.KnowledgeCategoryProject currentAnomalyKnowledgeProject in Find.ResearchManager.CurrentAnomalyKnowledgeProjects)
				{
					if (currentAnomalyKnowledgeProject.project != null)
					{
						list.Add(currentAnomalyKnowledgeProject.project);
					}
				}
			}
		}
		else if (tab == DefsOf.VGE_Gravtech)
		{
			ResearchProjectDef researchProjectDef = (ResearchProjectDef)(currentGravtechProjectField?.GetValue(null));
			if (researchProjectDef != null)
			{
				list.Add(researchProjectDef);
			}
		}
		else if (Find.ResearchManager.currentProj != null && Find.ResearchManager.currentProj.tab == tab)
		{
			list.Add(Find.ResearchManager.currentProj);
		}

		return list;
	}

	private void CollapseNode(ResearchNode node)
	{
		if (node != null && !node.isGroupNode && !node.isPhantom)
		{
			node.state = NodeState.Minimized;
			State.nodeStates[node.def.defName] = node.state;
			if (State.snoozedNodes == null)
			{
				State.snoozedNodes = new HashSet<string>();
			}

			State.snoozedNodes.Add(node.def.defName);
			node.RefreshRecollapsed();
			node.velocity = Vector2.zero;
			physicsTemperature = Mathf.Max(physicsTemperature, 100f);
			DefsOf.FIPProgression_CollapsingNode.PlayOneShotOnCamera();
		}
	}

	public override void PreOpen()
	{
		Startup.Collapse();
		base.PreOpen();
		if (base.CurTab == null)
		{
			base.CurTab = DefsOf.Main;
		}

		lastCurTab = base.CurTab;
		if (!sessionInitialized)
		{
			currentEra = TechLevel.Undefined;
			sessionInitialized = true;
			nodes.Clear();
			edges.Clear();
			godModeStateSnapshot = null;
			selectedNode = null;
			selectedProject = null;
			selectionLocked = false;
			lastStateCheckHash = -1;
			topBarDataCache.Clear();
			topBarCacheStateHash = -1;
			activeProjectsCache = null;
			activeProjectsCacheDirty = true;
			descHeightCache.Clear();
			cachedErasWithProjects = null;
			lastErasTab = null;
			lastFilterText = "";
			base.quickSearchWidget.Reset();
			lastSearchTypingTime = 0f;
			searchPending = false;
			prevPanelWidth = 0f;
			physicsTemperature = 0f;
			fastForwardTicks = 0;
			zoom = 1f;
		}

		InitPhysics(instant: true);
		if (pendingFastForward)
		{
			pendingFastForward = false;
			FastForwardPhysics(reinit: false);
		}
	}

	public void ForceEra(TechLevel era, bool fastForward = false)
	{
		currentEra = era;
		selectionLocked = false;
		selectedNode = null;
		selectedProject = null;
		zoom = 1f;
		if (fastForward)
		{
			FastForwardPhysics();
		}
		else
		{
			InitPhysics(instant: true);
		}
	}

	public void FastForwardPhysics(bool reinit = true)
	{
		if (reinit)
		{
			InitPhysics();
		}

		physicsTemperature = Mathf.Max(physicsTemperature, 200f);
		fastForwardTicks = 8000;
		fastForwardQuietTicks = 0;
		layoutActiveCount = nodes.Count((ResearchNode n) => n.state != NodeState.Hidden);
	}

	public static void RequestFastForward()
	{
		MainTabWindow_FIPProgression mainTabWindow_FIPProgression = Find.WindowStack?.WindowOfType<MainTabWindow_FIPProgression>();
		if (mainTabWindow_FIPProgression != null)
		{
			mainTabWindow_FIPProgression.FastForwardPhysics();
		}
		else
		{
			pendingFastForward = true;
		}
	}

	public void InitPhysics(bool instant = false)
	{
		layoutTicksRemaining = 0;
		pendingCameraFit = false;
		ResearchProjectDef previouslySelectedDef = selectedNode?.def;
		float num = 350f;
		float num2 = 50f;
		foreach (ResearchNode node in nodes)
		{
			if ((!node.isPhantom || node.isHistorical) && node.cachedKey != null)
			{
				if (node.state == NodeState.Hidden)
				{
					State.nodePositions.Remove(node.cachedKey);
				}
				else
				{
					State.nodePositions[node.cachedKey] = node.pos;
				}
			}
		}

		nodes.Clear();
		edges.Clear();
		foreach (ResearchProjectDef item6 in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
		{
			if (item6.tab != base.CurTab || (base.CurTab == DefsOf.Main && currentEra != TechLevel.Undefined && item6.techLevel != currentEra))
			{
				continue;
			}

			string key = $"{item6.defName}_{currentEra}";
			if (!GodModeReveal && FIPProgressionMod.settings.restrictViewingFutureProjects && !item6.IsFinished && !item6.PrerequisitesCompleted)
			{
				State.nodePositions.Remove(key);
				continue;
			}

			ResearchNode researchNode = new ResearchNode
			{
				def = item6
			};
			researchNode.isFoundation = item6.IsFoundation();
			researchNode.isEmergence = item6.HasModExtension<EmergenceExtension>();
			researchNode.isAnchor = State.anchoredNodes.Contains(item6.defName);
			if (researchNode.isAnchor && !State.anchorPositions.TryGetValue(item6.defName, out researchNode.anchorPosition))
			{
				State.nodePositions.TryGetValue(key, out researchNode.anchorPosition);
				State.anchorPositions[item6.defName] = researchNode.anchorPosition;
			}

			researchNode.customScale = (State.nodeScales.TryGetValue(item6.defName, out var value) ? value : 1f);
			researchNode.state = GetNodeState(item6);
			researchNode.cachedSearchTerms = new List<string>
			{
				(item6.label ?? item6.defName ?? "").ToLowerInvariant()
			};
			List<Def> list = GetCachedUnlockedDefs(item6);
			for (int i = 0; i < list.Count; i++)
			{
				researchNode.cachedSearchTerms.Add((list[i].label ?? list[i].defName ?? "").ToLowerInvariant());
			}

			if (researchNode.state == NodeState.Hidden)
			{
				State.nodePositions.Remove(key);
			}

			researchNode.isFinishedCache = item6.IsFinished;
			researchNode.canStartNowCache = item6.CanStartNow;
			researchNode.isLockedCache = !researchNode.canStartNowCache && !researchNode.isFinishedCache;
			researchNode.cachedSubLabel = BuildNodeSubLabel(researchNode);
			if (State.nodePositions.TryGetValue(key, out var value2))
			{
				researchNode.pos = value2;
			}
			else
			{
				Vector2 vector = Vector2.zero;
				int num3 = 0;
				if (item6.prerequisites != null)
				{
					foreach (ResearchProjectDef prerequisite in item6.prerequisites)
					{
						if (State.nodePositions.TryGetValue(GetCacheKey(prerequisite), out var value3))
						{
							vector += value3;
							num3++;
						}
					}
				}

				if (num3 > 0)
				{
					vector /= (float)num3;
				}
				else
				{
					vector = new Vector2((float)(int)(item6.techLevel - currentEra) * num, 0f);
				}

				researchNode.pos = vector + new Vector2(Rand.Range(0f - num2, num2), Rand.Range(0f - num2, num2));
				State.nodePositions[GetCacheKey(item6)] = researchNode.pos;
			}

			researchNode.drawPos = researchNode.pos;
			nodes.Add(researchNode);
			researchNode.nodeIndex = nodes.Count - 1;
			researchNode.cachedKey = (researchNode.isPhantom ? $"phantom_{(int)researchNode.phantomEra}_{(int)currentEra}" : $"{item6.defName}_{currentEra}");
		}

		foreach (ResearchNode node2 in nodes)
		{
			node2.edgeCount = 0;
			node2.childCount = 0;
			node2.nodeEdges.Clear();
		}

		foreach (ResearchNode node3 in nodes)
		{
			if (node3.isPhantom || node3.def.prerequisites == null)
			{
				continue;
			}

			foreach (ResearchProjectDef prereq in node3.def.prerequisites)
			{
				ResearchNode researchNode2 = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && n.def == prereq);
				if (researchNode2 != null)
				{
					ResearchEdge item = new ResearchEdge
					{
						from = researchNode2,
						to = node3
					};
					edges.Add(item);
					researchNode2.nodeEdges.Add(item);
					node3.nodeEdges.Add(item);
					researchNode2.edgeCount++;
					researchNode2.childCount++;
					node3.edgeCount++;
					researchNode2.connectedNodes.Add(node3);
					node3.connectedNodes.Add(researchNode2);
				}
			}
		}

		int count = nodes.Count;
		HashSet<GroupNodeDef> hashSet = new HashSet<GroupNodeDef>();
		for (int num4 = 0; num4 < count; num4++)
		{
			ResearchNode researchNode3 = nodes[num4];
			if (researchNode3.isPhantom || researchNode3.isGroupNode || researchNode3.def == null)
			{
				continue;
			}

			GroupParentExtension modExtension = researchNode3.def.GetModExtension<GroupParentExtension>();
			if (modExtension?.groupNode != null)
			{
				GroupNodeDef groupNode = modExtension.groupNode;
				if (groupNode.tab == null || groupNode.tab == base.CurTab)
				{
					hashSet.Add(groupNode);
				}
			}
		}

		Queue<GroupNodeDef> queue = new Queue<GroupNodeDef>(hashSet);
		while (queue.Count > 0)
		{
			GroupNodeDef groupNodeDef = queue.Dequeue();
			if (groupNodeDef.groupPrerequisites == null)
			{
				continue;
			}

			foreach (GroupNodeDef groupPrerequisite in groupNodeDef.groupPrerequisites)
			{
				if ((groupPrerequisite.tab == null || groupPrerequisite.tab == base.CurTab) && hashSet.Add(groupPrerequisite))
				{
					queue.Enqueue(groupPrerequisite);
				}
			}
		}

		Dictionary<GroupNodeDef, ResearchNode> dictionary = new Dictionary<GroupNodeDef, ResearchNode>();
		foreach (GroupNodeDef item7 in hashSet)
		{
			ResearchNode researchNode4 = new ResearchNode
			{
				isGroupNode = true,
				groupNodeDef = item7,
				state = NodeState.Minimized
			};
			researchNode4.cachedKey = $"group_{item7.defName}_{(int)currentEra}";
			researchNode4.pos = (State.nodePositions.TryGetValue(researchNode4.cachedKey, out var value4) ? value4 : new Vector2(Rand.Range(-150f, 150f), Rand.Range(-150f, 150f)));
			researchNode4.drawPos = researchNode4.pos;
			dictionary[item7] = researchNode4;
			nodes.Add(researchNode4);
			researchNode4.nodeIndex = nodes.Count - 1;
		}

		for (int num5 = 0; num5 < count; num5++)
		{
			ResearchNode researchNode5 = nodes[num5];
			if (researchNode5.isPhantom || researchNode5.isGroupNode || researchNode5.def == null)
			{
				continue;
			}

			GroupParentExtension modExtension2 = researchNode5.def.GetModExtension<GroupParentExtension>();
			if (modExtension2?.groupNode != null)
			{
				GroupNodeDef groupNode2 = modExtension2.groupNode;
				if (dictionary.TryGetValue(groupNode2, out var value5))
				{
					ResearchEdge item2 = new ResearchEdge
					{
						from = value5,
						to = researchNode5,
						isGroupEdge = true
					};
					edges.Add(item2);
					value5.nodeEdges.Add(item2);
					researchNode5.nodeEdges.Add(item2);
					value5.edgeCount++;
					value5.childCount++;
					researchNode5.edgeCount++;
					value5.connectedNodes.Add(researchNode5);
					researchNode5.connectedNodes.Add(value5);
				}
			}
		}

		foreach (ResearchNode value12 in dictionary.Values)
		{
			if (value12.groupNodeDef.prerequisites != null)
			{
				foreach (ResearchProjectDef prereq2 in value12.groupNodeDef.prerequisites)
				{
					ResearchNode researchNode6 = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && !n.isGroupNode && n.def == prereq2);
					if (researchNode6 != null)
					{
						ResearchEdge item3 = new ResearchEdge
						{
							from = researchNode6,
							to = value12,
							isGroupEdge = true
						};
						edges.Add(item3);
						researchNode6.nodeEdges.Add(item3);
						value12.nodeEdges.Add(item3);
						researchNode6.edgeCount++;
						researchNode6.childCount++;
						value12.edgeCount++;
						researchNode6.connectedNodes.Add(value12);
						value12.connectedNodes.Add(researchNode6);
					}
				}
			}

			if (value12.groupNodeDef.groupPrerequisites == null)
			{
				continue;
			}

			foreach (GroupNodeDef groupPrerequisite2 in value12.groupNodeDef.groupPrerequisites)
			{
				if (dictionary.TryGetValue(groupPrerequisite2, out var value6))
				{
					ResearchEdge item4 = new ResearchEdge
					{
						from = value6,
						to = value12,
						isGroupEdge = true
					};
					edges.Add(item4);
					value6.nodeEdges.Add(item4);
					value12.nodeEdges.Add(item4);
					value6.edgeCount++;
					value6.childCount++;
					value12.edgeCount++;
					value6.connectedNodes.Add(value12);
					value12.connectedNodes.Add(value6);
				}
			}
		}

		foreach (ResearchNode item8 in nodes.Where((ResearchNode n) => n.isGroupNode))
		{
			if (!HasVisibleResearch(item8, new HashSet<ResearchNode>()))
			{
				item8.state = NodeState.Hidden;
			}
		}

		if (base.CurTab == DefsOf.Main && currentEra != TechLevel.Undefined)
		{
			phantomEdgeSet.Clear();
			Dictionary<TechLevel, ResearchNode> dictionary2 = new Dictionary<TechLevel, ResearchNode>();
			Dictionary<ResearchProjectDef, ResearchNode> dictionary3 = new Dictionary<ResearchProjectDef, ResearchNode>();
			Dictionary<TechLevel, int> dictionary4 = new Dictionary<TechLevel, int>();
			bool showHistoricalPrerequisites = FIPProgressionMod.settings.showHistoricalPrerequisites;
			int count2 = nodes.Count;
			for (int num6 = 0; num6 < count2; num6++)
			{
				ResearchNode researchNode7 = nodes[num6];
				if (researchNode7.isPhantom)
				{
					continue;
				}

				List<ResearchProjectDef> list2 = null;
				if (researchNode7.isGroupNode && researchNode7.groupNodeDef.prerequisites != null)
				{
					list2 = researchNode7.groupNodeDef.prerequisites;
				}
				else if (researchNode7.def != null && researchNode7.def.prerequisites != null)
				{
					list2 = researchNode7.def.prerequisites;
				}

				if (list2 == null)
				{
					continue;
				}

				foreach (ResearchProjectDef item9 in list2)
				{
					if (item9.techLevel == currentEra || item9.techLevel == TechLevel.Undefined)
					{
						continue;
					}

					TechLevel techLevel = item9.techLevel;
					if (!dictionary2.TryGetValue(techLevel, out var value7))
					{
						value7 = new ResearchNode
						{
							isPhantom = true,
							phantomEra = techLevel,
							state = NodeState.Minimized,
							isFoundation = false,
							isEmergence = false
						};
						value7.cachedKey = $"phantom_{(int)techLevel}_{(int)currentEra}";
						if (State.nodePositions.TryGetValue(value7.cachedKey, out var value8))
						{
							value7.pos = value8;
						}
						else
						{
							value7.pos = new Vector2((float)(int)(techLevel - currentEra) * num, 0f);
						}

						value7.drawPos = value7.pos;
						dictionary2[techLevel] = value7;
						nodes.Add(value7);
						value7.nodeIndex = nodes.Count - 1;
					}

					ResearchNode researchNode8 = value7;
					if (showHistoricalPrerequisites)
					{
						if (!dictionary3.TryGetValue(item9, out var value9))
						{
							value9 = new ResearchNode
							{
								def = item9,
								isPhantom = true,
								isHistorical = true,
								phantomEra = techLevel,
								state = NodeState.Minimized,
								isFoundation = false,
								isEmergence = false
							};
							value9.cachedKey = $"hist_{item9.defName}_{(int)currentEra}";
							value9.isFinishedCache = item9.IsFinished;
							value9.canStartNowCache = false;
							value9.isLockedCache = false;
							value9.matchesSearchCache = true;
							value9.cachedSearchTerms = new List<string>
							{
								item9.label.ToLower()
							};
							dictionary4.TryGetValue(techLevel, out var value10);
							dictionary4[techLevel] = value10 + 1;
							if (State.nodePositions.TryGetValue(value9.cachedKey, out var value11))
							{
								value9.pos = value11;
							}
							else
							{
								float f = (float)value10 * 2.39996f;
								float num7 = 110f + 30f * Mathf.Sqrt(value10);
								value9.pos = value7.pos + new Vector2(Mathf.Cos(f) * num7, Mathf.Sin(f) * num7);
							}

							value9.drawPos = value9.pos;
							dictionary3[item9] = value9;
							nodes.Add(value9);
							value9.nodeIndex = nodes.Count - 1;
							LinkPhantomEdge(value7, value9);
						}

						researchNode8 = value9;
					}

					LinkPhantomEdge(researchNode8, researchNode7);
				}
			}
		}

		for (int num8 = 0; num8 < nodes.Count; num8++)
		{
			nodes[num8].nodeIndex = num8;
		}

		adjacencyMatrixFlat = new bool[nodes.Count * nodes.Count];
		foreach (ResearchEdge edge in edges)
		{
			adjacencyMatrixFlat[edge.from.nodeIndex * nodes.Count + edge.to.nodeIndex] = true;
			adjacencyMatrixFlat[edge.to.nodeIndex * nodes.Count + edge.from.nodeIndex] = true;
		}

		foreach (ResearchNode node4 in nodes)
		{
			node4.cachedMass = 1f + Mathf.Pow(node4.edgeCount, 1.2f) * 0.5f;
			node4.cachedPhase = StableAngle(node4.cachedKey);
		}

		RefreshExpandedChildCounts();
		AssignChildSlots();
		string item5 = string.Format("{0}_{1}_{2}_v8", base.CurTab?.defName, (int)currentEra, ResearchNode.DynamicScalingMode ? "dynamic" : "classic");
		bool flag = State.seededLayoutKeys.Contains(item5);
		if (!flag)
		{
			SeedHierarchicalPositions();
			State.seededLayoutKeys.Add(item5);
		}

		ResearchNode researchNode9 = nodes.FirstOrDefault((ResearchNode n) => n.isPhantom && !n.isHistorical);
		if (researchNode9 == null)
		{
			researchNode9 = (
				from n in nodes
				where !n.isPhantom && !n.isGroupNode && n.def.IsFinished
				orderby n.def.prerequisites?.Count ?? 0
				select n).FirstOrDefault();
		}

		if (researchNode9 == null)
		{
			researchNode9 = (
				from n in nodes
				where !n.isPhantom && !n.isGroupNode
				orderby n.def.prerequisites?.Count ?? 0
				select n).FirstOrDefault();
		}

		if (previouslySelectedDef != null)
		{
			selectedNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && n.def == previouslySelectedDef);
		}

		if (selectedNode == null && selectedProject != null)
		{
			selectedNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && n.def == selectedProject);
		}
		else if (selectedNode == null && Find.ResearchManager.currentProj != null)
		{
			selectedNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && n.def == Find.ResearchManager.currentProj);
		}

		if (instant)
		{
			if (!flag)
			{
				InitPhysicsLayout();
				pendingCameraFit = true;
			}

			if (layoutTicksRemaining <= 0)
			{
				FitInitialCamera();
			}
		}

		UpdateCustomSearch();
	}

	private void FitInitialCamera()
	{
		string key = $"{base.CurTab.defName}_{currentEra}_{GodModeReveal}";
		if (cachedCameraOffsets.TryGetValue(key, out var value))
		{
			cameraOffset = value;
			if (nodes.Any())
			{
				Vector2 vector = new Vector2(nodes.Min((ResearchNode n) => n.pos.x), nodes.Min((ResearchNode n) => n.pos.y));
				Vector2 vector2 = new Vector2(nodes.Max((ResearchNode n) => n.pos.x), nodes.Max((ResearchNode n) => n.pos.y));
				if (!new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y).ExpandedBy(1000f).Contains(-cameraOffset))
				{
					cameraOffset = ComputeCentroidOffset();
					cachedCameraOffsets[key] = cameraOffset;
				}
			}
		}
		else
		{
			cameraOffset = ComputeCentroidOffset();
			cachedCameraOffsets[key] = cameraOffset;
		}
	}

	private static void SeedRootPositions(List<ResearchNode> roots)
	{
		if (roots.Count == 1)
		{
			roots[0].pos = Vector2.zero;
		}
		else if (!ResearchNode.DynamicScalingMode)
		{
			float num = 910f * Mathf.Sqrt(roots.Count);
			for (int i = 0; i < roots.Count; i++)
			{
				float f = (float)i / (float)roots.Count * MathF.PI * 2f;
				roots[i].pos = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num;
			}
		}
		else
		{
			for (int j = 0; j < roots.Count; j++)
			{
				float num2 = 380f * Mathf.Sqrt(j);
				float f2 = (float)j * 2.3999631f;
				roots[j].pos = new Vector2(Mathf.Cos(f2), Mathf.Sin(f2)) * num2;
			}
		}
	}

	private void SeedHierarchicalPositions()
	{
		List<ResearchNode> list = nodes.Where((ResearchNode n) => !n.isPhantom && !n.isGroupNode).ToList();
		HashSet<ResearchNode> hashSet = new HashSet<ResearchNode>(list);
		Dictionary<ResearchNode, int> parentCounts = new Dictionary<ResearchNode, int>(list.Count);
		foreach (ResearchNode item in list)
		{
			int num = 0;
			foreach (ResearchEdge nodeEdge in item.nodeEdges)
			{
				if (nodeEdge.to == item && hashSet.Contains(nodeEdge.from))
				{
					num++;
				}
			}

			parentCounts[item] = num;
		}

		List<ResearchNode> list2 = (ResearchNode.DynamicScalingMode ? list.Where((ResearchNode n) => parentCounts[n] == 0).ToList() : list.Where((ResearchNode n) => n.isFoundation).ToList());
		if (list2.Count == 0)
		{
			list2 = list.Where((ResearchNode n) => parentCounts[n] == 0).ToList();
		}

		if (list2.Count == 0)
		{
			return;
		}

		SeedRootPositions(list2);
		HashSet<ResearchNode> hashSet2 = new HashSet<ResearchNode>(list2);
		HashSet<ResearchNode> hashSet3 = new HashSet<ResearchNode>();
		Dictionary<ResearchNode, int> dictionary = new Dictionary<ResearchNode, int>();
		foreach (ResearchNode item2 in list)
		{
			if (hashSet2.Contains(item2))
			{
				hashSet3.Add(item2);
			}
			else
			{
				dictionary[item2] = parentCounts[item2];
			}
		}

		Queue<ResearchNode> queue = new Queue<ResearchNode>(list2);
		while (queue.Count > 0)
		{
			ResearchNode researchNode = queue.Dequeue();
			foreach (ResearchEdge nodeEdge2 in researchNode.nodeEdges)
			{
				if (nodeEdge2.from != researchNode)
				{
					continue;
				}

				ResearchNode to = nodeEdge2.to;
				if (!hashSet.Contains(to) || hashSet3.Contains(to))
				{
					continue;
				}

				dictionary[to]--;
				if (dictionary[to] > 0)
				{
					continue;
				}

				Vector2 zero = Vector2.zero;
				int num2 = 0;
				foreach (ResearchEdge nodeEdge3 in to.nodeEdges)
				{
					if ((godModeStateSnapshot == null || nodeEdge3.to == to) && hashSet3.Contains(nodeEdge3.from))
					{
						zero += nodeEdge3.from.pos;
						num2++;
					}
				}

				if (num2 > 0)
				{
					zero /= (float)num2;
				}

				Vector2 flowerDirection = GetFlowerDirection(nodeEdge2, zero);
				to.pos = zero + flowerDirection * 260f + new Vector2(Rand.Range(-20f, 20f), Rand.Range(-20f, 20f));
				hashSet3.Add(to);
				queue.Enqueue(to);
			}
		}

		foreach (ResearchNode item3 in hashSet)
		{
			if (!hashSet3.Contains(item3))
			{
				item3.pos = new Vector2(Rand.Range(-200f, 200f), Rand.Range(-200f, 200f));
			}
		}

		foreach (ResearchNode node in nodes)
		{
			if (!node.isPhantom || node.isHistorical)
			{
				State.nodePositions[node.cachedKey] = node.pos;
			}
		}
	}

	private void AssignChildSlots()
	{
		foreach (ResearchNode parent in nodes)
		{
			List<ResearchEdge> list = (
				from e in parent.nodeEdges
				where e.@from == parent && e.to.state != NodeState.Hidden
				orderby e.to.cachedKey
				select e).ToList();
			int count = list.Count;
			for (int num = 0; num < count; num++)
			{
				list[num].childSlot = num;
				list[num].siblingCount = Mathf.Max(1, count);
			}
		}
	}

	private Vector2 GetFlowerDirection(ResearchEdge edge, Vector2 parentPos)
	{
		int num = Mathf.Max(1, edge.siblingCount);
		if (num == 1 && parentPos.sqrMagnitude > 1f)
		{
			return parentPos.normalized;
		}

		float f = edge.from.cachedPhase + MathF.PI * 2f * (float)edge.childSlot / (float)num;
		return new Vector2(Mathf.Cos(f), Mathf.Sin(f));
	}

	private static float StableAngle(string key)
	{
		uint num = 2166136261u;
		if (key != null)
		{
			for (int i = 0; i < key.Length; i++)
			{
				num ^= key[i];
				num *= 16777619;
			}
		}

		return (float)num / 4.2949673E+09f * MathF.PI * 2f;
	}

	private NodeState GetNodeState(ResearchProjectDef def)
	{
		if (!GodModeReveal)
		{
			if (def.IsHidden)
			{
				return NodeState.Hidden;
			}

			if (FIPProgressionMod.settings.restrictViewingFutureTechLevels && (int)def.techLevel > (int)Faction.OfPlayer.def.techLevel)
			{
				return NodeState.Hidden;
			}

			if (!def.IsFinished && !def.PrerequisitesCompleted)
			{
				return NodeState.Hidden;
			}

			if (def.HasModExtension<EmergenceExtension>())
			{
				if (!FIPProgressionMod.settings.enableEmergence)
				{
					return NodeState.Hidden;
				}

				if (FIPProgressionMod.settings.hideFinishedEmergenceNodes && def.IsFinished)
				{
					return NodeState.Hidden;
				}

				if ((int)def.techLevel < (int)State.startingScenarioTechLevel)
				{
					return NodeState.Hidden;
				}

				if ((int)def.GetModExtension<EmergenceExtension>().targetLevel <= (int)State.startingScenarioTechLevel)
				{
					return NodeState.Hidden;
				}

				if (def.techLevel != currentEra && currentEra != TechLevel.Undefined)
				{
					return NodeState.Hidden;
				}

				if (FIPProgressionMod.settings.advancementTiedTo == AdvancementType.EraCompletion && GetAdvancementProgressRaw(def.techLevel, DefsOf.Main, out var _, out var _) < 1f)
				{
					return NodeState.Hidden;
				}
			}
		}

		if (State.nodeStates.TryGetValue(def.defName, out var value))
		{
			return value;
		}

		if (def.IsFinished)
		{
			if (FIPProgressionMod.settings.neverCollapseFoundations && def.IsFoundation())
			{
				return NodeState.Expanded;
			}

			if (!FIPProgressionMod.settings.startCollapsed)
			{
				return NodeState.Expanded;
			}

			return NodeState.Minimized;
		}

		if (def.prerequisites.NullOrEmpty() && def.hiddenPrerequisites.NullOrEmpty() && !def.IsFinished)
		{
			if (FIPProgressionMod.settings.neverCollapseFoundations && def.IsFoundation())
			{
				return NodeState.Expanded;
			}

			return NodeState.Minimized;
		}

		if (def.PrerequisitesCompleted)
		{
			return NodeState.Dot;
		}

		return NodeState.Minimized;
	}

	private void InitPhysicsLayout()
	{
		physicsTemperature = 200f;
		layoutActiveCount = nodes.Count((ResearchNode n) => n.state != NodeState.Hidden);
		layoutTicksDone = 0;
		layoutTicksRemaining = ((layoutActiveCount != 0) ? 5000 : 0);
	}

	private void AdvanceLayoutSettle()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (layoutTicksRemaining > 0)
		{
			PhysicsTick(0.04f, ignoreSettings: true);
			layoutTicksRemaining--;
			layoutTicksDone++;
			if (layoutTicksDone > 150 && velocitySum / (float)layoutActiveCount < 0.001f)
			{
				layoutTicksRemaining = 0;
				break;
			}

			if (stopwatch.Elapsed.TotalMilliseconds >= 5.0)
			{
				break;
			}
		}

		if (layoutTicksRemaining > 0)
		{
			return;
		}

		physicsTemperature = 0f;
		foreach (ResearchNode node in nodes)
		{
			node.velocity = Vector2.zero;
			node.drawPos = node.pos;
			if (!node.isPhantom || node.isHistorical)
			{
				State.nodePositions[node.cachedKey] = node.pos;
			}
		}

		if (pendingCameraFit)
		{
			pendingCameraFit = false;
			FitInitialCamera();
		}
	}

	public override void WindowUpdate()
	{
		string text = base.quickSearchWidget.filter.Text;
		if (text != lastFilterText)
		{
			lastFilterText = text;
			if (string.IsNullOrEmpty(text))
			{
				searchPending = false;
				UpdateCustomSearch();
			}
			else
			{
				lastSearchTypingTime = Time.realtimeSinceStartup;
				searchPending = true;
			}
		}

		if (searchPending && Time.realtimeSinceStartup - lastSearchTypingTime >= 0.8f)
		{
			searchPending = false;
			UpdateCustomSearch();
		}

		if (autoOpenEnabled)
		{
			autoOpenTimer -= Time.deltaTime;
			if (autoOpenTimer <= 0f)
			{
				autoOpenTimer = FIPProgressionMod.settings.autoOpenRate;
				List<ResearchNode> list = nodes.Where((ResearchNode n) => IsAutoOpenCandidate(n) && !ShouldExemptFromAutoOpen(n)).ToList();
				if (list.Count > 0)
				{
					ResearchNode researchNode = list.RandomElement();
					researchNode.state = NodeState.Expanded;
					State.nodeStates[researchNode.def.defName] = NodeState.Expanded;
					State.snoozedNodes?.Remove(researchNode.def.defName);
					physicsTemperature = Mathf.Max(physicsTemperature, 100f);
					DefsOf.FIPProgression_ExpandingNode.PlayOneShotOnCamera();
				}
			}
		}

		if (lastCurTab != base.CurTab)
		{
			lastCurTab = base.CurTab;
			zoom = 1f;
			InitPhysics(instant: true);
		}

		bool godModeReveal = GodModeReveal;
		if (godModeReveal != lastGodMode)
		{
			lastGodMode = godModeReveal;
			OnGodModeChanged(godModeReveal);
		}

		if (selectedProject != null && (selectedNode == null || selectedNode.isGroupNode || selectedNode.isPhantom || selectedNode.def != selectedProject))
		{
			selectedNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && !n.isGroupNode && n.def == selectedProject);
		}
		else if (selectedNode != null && !selectedNode.isGroupNode && !selectedNode.isPhantom && selectedProject != selectedNode.def)
		{
			selectedProject = selectedNode.def;
		}

		int num = 0;
		List<ResearchProjectDef> allDefsListForReading = DefDatabase<ResearchProjectDef>.AllDefsListForReading;
		for (int num2 = 0; num2 < allDefsListForReading.Count; num2++)
		{
			if (allDefsListForReading[num2].IsFinished)
			{
				num++;
			}

			if (allDefsListForReading[num2].PrerequisitesCompleted)
			{
				num++;
			}
		}

		if (lastStateCheckHash != num)
		{
			if (lastStateCheckHash != -1)
			{
				InitPhysics();
				physicsTemperature = Mathf.Max(physicsTemperature, 100f);
			}

			lastStateCheckHash = num;
			foreach (ResearchNode node in nodes)
			{
				if (!node.isPhantom && !node.isGroupNode)
				{
					node.isFinishedCache = node.def.IsFinished;
					node.canStartNowCache = node.def.CanStartNow;
					node.isLockedCache = !node.canStartNowCache && !node.isFinishedCache;
				}
			}
		}

		currentBgColor = Color.Lerp(currentBgColor, (base.CurTab == DefsOf.Anomaly) ? ColorAnomalyBackground : ((base.CurTab == DefsOf.VGE_Gravtech) ? ColorVGEBackground : ColorGraphBackground), Time.deltaTime * 5f);
		if (wasDraggingNode && hasSignificantDrag)
		{
			physicsTemperature = Mathf.Max(physicsTemperature, 100f);
		}

		if (layoutTicksRemaining > 0)
		{
			AdvanceLayoutSettle();
			{
				foreach (ResearchNode node2 in nodes)
				{
					node2.drawPos = node2.pos;
				}

				return;
			}
		}

		bool flag = fastForwardTicks > 0;
		int num3 = ((!flag) ? 1 : Mathf.Min(400, fastForwardTicks));
		RefreshExpandedChildCounts();
		float dt = (flag ? 1f : Time.deltaTime);
		for (int num4 = 0; num4 < nodes.Count; num4++)
		{
			nodes[num4].UpdateSmoothedScale(dt);
		}

		Stopwatch stopwatch = (flag ? Stopwatch.StartNew() : null);
		for (int num5 = 0; num5 < num3; num5++)
		{
			PhysicsTick(0.02f, flag);
			if (flag)
			{
				fastForwardTicks--;
				int num6 = 8000 - fastForwardTicks;
				if (layoutActiveCount > 0 && velocitySum / (float)layoutActiveCount < 0.001f)
				{
					fastForwardQuietTicks++;
				}
				else
				{
					fastForwardQuietTicks = 0;
				}

				bool num7 = physicsTemperature < 0.02f;
				bool flag2 = num6 > 300 && fastForwardQuietTicks >= 120;
				if (num7 || flag2)
				{
					fastForwardTicks = 0;
					break;
				}

				if (stopwatch.Elapsed.TotalMilliseconds >= 24.0)
				{
					break;
				}
			}
		}

		foreach (ResearchNode node3 in nodes)
		{
			if (node3.isDragging)
			{
				node3.drawPos = node3.pos;
				node3.dampVelocity = Vector2.zero;
			}
			else
			{
				node3.drawPos = Vector2.SmoothDamp(node3.drawPos, node3.pos, ref node3.dampVelocity, 0.05f);
			}
		}

		if (!(physicsTemperature <= 0.5f))
		{
			return;
		}

		foreach (ResearchNode node4 in nodes)
		{
			node4.drawPos = node4.pos;
		}
	}

	private void OnGodModeChanged(bool godModeOn)
	{
		bool flag = false;
		if (godModeOn)
		{
			godModeStateSnapshot = new Dictionary<string, NodeState>(State.nodeStates);
			foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
			{
				if (item.tab == base.CurTab && (item.IsHidden || (FIPProgressionMod.settings.restrictViewingFutureTechLevels && (int)item.techLevel > (int)Faction.OfPlayer.def.techLevel) || (FIPProgressionMod.settings.restrictViewingFutureProjects && !item.IsFinished && !item.PrerequisitesCompleted) || item.HasModExtension<EmergenceExtension>()))
				{
					State.nodeStates[item.defName] = NodeState.Expanded;
					flag = true;
				}
			}
		}
		else
		{
			bool flag2 = true;
			if (base.CurTab == DefsOf.Anomaly)
			{
				flag2 = HasAccessToAnomalyTab();
			}
			else if (base.CurTab == DefsOf.VGE_Gravtech)
			{
				flag2 = DefsOf.VGE_Gravtech != null && DefsOf.BasicGravtech.IsFinished;
			}

			bool flag3 = true;
			if (base.CurTab == DefsOf.Main && currentEra != TechLevel.Undefined && FIPProgressionMod.settings.restrictResearchToTechLevel && (int)currentEra > (int)Faction.OfPlayer.def.techLevel)
			{
				flag3 = false;
			}

			if (!flag2 || !flag3)
			{
				base.CurTab = DefsOf.Main;
				lastCurTab = DefsOf.Main;
				currentEra = TechLevel.Undefined;
				selectionLocked = false;
				selectedNode = null;
				selectedProject = null;
				zoom = 1f;
				flag = true;
			}

			if (godModeStateSnapshot != null)
			{
				foreach (ResearchProjectDef item2 in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
				{
					if (item2.tab == base.CurTab && (item2.IsHidden || (FIPProgressionMod.settings.restrictViewingFutureTechLevels && (int)item2.techLevel > (int)Faction.OfPlayer.def.techLevel) || (FIPProgressionMod.settings.restrictViewingFutureProjects && !item2.IsFinished && !item2.PrerequisitesCompleted) || item2.HasModExtension<EmergenceExtension>()))
					{
						if (godModeStateSnapshot.TryGetValue(item2.defName, out var value))
						{
							State.nodeStates[item2.defName] = value;
						}
						else
						{
							State.nodeStates.Remove(item2.defName);
						}

						flag = true;
					}
				}

				godModeStateSnapshot = null;
			}
		}

		if (flag)
		{
			FastForwardPhysics();
		}
	}

	private void RefreshExpandedChildCounts()
	{
		for (int i = 0; i < nodes.Count; i++)
		{
			nodes[i].expandedChildCount = 0;
		}

		for (int j = 0; j < edges.Count; j++)
		{
			ResearchEdge researchEdge = edges[j];
			if (researchEdge.to.state == NodeState.Expanded)
			{
				researchEdge.from.expandedChildCount++;
			}
		}

		bool dynamicScalingMode = ResearchNode.DynamicScalingMode;
		for (int k = 0; k < nodes.Count; k++)
		{
			ResearchNode researchNode = nodes[k];
			researchNode.cachedWeight = 1f + Mathf.Sqrt(dynamicScalingMode ? researchNode.expandedChildCount : researchNode.childCount) * 0.5f;
			researchNode.RefreshRecollapsed();
		}
	}

	private void EnsureRepulsionBuffers(int nodeCount)
	{
		if (repSumX == null || repSumX.Length < nodeCount)
		{
			int num = (repAccStride = nodeCount + 200);
			repSumX = new float[num];
			repSumY = new float[num];
			repAccXFlat = new float[num * 16];
			repAccYFlat = new float[num * 16];
		}
	}

	private void ComputeRepulsionPartition(int p)
	{
		int num = tickNodeCount;
		int num2 = p * repAccStride;
		float[] array = repAccXFlat;
		float[] array2 = repAccYFlat;
		int num3 = 0;
		int num4 = 0;
		while (true)
		{
			if (num3 >= num4)
			{
				num3 = Interlocked.Add(ref repRowCursor, 8) - 8;
				if (num3 >= num)
				{
					break;
				}

				num4 = Mathf.Min(num3 + 8, num);
			}

			int num5 = num3++;
			if (isHiddenCache[num5])
			{
				continue;
			}

			float num6 = pX[num5];
			float num7 = pY[num5];
			bool num8 = isCollapsedCache[num5];
			float num9 = radiusCache[num5];
			float num10 = hubFactorCache[num5];
			float num11 = 24f * num10;
			float num12 = tickHubBufferSpan * num10;
			float num13 = (num8 ? 2f : 0.15f);
			float num14 = (num8 ? 0.15f : 1f);
			float num15 = tickBaseRep * weightCache[num5];
			int num16 = num5 * num;
			float num17 = 0f;
			float num18 = 0f;
			for (int i = num5 + 1; i < num; i++)
			{
				if (isHiddenCache[i])
				{
					continue;
				}

				float num19 = num6 - pX[i];
				float num20 = num7 - pY[i];
				float num21 = num19 * num19 + num20 * num20;
				if (!(num21 >= 1f))
				{
					int num22 = (num5 * 7919 + i) & 0x3FF;
					num19 = jitterNoise[num22];
					num20 = jitterNoise[(num22 + 512) & 0x3FF];
					if (num19 == 0f && num20 == 0f)
					{
						num19 = 0.01f;
					}

					num21 = num19 * num19 + num20 * num20;
				}

				float num23 = num15 * weightCache[i] / num21;
				if (adjacencyMatrixFlat[num16 + i])
				{
					num23 *= 0.4f;
				}

				float num24 = hubFactorCache[i];
				num23 *= 1f + num11 * num24;
				num23 *= (isCollapsedCache[i] ? num13 : num14);
				float num25 = num9 + radiusCache[i] + 34f + num12 * num24;
				if (num21 < num25 * num25)
				{
					float num26 = Mathf.Sqrt(num21);
					num23 += (num25 - num26) * 2000f / num26;
				}

				float num27 = num19 * num23;
				float num28 = num20 * num23;
				num17 += num27;
				num18 += num28;
				array[num2 + i] -= num27;
				array2[num2 + i] -= num28;
			}

			array[num2 + num5] += num17;
			array2[num2 + num5] += num18;
		}
	}

	private float ComputeNodeForces(int ni)
	{
		ResearchNode researchNode = nodes[ni];
		if (researchNode.isDragging || isHiddenCache[ni] || (researchNode.isPhantom && !researchNode.isHistorical))
		{
			researchNode.velocity = Vector2.zero;
			return 0f;
		}

		float num = pX[ni];
		float num2 = pY[ni];
		float num3 = repSumX[ni];
		float num4 = repSumY[ni];
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		int count = researchNode.nodeEdges.Count;
		for (int i = 0; i < count; i++)
		{
			ResearchEdge researchEdge = researchNode.nodeEdges[i];
			int nodeIndex = ((researchEdge.from == researchNode) ? researchEdge.to : researchEdge.from).nodeIndex;
			if (isHiddenCache[nodeIndex])
			{
				continue;
			}

			float num9 = pX[nodeIndex] - num;
			float num10 = pY[nodeIndex] - num2;
			float num11 = num9 * num9 + num10 * num10;
			if (!(num11 >= 100f))
			{
				continue;
			}

			float num12 = Mathf.Sqrt(num11);
			float num13 = 1f;
			bool flag = isCollapsedCache[researchEdge.from.nodeIndex];
			bool flag2 = isCollapsedCache[researchEdge.to.nodeIndex];
			if (flag2)
			{
				num13 = 30f;
			}
			else if (flag)
			{
				num13 = 6f;
			}

			float num14 = num12 / 155f * num13 * tickContForce;
			num5 += num9 * num14;
			num6 += num10 * num14;
			ResearchNode researchNode2 = researchEdge.from;
			ResearchNode to = researchEdge.to;
			float num15 = pX[researchNode2.nodeIndex];
			float num16 = pY[researchNode2.nodeIndex];
			Vector2 flowerDirection = GetFlowerDirection(researchEdge, new Vector2(num15, num16));
			float x = flowerDirection.x;
			float y = flowerDirection.y;
			float num17 = (researchEdge.isGroupEdge ? 330f : 275f);
			if (flag2)
			{
				num17 *= 0.85f;
			}
			else if (flag)
			{
				num17 *= 1.15f;
			}

			if (ResearchNode.DynamicScalingMode)
			{
				num17 += Mathf.Max(0f, radiusCache[researchNode2.nodeIndex] - 40f);
			}

			float num18 = num15 + x * num17;
			float num19 = num16 + y * num17;
			float num20 = 0.9f * tickContForce;
			if (researchNode == to)
			{
				float num21 = (num18 - num) * num20;
				float num22 = (num19 - num2) * num20;
				float num23 = (num - num15) * x + (num2 - num16) * y;
				if (num23 < num17 * 0.6f)
				{
					float num24 = (num17 * 0.6f - num23) * 3f * tickContForce;
					num21 += x * num24;
					num22 += y * num24;
				}

				num7 += num21;
				num8 += num22;
			}
			else if (researchNode == researchNode2)
			{
				num7 += (num - num18) * num20 * 0.15f;
				num8 += (num2 - num19) * num20 * 0.15f;
			}
		}

		int num25;
		if (base.CurTab != null && base.CurTab.defName == "Main" && researchNode.def != null && researchNode.def.researchViewX >= 9999f)
		{
			num25 = ((researchNode.def.researchViewY >= 9999f) ? 1 : 0);
			if (num25 != 0)
			{
				num7 = 0f;
				num8 = 0f;
			}
		}
		else
		{
			num25 = 0;
		}

		float num26 = num * num + num2 * num2;
		float num27 = 1f + Mathf.Max(0f, num26 - tickGraphRadiusBoundSq) / tickGraphRadiusBoundSq;
		float num28 = centerForceBaseCache[ni] * num27;
		float num29 = (0f - num) * num28;
		float num30 = (0f - num2) * num28;
		float num31 = 1f - hubFactorCache[ni];
		if (parentCountCache[ni] > 0 && num31 > 0f)
		{
			float num32 = tickGraphRadiusBound * 0.45f;
			if (num26 > 1f && num26 < num32 * num32)
			{
				float num33 = Mathf.Sqrt(num26);
				float num34 = (num32 - num33) * 0.25f * tickCenterForceMul * num31;
				num29 += num / num33 * num34;
				num30 += num2 / num33 * num34;
			}
		}

		float num35 = tickGraphRadiusBound * 1.8f;
		if (num26 > num35 * num35)
		{
			float num36 = Mathf.Sqrt(num26);
			float num37 = (num36 - num35) * 0.8f * tickCenterForceMul;
			num29 -= num / num36 * num37;
			num30 -= num2 / num36 * num37;
		}

		if (num25 != 0)
		{
			float num38 = (researchNode.def.researchViewX - 10000f - 250f) * 9f;
			float num39 = (researchNode.def.researchViewY - 10000f - 255f) * 7f;
			num29 *= 0.08f;
			num30 *= 0.08f;
			float num40 = 0.34f * tickCenterForceMul;
			num29 += (num38 - num) * num40;
			num30 += (num39 - num2) * num40;
		}
		else if (base.CurTab != null && base.CurTab.defName == "Main" && researchNode.def != null)
		{
			int num41 = EraBubbleColumn(researchNode.def.techLevel);
			if (num41 >= 0)
			{
				float num42 = Mathf.Clamp(tickGraphRadiusBound * 0.48f, 500f, 1450f);
				float num43 = ((float)num41 - 2.5f) * num42;
				num29 *= 0.15f;
				num30 *= 0.15f;
				float num44 = 0.16f * tickCenterForceMul;
				num29 += (num43 - num) * num44;
				num30 += (0f - num2) * num44 * 0.28f;
			}
		}

		if (researchNode.isAnchor)
		{
			num7 = (num8 = 0f);
			num29 = (researchNode.anchorPosition.x - num) * 3f;
			num30 = (researchNode.anchorPosition.y - num2) * 3f;
		}

		float num45 = num3 + num5 + num7 + num29;
		float num46 = num4 + num6 + num8 + num30;
		researchNode.lastRepulsionForce = new Vector2(num3, num4);
		researchNode.lastAttractionForce = new Vector2(num5, num6);
		researchNode.lastCenterForce = new Vector2(num29, num30);
		float x2 = researchNode.velocity.x;
		float y2 = researchNode.velocity.y;
		float num47 = invMassCache[ni];
		x2 = (x2 + num45 * num47 * tickDt) * 0.75f;
		y2 = (y2 + num46 * num47 * tickDt) * 0.75f;
		float num48 = x2 * x2 + y2 * y2;
		float num49 = physicsTemperature * physicsTemperature;
		if (num48 > num49)
		{
			float num50 = Mathf.Sqrt(num48);
			float num51 = physicsTemperature / num50;
			x2 *= num51;
			y2 *= num51;
			num48 = num49;
		}
		else if (num48 < 0.0025f && !tickIgnoreSettings)
		{
			x2 = 0f;
			y2 = 0f;
			num48 = 0f;
		}

		researchNode.velocity = new Vector2(x2, y2);
		return num48;
	}

	private static int EraBubbleColumn(TechLevel level)
	{
		switch (level)
		{
			case TechLevel.Animal:
			case TechLevel.Neolithic:
				return 0;
			case TechLevel.Medieval:
				return 1;
			case TechLevel.Industrial:
				return 2;
			case TechLevel.Spacer:
				return 3;
			case TechLevel.Ultra:
				return 4;
			case TechLevel.Archotech:
				return 5;
			default:
				return -1;
		}
	}

	private void PhysicsTick(float dt, bool ignoreSettings = false)
	{
		if (!FIPProgressionMod.settings.physicsEnabled && !ignoreSettings)
		{
			physicsTemperature = 0f;
			return;
		}

		if (physicsTemperature < 0.01f)
		{
			physicsTemperature = 0f;
			velocitySum = 0f;
			return;
		}

		velocitySum = 0f;
		int count = nodes.Count;
		float num = 500f * FIPProgressionMod.settings.spacingForceMultiplier;
		float num2 = num * num * 0.34f;
		float contractingForceMultiplier = FIPProgressionMod.settings.contractingForceMultiplier;
		float centerForceMultiplier = FIPProgressionMod.settings.centerForceMultiplier;
		float num3 = Mathf.Max(300f, Mathf.Sqrt(count) * 120f);
		float num4 = num3 * num3;
		float num5 = Mathf.Clamp(12000f / (float)Mathf.Max(1, count), 150f, 600f) - 34f;
		float num6 = 0.7142857f;
		bool dynamicScalingMode = ResearchNode.DynamicScalingMode;
		tickNodeCount = count;
		tickBaseRep = num2;
		tickContForce = contractingForceMultiplier;
		tickCenterForceMul = centerForceMultiplier;
		tickGraphRadiusBound = num3;
		tickGraphRadiusBoundSq = num4;
		tickHubBufferSpan = num5;
		tickDt = dt;
		tickIgnoreSettings = ignoreSettings;
		if (jitterNoise == null)
		{
			jitterNoise = new float[1024];
			for (int i = 0; i < 1024; i++)
			{
				jitterNoise[i] = Rand.Value - 0.5f;
			}
		}

		if (isHiddenCache.Length < count)
		{
			int num7 = count + 200;
			isHiddenCache = new bool[num7];
			isCollapsedCache = new bool[num7];
			hubFactorCache = new float[num7];
			weightCache = new float[num7];
			radiusCache = new float[num7];
			pX = new float[num7];
			pY = new float[num7];
			centerForceBaseCache = new float[num7];
			parentCountCache = new int[num7];
			invMassCache = new float[num7];
		}

		for (int j = 0; j < count; j++)
		{
			ResearchNode researchNode = nodes[j];
			bool flag = researchNode.state == NodeState.Hidden;
			isHiddenCache[j] = flag;
			if (flag)
			{
				continue;
			}

			bool flag2 = researchNode.state == NodeState.Dot || researchNode.state == NodeState.Minimized;
			isCollapsedCache[j] = flag2;
			float dynamicScale = researchNode.DynamicScale;
			float num8 = (researchNode.isGroupNode ? 1f : (dynamicScalingMode ? ((dynamicScale - 1f) * num6) : (researchNode.isFoundation ? 1f : 0f)));
			hubFactorCache[j] = num8;
			weightCache[j] = researchNode.cachedWeight;
			if (researchNode.isGroupNode)
			{
				researchNode.collisionRadius = 25f;
			}
			else if (flag2)
			{
				if (researchNode.UsesLargeNodeStyle)
				{
					researchNode.collisionRadius = 52f;
				}
				else
				{
					researchNode.collisionRadius = 20f * Mathf.Sqrt(dynamicScale);
				}

				researchNode.collisionRadius *= researchNode.CollapsedShrink;
			}
			else if (researchNode.UsesLargeNodeStyle)
			{
				researchNode.collisionRadius = 104f;
			}
			else
			{
				researchNode.collisionRadius = 40f * dynamicScale;
			}

			radiusCache[j] = researchNode.collisionRadius * researchNode.customScale;
			pX[j] = researchNode.pos.x;
			pY[j] = researchNode.pos.y;
			if (float.IsNaN(pX[j]) || float.IsNaN(pY[j]))
			{
				pX[j] = Rand.Range(-10f, 10f);
				pY[j] = Rand.Range(-10f, 10f);
				researchNode.pos = new Vector2(pX[j], pY[j]);
				researchNode.velocity = Vector2.zero;
			}

			int num9 = Mathf.Max(0, researchNode.edgeCount - researchNode.childCount);
			parentCountCache[j] = num9;
			float num10;
			if (researchNode.edgeCount == 0)
			{
				num10 = 2.8f;
			}
			else
			{
				int num11 = (dynamicScalingMode ? researchNode.expandedChildCount : researchNode.childCount);
				num10 = ((num9 == 0 && researchNode.childCount > 0) ? 0.7f : ((num11 < 3) ? 0.04f : 0.22f));
				if (num8 > 0f)
				{
					num10 += (1.1f - num10) * num8;
				}
			}

			centerForceBaseCache[j] = 1.5f * centerForceMultiplier * num10;
			invMassCache[j] = 1f / researchNode.cachedMass;
		}

		EnsureRepulsionBuffers(count);
		tickPartitions = ((count < 250) ? 1 : Mathf.Clamp(Environment.ProcessorCount, 1, 16));
		int length = tickPartitions * repAccStride;
		Array.Clear(repAccXFlat, 0, length);
		Array.Clear(repAccYFlat, 0, length);
		repRowCursor = 0;
		if (tickPartitions > 1)
		{
			Parallel.For(0, tickPartitions, ComputeRepulsionPartition);
		}
		else
		{
			ComputeRepulsionPartition(0);
		}

		for (int k = 0; k < count; k++)
		{
			float num12 = 0f;
			float num13 = 0f;
			for (int l = 0; l < tickPartitions; l++)
			{
				int num14 = l * repAccStride + k;
				num12 += repAccXFlat[num14];
				num13 += repAccYFlat[num14];
			}

			repSumX[k] = num12;
			repSumY[k] = num13;
		}

		if (count >= 250)
		{
			float velTotal = 0f;
			object velGate = new object ();
			Parallel.For(0, count, () => 0f, (int ni, ParallelLoopState loopState, float local) => local + ComputeNodeForces(ni), delegate (float local)
			{
				lock (velGate)
				{
					velTotal += local;
				}
			});
			velocitySum = velTotal;
		}
		else
		{
			float num15 = 0f;
			for (int num16 = 0; num16 < count; num16++)
			{
				num15 += ComputeNodeForces(num16);
			}

			velocitySum = num15;
		}

		for (int num17 = 0; num17 < count; num17++)
		{
			ResearchNode researchNode2 = nodes[num17];
			if (researchNode2.isDragging || isHiddenCache[researchNode2.nodeIndex])
			{
				continue;
			}

			researchNode2.pos.x += researchNode2.velocity.x * dt * 8f;
			researchNode2.pos.y += researchNode2.velocity.y * dt * 8f;
			if (!researchNode2.isAnchor)
			{
				continue;
			}

			Vector2 vector = researchNode2.pos - researchNode2.anchorPosition;
			if (vector.sqrMagnitude > 12100f)
			{
				Vector2 normalized = vector.normalized;
				researchNode2.pos = researchNode2.anchorPosition + normalized * 110f;
				float num18 = Vector2.Dot(researchNode2.velocity, normalized);
				if (num18 > 0f)
				{
					researchNode2.velocity -= normalized * num18;
				}
			}
		}

		if (ignoreSettings)
		{
			physicsTemperature *= 0.9992f;
			return;
		}

		physicsTemperature *= 0.98f;
		if (wasDraggingNode || hasSignificantDrag)
		{
			physicsTemperature = Mathf.Max(physicsTemperature, 20f);
		}
	}

	private void LinkPhantomEdge(ResearchNode from, ResearchNode to)
	{
		if (phantomEdgeSet.Add((from, to)))
		{
			ResearchEdge item = new ResearchEdge
			{
				from = from,
				to = to
			};
			edges.Add(item);
			from.nodeEdges.Add(item);
			to.nodeEdges.Add(item);
			from.edgeCount++;
			from.childCount++;
			to.edgeCount++;
			from.connectedNodes.Add(to);
			to.connectedNodes.Add(from);
		}
	}

	private Vector2 ComputeCentroidOffset()
	{
		List<ResearchNode> list = nodes.Where((ResearchNode n) => (!n.isPhantom || n.isHistorical) && n.state != NodeState.Hidden).ToList();
		if (list.Count == 0)
		{
			return Vector2.zero;
		}

		float num = 0f;
		float num2 = 0f;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			num += list[num3].pos.x;
			num2 += list[num3].pos.y;
		}

		return new Vector2((0f - num) / (float)list.Count, (0f - num2) / (float)list.Count);
	}

	private void UpdateCustomSearch()
	{
		currentSearchResults.Clear();
		searchResultsScroll = Vector2.zero;
		string text = base.quickSearchWidget.filter.Text;
		if (string.IsNullOrEmpty(text))
		{
			foreach (ResearchNode node in nodes)
			{
				node.matchesSearchCache = true;
			}

			base.quickSearchWidget.noResultsMatched = false;
			return;
		}

		string value = text.ToLower();
		foreach (ResearchNode node2 in nodes)
		{
			if (node2.isPhantom || node2.isGroupNode)
			{
				node2.matchesSearchCache = true;
				continue;
			}

			bool flag = false;
			if (node2.cachedSearchTerms != null)
			{
				for (int i = 0; i < node2.cachedSearchTerms.Count; i++)
				{
					if (node2.cachedSearchTerms[i].Contains(value))
					{
						flag = true;
						break;
					}
				}
			}

			node2.matchesSearchCache = flag;
			if (flag && node2.state != NodeState.Hidden)
			{
				currentSearchResults.Add(node2);
			}
		}

		currentSearchIndex = 0;
		base.quickSearchWidget.noResultsMatched = currentSearchResults.Count == 0;
	}

	private void CenterOnSearchResult(bool scrollIntoView = true)
	{
		if (currentSearchResults.Count != 0)
		{
			if (scrollIntoView)
			{
				ScrollSearchResultIntoView();
			}

			ResearchNode researchNode = (selectedNode = currentSearchResults[currentSearchIndex]);
			selectedProject = ((researchNode.isGroupNode || researchNode.isPhantom) ? null : researchNode.def);
			cameraOffset = -researchNode.pos;
			cachedCameraOffsets[$"{base.CurTab.defName}_{currentEra}_{GodModeReveal}"] = cameraOffset;
		}
	}

	private void ScrollSearchResultIntoView()
	{
		float max = Mathf.Max(0f, (float)currentSearchResults.Count * 26f - 260f);
		float value = (float)currentSearchIndex * 26f - 117f;
		searchResultsScroll.y = Mathf.Clamp(value, 0f, max);
	}

	private Rect ComputeSearchResultsRect(Rect searchBarRect)
	{
		if (!base.quickSearchWidget.filter.Active || currentSearchResults.Count == 0)
		{
			return default(Rect);
		}

		int num = Mathf.Min(currentSearchResults.Count, 10);
		return new Rect(searchBarRect.xMax - 250f, searchBarRect.yMax + 2f, 250f, (float)num * 26f + 4f);
	}

	private void DrawSearchResults(Rect rect)
	{
		Widgets.DrawBoxSolid(rect, ColorSearchResultsBg);
		Widgets.DrawBox(rect);
		Rect outRect = rect.ContractedBy(2f);
		int count = currentSearchResults.Count;
		float num = (float)count * 26f;
		bool flag = num > outRect.height;
		Rect viewRect = new Rect(0f, 0f, outRect.width - (flag ? 16f : 0f), num);
		List<ResearchProjectDef> activeProjectsCached = GetActiveProjectsCached(base.CurTab);
		Widgets.BeginScrollView(outRect, ref searchResultsScroll, viewRect);
		for (int i = 0; i < count; i++)
		{
			ResearchNode researchNode = currentSearchResults[i];
			Rect rect2 = new Rect(0f, (float)i * 26f, viewRect.width, 26f);
			if (i == currentSearchIndex)
			{
				Widgets.DrawBoxSolid(rect2, ColorSearchResultSelected);
			}
			else if (Mouse.IsOver(rect2))
			{
				Widgets.DrawBoxSolid(rect2, ColorSearchResultHover);
			}

			Rect rect3 = new Rect(rect2.x + 2f, rect2.y + 2f, 22f, 22f);
			Rect rect4 = rect3;
			ResearchProjectDef proj = researchNode.def;
			bool drawAsSquare = researchNode.DrawAsSquare;
			DrawBubble(rect4, proj, 3f, activeProjectsCached, drawSilhouette: false, null, drawAsSquare);
			Rect rect5 = new Rect(rect2.xMax - 46f, rect2.y, 44f, rect2.height);
			Text.Anchor = TextAnchor.MiddleRight;
			Text.Font = GameFont.Tiny;
			GUI.color = ColorSearchResultCost;
			Widgets.Label(rect5, researchNode.def.Cost.ToString("F0"));
			GUI.color = Color.white;
			Rect rect6 = new Rect(rect3.xMax + 5f, rect2.y, rect5.x - rect3.xMax - 8f, rect2.height);
			Text.Anchor = TextAnchor.MiddleLeft;
			Text.Font = GameFont.Small;
			if (researchNode.isFinishedCache)
			{
				GUI.color = ColorEdgeFinished;
			}

			Widgets.Label(rect6, ((string)researchNode.def.LabelCap).Truncate(rect6.width, (Dictionary<string, string>)null));
			GUI.color = Color.white;
			if (Widgets.ButtonInvisible(rect2))
			{
				currentSearchIndex = i;
				CenterOnSearchResult(scrollIntoView: false);
				selectionLocked = true;
				SoundDefOf.Click.PlayOneShotOnCamera();
			}
		}

		Text.Anchor = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		Widgets.EndScrollView();
	}

	public override void DoWindowContents(Rect inRect)
	{
		activeProjectsCacheDirty = true;
		if (base.CurTab != DefsOf.Anomaly)
		{
			if (base.CurTab != DefsOf.VGE_Gravtech)
			{
				_ = ColorGraphBackground;
			}
			else
			{
				_ = ColorVGEBackground;
			}
		}
		else
		{
			_ = ColorAnomalyBackground;
		}

		GUI.color = currentBgColor;
		GUI.DrawTexture(inRect, texGradient);
		GUI.color = Color.white;
		float num = ((selectedNode != null && !selectedNode.isPhantom && !selectedNode.isGroupNode) ? RightPanelWidth : 0f);
		if (prevPanelWidth != num)
		{
			cameraOffset.x += (num - prevPanelWidth) / 2f / zoom;
			prevPanelWidth = num;
		}

		graphRect = new Rect(0f, TopBarHeight, inRect.width - num, inRect.height - TopBarHeight - BottomBarHeight);
		float num2 = (LeftBarVisible ? 45f : 5f);
		Rect rect = new Rect(num2 + 5f, graphRect.height - 145f, 330f, 160f);
		float num3 = 200f;
		float height = 24f;
		Rect rect2 = new Rect(graphRect.width - num3 - 34f, 4f, num3, height);
		Rect searchBarExcl = new Rect(rect2.x - 70f, rect2.y, num3 + 104f, height);
		searchResultsRect = ComputeSearchResultsRect(rect2);
		Vector2 pivot = GraphPivot(graphRect, inRect);
		Rect panelExcl = new Rect(inRect.width - RightPanelWidth, TopBarHeight, RightPanelWidth, graphRect.height);
		ResearchQueueGroups.Sync();
		ResearchProjectDef researchProjectDef = Find.ResearchManager?.currentProj;
		if (researchProjectDef != lastAutoPoppedProj)
		{
			lastAutoPoppedProj = researchProjectDef;
			TryPopOpenGroupChild(researchProjectDef);
		}

		List<ResearchProjectDef> queue = ResearchQueue.Projects();
		BuildQueueRows(queue);
		queueCompactRect = GetQueueStripRect(inRect, queueRows.Count, num);
		queueHoverRect = GetQueueHoverRect(queueCompactRect);
		Rect searchResultsWindowRect = SearchResultsWindowRect;
		bool flag = searchResultsWindowRect.width > 0f && searchResultsWindowRect.Contains(Event.current.mousePosition);
		queueExpanded = queueCompactRect.width > 0f && !flag && (queueCompactRect.Contains(Event.current.mousePosition) || (queueExpanded && queueHoverRect.Contains(Event.current.mousePosition)));
		queueStripRect = (queueExpanded ? queueHoverRect : queueCompactRect);
		HandleInputs(graphRect, rect, panelExcl, searchBarExcl, inRect, queueStripRect);
		Vector2 mousePosition = Event.current.mousePosition;
		Vector2 vector = mousePosition - new Vector2(graphRect.x, graphRect.y);
		bool num4 = selectedNode != null && panelExcl.Contains(Event.current.mousePosition);
		bool flag2 = queueStripRect.width > 0f && queueStripRect.Contains(mousePosition);
		bool flag3 = LeftBarVisible && new Rect(0f, TopBarHeight, 55f, inRect.height - TopBarHeight - BottomBarHeight).Contains(mousePosition);
		bool flag4 = searchResultsRect.width > 0f && searchResultsRect.Contains(vector);
		if (!num4 && !flag2 && !flag3 && !flag4 && !rect.Contains(vector) && !searchBarExcl.Contains(vector) && graphRect.Contains(mousePosition))
		{
			ResearchNode researchNode = null;
			for (int num5 = nodes.Count - 1; num5 >= 0; num5--)
			{
				ResearchNode researchNode2 = nodes[num5];
				if (researchNode2.state != NodeState.Hidden && researchNode2.matchesSearchCache)
				{
					Vector2 screenPos = (researchNode2.drawPos + cameraOffset) * zoom + pivot;
					bool isEmergence = researchNode2.isEmergence;
					float num6;
					if (researchNode2.state == NodeState.Dot || researchNode2.state == NodeState.Minimized)
					{
						float size = NodeSizeMinimized * zoom * researchNode2.CollapsedShrink;
						bool flag5 = IsOverNode(screenPos, vector, size, researchNode2.DrawAsSquare);
						NodeState nodeState = ((!(researchNode2.state == NodeState.Minimized || flag5)) ? NodeState.Dot : NodeState.Minimized);
						float baseSize = ((nodeState == NodeState.Minimized) ? NodeSizeMinimized : NodeSizeDot);
						num6 = researchNode2.GetNodeSize(baseSize, nodeState) * zoom * researchNode2.customScale;
						if (isEmergence && nodeState == NodeState.Minimized)
						{
							num6 *= 1.5f;
						}
					}
					else
					{
						num6 = GetExpandedNodeSize(researchNode2);
					}

					if (IsOverNode(screenPos, vector, num6, researchNode2.DrawAsSquare))
					{
						researchNode = researchNode2;
						break;
					}
				}
			}

			if (!selectionLocked && researchNode != null && !isPanning && !wasDraggingNode && (!IsMysteryNode(researchNode) || FIPProgressionMod.settings.revealMysteryNodeOnHover))
			{
				selectedNode = researchNode;
				selectedProject = ((researchNode.isGroupNode || researchNode.isPhantom) ? null : researchNode.def);
			}

			if (Event.current.type == EventType.MouseDown && (Event.current.button == 0 || Event.current.button == 1 || Event.current.button == 2))
			{
				if (researchNode != null && Event.current.button != 2)
				{
					if (IsResearchNowModifier() && !researchNode.isGroupNode && !researchNode.isPhantom && !researchNode.isEmergence)
					{
						TryResearchNow(researchNode.def);
					}
					else if (Event.current.button == 0 && Event.current.shift && !researchNode.isGroupNode && !researchNode.isPhantom)
					{
						ToggleQueueEntry(researchNode.def);
					}
					else if (Event.current.button == 0)
					{
						selectedNode = researchNode;
						selectedProject = ((researchNode.isGroupNode || researchNode.isPhantom) ? null : researchNode.def);
						researchNode.isDragging = true;
						wasDraggingNode = true;
						hasSignificantDrag = false;
						dragStartMousePos = vector;
						Vector2 vector2 = (vector - pivot) / zoom - cameraOffset;
						dragOffset = researchNode.pos - vector2;
					}
					else if (Event.current.button == 1 && Event.current.shift && !researchNode.isGroupNode && !researchNode.isPhantom)
					{
						TryFollowProject(researchNode.def);
					}
					else if (Event.current.button == 1 && !researchNode.isGroupNode && !researchNode.isPhantom)
					{
						CollapseNode(researchNode);
					}

					Event.current.Use();
				}
				else if (Event.current.button != 1)
				{
					if (Event.current.button == 0 && researchNode == null)
					{
						selectionLocked = false;
						selectedNode = null;
						selectedProject = null;
					}

					isPanning = true;
					Event.current.Use();
				}
			}
		}

		if (Event.current.rawType == EventType.MouseUp)
		{
			isPanning = false;
			if (wasDraggingNode)
			{
				if (Event.current.button == 0 && selectedNode != null && !selectedNode.isGroupNode && !selectedNode.isPhantom && Vector2.Distance(vector, dragStartMousePos) < 5f)
				{
					selectionLocked = true;
					if (selectedNode.state == NodeState.Minimized || selectedNode.state == NodeState.Dot)
					{
						selectedNode.state = NodeState.Expanded;
						State.nodeStates[selectedNode.def.defName] = selectedNode.state;
						State.snoozedNodes?.Remove(selectedNode.def.defName);
						selectedNode.RefreshRecollapsed();
						if (FIPProgressionMod.settings.maxExpandedNodes > 0)
						{
							State.expandedNodeOrder.Remove(selectedNode.def.defName);
							State.expandedNodeOrder.Add(selectedNode.def.defName);
							while (State.expandedNodeOrder.Count > FIPProgressionMod.settings.maxExpandedNodes)
							{
								string oldestDefName = State.expandedNodeOrder[0];
								State.expandedNodeOrder.RemoveAt(0);
								if (State.nodeStates.TryGetValue(oldestDefName, out var value) && value == NodeState.Expanded)
								{
									State.nodeStates[oldestDefName] = NodeState.Minimized;
									ResearchNode researchNode3 = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && n.def.defName == oldestDefName);
									if (researchNode3 != null)
									{
										researchNode3.state = NodeState.Minimized;
									}
								}
							}
						}

						physicsTemperature = Mathf.Max(physicsTemperature, 100f);
						DefsOf.FIPProgression_ExpandingNode.PlayOneShotOnCamera();
						AnnounceFirstPopOut(selectedNode);
						TriggerTutorialHints();
						List<ResearchNode> list = (
							from e in selectedNode.nodeEdges
							where e.@from == selectedNode && e.to.state != NodeState.Hidden
							select e.to).ToList();
						for (int num7 = 0; num7 < list.Count; num7++)
						{
							ResearchNode researchNode4 = list[num7];
							Vector2 vector3 = researchNode4.pos - selectedNode.pos;
							if (vector3.sqrMagnitude < 0.01f)
							{
								float f = (float)num7 / (float)list.Count * MathF.PI * 2f;
								vector3 = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
							}
							else
							{
								vector3 = vector3.normalized;
							}

							researchNode4.velocity += vector3 * 300f;
						}
					}
					else if (selectedNode.state == NodeState.Expanded)
					{
						if (!GodModeReveal && selectedNode.isLockedCache)
						{
							List<string> list2 = GetLockedReasons(selectedNode.def);
							Messages.Message("Locked".Translate() + ((list2.Count > 0) ? (": " + list2[0]) : ""), MessageTypeDefOf.RejectInput, historical: false);
						}
						else if (selectedNode.canStartNowCache && !GetActiveProjectsCached(base.CurTab).Contains(selectedNode.def))
						{
							AttemptBeginResearch(selectedNode.def);
						}
					}
				}

				if (hasSignificantDrag)
				{
					if (selectedNode != null && !selectedNode.isGroupNode && !selectedNode.isPhantom)
					{
						selectedNode.isAnchor = true;
						selectedNode.velocity = Vector2.zero;
						selectedNode.dampVelocity = Vector2.zero;
						State.anchoredNodes.Add(selectedNode.def.defName);
						selectedNode.anchorPosition = selectedNode.pos;
						State.anchorPositions[selectedNode.def.defName] = selectedNode.pos;
						State.nodePositions[selectedNode.cachedKey] = selectedNode.pos;
					}

					physicsTemperature = Mathf.Max(physicsTemperature, 100f);
				}
			}

			wasDraggingNode = false;
			hasSignificantDrag = false;
			foreach (ResearchNode node in nodes)
			{
				node.isDragging = false;
			}
		}

		foreach (ResearchNode node2 in nodes)
		{
			if (node2.isDragging && Event.current.type == EventType.MouseDrag)
			{
				hasSignificantDrag = true;
				node2.pos = (vector - pivot) / zoom - cameraOffset + dragOffset;
				node2.velocity = Vector2.zero;
				node2.dampVelocity = Vector2.zero;
				State.nodePositions[node2.cachedKey] = node2.pos;
				physicsTemperature = Mathf.Max(physicsTemperature, 100f);
			}
		}

		Widgets.BeginGroup(graphRect);
		Rect rect3 = new Rect(-200f, -200f, graphRect.width + 400f, graphRect.height + 400f);
		List<ResearchProjectDef> activeProjectsCached = GetActiveProjectsCached(base.CurTab);
		List<EdgeDrawInfo> list3 = new List<EdgeDrawInfo>();
		foreach (ResearchEdge edge in edges)
		{
			if (edge.from.state != NodeState.Hidden && edge.to.state != NodeState.Hidden && edge.from.matchesSearchCache && edge.to.matchesSearchCache)
			{
				Color color;
				float thickness;
				if (edge.isGroupEdge)
				{
					color = new Color(0.65f, 0.65f, 0.45f, 0.35f);
					thickness = Mathf.Max(0.34f, 1f * zoom);
				}
				else
				{
					bool flag6 = edge.from.def != null && edge.from.isFinishedCache;
					color = (flag6 ? ColorEdgeFinished : ColorEdgeUnfinished);
					thickness = Mathf.Max(0.34f, (flag6 ? ThicknessFinished : ThicknessUnfinished) * zoom);
				}

				Vector2 vector4 = WorldToScreen(edge.from.drawPos);
				Vector2 to = WorldToScreen(edge.to.drawPos);
				Rect other = new Rect(Mathf.Min(vector4.x, to.x), Mathf.Min(vector4.y, to.y), Mathf.Abs(vector4.x - to.x), Mathf.Abs(vector4.y - to.y));
				if (rect3.Overlaps(other))
				{
					list3.Add(new EdgeDrawInfo { edge = edge, from = vector4, to = to, color = color, thickness = thickness });
				}
			}
		}

		for (int num8 = 0; num8 < list3.Count; num8++)
		{
			EdgeDrawInfo info = list3[num8];
			List<float> list4 = new List<float>();
			for (int num9 = 0; num9 < num8; num9++)
			{
				EdgeDrawInfo edgeDrawInfo = list3[num9];
				if (!SharesEndpoint(info.edge, edgeDrawInfo.edge) && TryGetSegmentIntersection(info.from, info.to, edgeDrawInfo.from, edgeDrawInfo.to, out var alongA))
				{
					list4.Add(alongA);
				}
			}

			DrawEdgeWithCrossingBridges(info, list4, zoom);
		}

		foreach (ResearchNode node3 in nodes)
		{
			if (node3.state == NodeState.Hidden || !node3.matchesSearchCache)
			{
				continue;
			}

			Vector2 vector5 = WorldToScreen(node3.drawPos);
			if (!rect3.Contains(vector5))
			{
				continue;
			}

			if (node3.isGroupNode)
			{
				float num10 = NodeSizeMinimized * zoom;
				Rect rect4 = new Rect(vector5.x - num10 / 2f, vector5.y - num10 / 2f, num10, num10);
				GUI.color = new Color(0.75f, 0.75f, 0.5f, 0.75f);
				GUI.DrawTexture(rect4, TexBubble);
				GUI.color = Color.white;
				Texture2D texture = node3.groupNodeDef.GetTexture();
				if (texture != null)
				{
					GUI.DrawTexture(rect4.ContractedBy(6f * zoom), texture);
				}

				if (zoom > 0.1f)
				{
					DrawScaledLabel(new Rect(vector5.x - 150f * zoom / 2f, vector5.y + num10 / 2f + 2f * zoom, 150f * zoom, 40f * zoom), node3.groupNodeDef.LabelCap, zoom);
				}

				continue;
			}

			if (node3.isPhantom)
			{
				if (node3.isHistorical && node3.def != null)
				{
					float num11 = NodeSizeMinimized * zoom * 0.75f;
					Rect rect5 = new Rect(vector5.x - num11 / 2f, vector5.y - num11 / 2f, num11, num11);
					DrawBubble(rect5, node3.def, IconPadding * zoom, activeProjectsCached, drawSilhouette: false, ColorHistoricalBubble, square: false, ColorHistoricalIcon);
					if (zoom > 0.1f)
					{
						GUI.color = ColorHistoricalLabel;
						DrawScaledLabel(new Rect(vector5.x - 150f * zoom / 2f, vector5.y + num11 / 2f + 2f * zoom, 150f * zoom, 40f * zoom), node3.def.LabelCap, zoom);
						GUI.color = Color.white;
						Text.Anchor = TextAnchor.UpperLeft;
					}

					continue;
				}

				float num12 = NodeSizeMinimized * zoom;
				Rect rect6 = new Rect(vector5.x - num12 / 2f, vector5.y - num12 / 2f, num12, num12);
				GUI.color = new Color(0.6f, 0.7f, 1f, 0.85f);
				GUI.DrawTexture(rect6, TexBubble);
				GUI.color = Color.white;
				if (TechLevelIcons.TryGetValue(node3.phantomEra, out var value2))
				{
					GUI.DrawTexture(rect6.ContractedBy(7f * zoom), value2);
				}

				if (zoom > 0.1f)
				{
					DrawScaledLabel(new Rect(vector5.x - 150f * zoom / 2f, vector5.y + num12 / 2f + 2f * zoom, 150f * zoom, 40f * zoom), node3.phantomEra.ToFIPAgeLabel(), zoom);
				}

				continue;
			}

			bool isEmergence2 = node3.isEmergence;
			bool drawAsSquare = node3.DrawAsSquare;
			if (node3.state == NodeState.Dot || node3.state == NodeState.Minimized)
			{
				float size2 = NodeSizeMinimized * zoom * node3.CollapsedShrink;
				bool flag7 = IsOverNode(vector5, vector, size2, drawAsSquare);
				NodeState nodeState2 = ((!(node3.state == NodeState.Minimized || flag7)) ? NodeState.Dot : NodeState.Minimized);
				float baseSize2 = ((nodeState2 == NodeState.Minimized) ? NodeSizeMinimized : NodeSizeDot);
				float num13 = node3.GetNodeSize(baseSize2, nodeState2) * zoom * node3.customScale;
				if (isEmergence2 && nodeState2 == NodeState.Minimized)
				{
					num13 *= 1.5f;
				}

				Rect rect7 = new Rect(vector5.x - num13 / 2f, vector5.y - num13 / 2f, num13, num13);
				if (node3.isFinishedCache)
				{
					GUI.color = Color.green;
					GUI.DrawTexture(rect7, drawAsSquare ? TexGreenSquare : TexGreenBubble);
					GUI.color = Color.white;
					Text.Anchor = TextAnchor.MiddleCenter;
					Text.Font = ((!(zoom < 0.6f)) ? GameFont.Medium : GameFont.Tiny);
					Widgets.Label(rect7, "✓");
				}
				else
				{
					bool flag8 = ShouldTintCollapsedOpenedNode(node3);
					GUI.color = (flag8 ? ColorNodeCollapsedOpened : ((nodeState2 == NodeState.Minimized) ? ColorNodeMinimized : ColorNodeDot));
					GUI.DrawTexture(rect7, drawAsSquare ? TexSquare : TexBubble);
					GUI.color = Color.white;
					if (nodeState2 == NodeState.Minimized)
					{
						if (State.openedNodes == null)
						{
							State.openedNodes = new HashSet<string>();
						}

						if (!node3.isPhantom && State.openedNodes.Contains(node3.def.defName))
						{
							DrawBubble(rect7, node3.def, 4f * zoom, activeProjectsCached, drawSilhouette: true, flag8 ? new Color? (ColorNodeCollapsedOpened) : ((Color? )null), drawAsSquare);
						}
						else
						{
							Text.Anchor = TextAnchor.MiddleCenter;
							Text.Font = ((!(zoom < 0.6f)) ? GameFont.Medium : GameFont.Tiny);
							Widgets.Label(rect7, "?");
						}
					}
				}

				Text.Font = GameFont.Small;
				Text.Anchor = TextAnchor.UpperLeft;
			}
			else
			{
				float expandedNodeSize = GetExpandedNodeSize(node3);
				Rect rect8 = new Rect(vector5.x - expandedNodeSize / 2f, vector5.y - expandedNodeSize / 2f, expandedNodeSize, expandedNodeSize);
				if (node3 == selectedNode)
				{
					GUI.color = Color.white;
					GUI.DrawTexture(rect8.ExpandedBy(10f * zoom), drawAsSquare ? TexSquare : TexBubble);
					GUI.color = Color.white;
				}

				if (!node3.isPhantom)
				{
					State.openedNodes.Add(node3.def.defName);
				}

				float num14 = (node3.UsesLargeNodeStyle ? (IconPadding * 3f) : (IconPadding * node3.DynamicScale));
				bool drawSilhouette = !node3.isFinishedCache;
				ResearchProjectDef proj = node3.def;
				float iconPadding = num14 * zoom;
				bool square = drawAsSquare;
				DrawBubble(rect8, proj, iconPadding, activeProjectsCached, drawSilhouette, null, square);
				if (zoom > 0.1f)
				{
					DrawScaledResearchLabels(node3, vector5, expandedNodeSize, zoom);
				}

				Text.Font = GameFont.Small;
				Text.Anchor = TextAnchor.UpperLeft;
			}
		}

		DrawGraphControls(rect);
		Rect rect9 = new Rect(rect2.xMax + 4f, rect2.y, 24f, 24f);
		if (Widgets.ButtonImage(rect9, TexFullscreen, isFullscreen ? Color.white : Color.gray))
		{
			isFullscreen = !isFullscreen;
			if (isFullscreen)
			{
				windowRect = new Rect(0f, 0f, UI.screenWidth, UI.screenHeight);
			}
			else
			{
				SetInitialSizeAndPosition();
			}

			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		TooltipHandler.TipRegion(rect9, "FIPProgression_ToggleFullscreen".Translate());
		base.quickSearchWidget.OnGUI(rect2, UpdateCustomSearch, UpdateCustomSearch);
		if (base.quickSearchWidget.filter.Active && currentSearchResults.Count > 0)
		{
			Rect butRect = new Rect(rect2.x - 18f, rect2.y + 3f, 18f, 18f);
			if (Widgets.ButtonImage(new Rect(butRect.x - 18f, rect2.y + 3f, 18f, 18f), TexPreviousResult))
			{
				currentSearchIndex--;
				if (currentSearchIndex < 0)
				{
					currentSearchIndex = Mathf.Max(0, currentSearchResults.Count - 1);
				}

				CenterOnSearchResult();
			}

			if (Widgets.ButtonImage(butRect, TexNextResult))
			{
				currentSearchIndex++;
				if (currentSearchIndex >= currentSearchResults.Count)
				{
					currentSearchIndex = 0;
				}

				CenterOnSearchResult();
			}
		}

		if (layoutTicksRemaining > 0 || fastForwardTicks > 0)
		{
			Text.Anchor = TextAnchor.MiddleCenter;
			Text.Font = GameFont.Medium;
			GUI.color = new Color(0.82f, 0.82f, 0.82f, 0.9f);
			Widgets.Label(new Rect(0f, graphRect.height / 2f - 20f, graphRect.width, 40f), "FIPProgression_SettlingLayout".Translate());
			GUI.color = Color.white;
			Text.Anchor = TextAnchor.UpperLeft;
			Text.Font = GameFont.Small;
		}

		Widgets.EndGroup();
		if (base.CurTab == DefsOf.Main)
		{
			DrawTopBar(inRect);
			DrawLeftBar(inRect);
		}

		DrawBottomBar(inRect);
		DrawResearchQueue(queue);
		if (searchResultsRect.width > 0f)
		{
			Widgets.BeginGroup(graphRect);
			DrawSearchResults(searchResultsRect);
			Widgets.EndGroup();
		}

		DrawHintOverlay(inRect);
		if (selectedNode != null && !selectedNode.isPhantom && !selectedNode.isGroupNode)
		{
			try
			{
				DrawRightPanel(inRect);
			}
			catch (Exception ex)
			{
				Log.ErrorOnce("[FIP.Progression] Error drawing right panel for " + selectedNode.def.defName + ": " + ex, selectedNode.def.defName.GetHashCode());
				selectedNode = null;
				selectedProject = null;
			}
		}

		Vector2 WorldToScreen(Vector2 worldPos)
		{
			return (worldPos + cameraOffset) * zoom + pivot;
		}
	}

	private Vector2 GraphPivot(Rect graphRect, Rect inRect)
	{
		return new Vector2(graphRect.width / 2f, (inRect.height - TopBarHeight - 40f) / 2f);
	}

	private void HandleInputs(Rect graphRect, Rect sliderExcl, Rect panelExcl, Rect searchBarExcl, Rect inRect, Rect queueExcl = default(Rect))
	{
		float num = 0.05f;
		float min = 0.025f;
		float max = 3f;
		Vector2 mousePosition = Event.current.mousePosition;
		if (panelExcl.Contains(mousePosition) || (searchResultsRect.width > 0f && searchResultsRect.Contains(mousePosition - new Vector2(graphRect.x, graphRect.y))) || (queueExcl.width > 0f && queueExcl.Contains(mousePosition)))
		{
			return;
		}

		if (LeftBarVisible)
		{
			float num2 = 35f;
			if (new Rect(0f, TopBarHeight, num2 + 5f, inRect.height - TopBarHeight - BottomBarHeight).Contains(mousePosition))
			{
				return;
			}
		}

		Vector2 vector = mousePosition - new Vector2(graphRect.x, graphRect.y);
		if (searchResultsRect.width > 0f && searchResultsRect.Contains(vector))
		{
			return;
		}

		if (Event.current.type == EventType.MouseDown)
		{
			lastMousePos = vector;
		}

		if (Event.current.type == EventType.ScrollWheel && graphRect.Contains(Event.current.mousePosition))
		{
			float num3 = Event.current.delta.y * num;
			float value = ((zoom < 1f) ? (zoom * Mathf.Exp((0f - num3) / 1f)) : (zoom - num3));
			value = Mathf.Clamp(value, min, max);
			if (FIPProgressionMod.settings.zoomToCursor && !Mathf.Approximately(value, zoom))
			{
				Vector2 vector2 = vector - GraphPivot(graphRect, inRect);
				cameraOffset += vector2 * (1f / value - 1f / zoom);
				cachedCameraOffsets[$"{base.CurTab.defName}_{currentEra}_{GodModeReveal}"] = cameraOffset;
			}

			zoom = value;
			Event.current.Use();
		}

		if (!sliderExcl.Contains(vector) && !searchBarExcl.Contains(vector) && isPanning && Event.current.type == EventType.MouseDrag)
		{
			cameraOffset += (vector - lastMousePos) / zoom;
			lastMousePos = vector;
			cachedCameraOffsets[$"{base.CurTab.defName}_{currentEra}_{GodModeReveal}"] = cameraOffset;
			Event.current.Use();
		}
		else if (Event.current.type == EventType.MouseDrag)
		{
			lastMousePos = vector;
		}
	}

	private void DrawTopBar(Rect inRect)
	{
		float margin = 5f;
		float num = TopBarHeight - 10f;
		float num2 = 10f;
		float num3 = 60f;
		if (cachedErasWithProjects == null || lastErasTab != base.CurTab)
		{
			cachedErasWithProjects = AllTechLevels.Where((TechLevel tl) => DefDatabase<ResearchProjectDef>.AllDefs.Any((ResearchProjectDef x) => (x.techLevel == tl || (x.techLevel == TechLevel.Undefined && tl == Faction.OfPlayer.def.techLevel)) && x.tab == base.CurTab)).ToList();
			cachedErasWithProjects.Insert(0, TechLevel.Undefined);
			lastErasTab = base.CurTab;
		}

		List<TechLevel> list = cachedErasWithProjects;
		Widgets.DrawBoxSolid(new Rect(0f, 0f, inRect.width, TopBarHeight - 5f), ColorBoxBackground);
		float num4 = (float)list.Count - 0.5f;
		float num5 = inRect.width / num4;
		float num6 = 0f;
		for (int num7 = 0; num7 < list.Count; num7++)
		{
			TechLevel techLevel = list[num7];
			float num8 = ((techLevel == TechLevel.Undefined) ? 0.5f : 1f);
			float num9 = num5 * num8;
			Rect rect = new Rect(num6, 0f, num9, TopBarHeight - 5f);
			if (techLevel == currentEra)
			{
				Widgets.DrawBoxSolid(rect, ColorTechLevelTabSelected);
			}
			else
			{
				Widgets.DrawBoxSolid(rect, ColorTechLevelTab);
			}

			Rect rect2 = rect.ContractedBy(margin);
			var(list2, num10) = GetTopBarData(techLevel);
			if (TechLevelIcons.TryGetValue(techLevel, out var value))
			{
				GUI.DrawTexture(new Rect(rect2.x + num2, rect2.y, num, num), value);
			}

			Text.Anchor = TextAnchor.MiddleLeft;
			if (Widgets.ButtonInvisible(rect))
			{
				if (techLevel != TechLevel.Undefined && FIPProgressionMod.settings.restrictResearchToTechLevel && (int)techLevel > (int)Faction.OfPlayer.def.techLevel && !GodModeReveal)
				{
					Messages.Message("FIPProgression_CannotAccessEra".Translate(), MessageTypeDefOf.RejectInput, historical: false);
				}
				else if (techLevel != currentEra)
				{
					currentEra = techLevel;
					selectionLocked = false;
					zoom = 1f;
					InitPhysics(instant: true);
					SoundDefOf.TabOpen.PlayOneShotOnCamera();
				}
			}

			Text.Font = GameFont.Small;
			string label = ((techLevel == TechLevel.Undefined) ? ((string)"FIPProgression_AllEras".Translate()) : techLevel.ToFIPAgeLabel());
			Widgets.Label(new Rect(rect2.x + num3, rect2.y + 2f, rect2.width - num3, 20f), label);
			Text.Font = GameFont.Tiny;
			Widgets.Label(new Rect(rect2.x + num3, rect2.y + 18f, rect2.width - num3, 16f), $"{num10}/{list2.Count}");
			Widgets.FillableBar(new Rect(num6, TopBarHeight - 5f, num9, 5f), (list2.Count > 0) ? ((float)num10 / (float)list2.Count) : 0f, TexBarFill, TexBarBg, doBorder: false);
			num6 += num9;
		}

		Text.Anchor = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
	}

	private void RefreshNodeStateCounts()
	{
		nodesReadyToPop = 0;
		nodesSnoozed = 0;
		nodesLocked = 0;
		for (int i = 0; i < nodes.Count; i++)
		{
			ResearchNode researchNode = nodes[i];
			if (researchNode.isPhantom || researchNode.isGroupNode || researchNode.def == null || researchNode.state == NodeState.Hidden || researchNode.isFinishedCache)
			{
				continue;
			}

			if (researchNode.isLockedCache)
			{
				nodesLocked++;
			}
			else if (researchNode.state == NodeState.Minimized || researchNode.state == NodeState.Dot)
			{
				if (WasEverOpened(researchNode))
				{
					nodesSnoozed++;
				}
				else
				{
					nodesReadyToPop++;
				}
			}
		}
	}

	private void DrawLeftBar(Rect inRect)
	{
		if (LeftBarVisible)
		{
			TechLevel techLevel = Faction.OfPlayer.def.techLevel;
			Rect rect = new Rect(0f, TopBarHeight, 35f, inRect.height - TopBarHeight - BottomBarHeight);
			Widgets.DrawBoxSolid(rect, ColorLeftBarBackground);
			GUI.DrawTexture(rect, TexBarBg);
			Rect position = new Rect(rect.center.x - 20f, rect.yMax - 40f - 5f, 40f, 40f);
			if (TechLevelIcons.TryGetValue(techLevel, out var value))
			{
				GUI.DrawTexture(position, value);
			}

			Rect rect2 = new Rect(rect.xMax + 5f, position.y, 190f, 40f);
			Widgets.DrawBoxSolid(rect2, new Color(0.08f, 0.08f, 0.08f, 0.88f));
			Text.Font = GameFont.Small;
			Text.Anchor = TextAnchor.MiddleLeft;
			Widgets.Label(rect2.ContractedBy(6f, 0f), "FIPProgression_CurrentAge".Translate(techLevel.ToFIPAgeLabel()));
			Text.Anchor = TextAnchor.UpperLeft;
		}
	}

	private void DrawRightPanel(Rect inRect)
	{
		float num = 5f;
		float num2 = 24f;
		if (selectedNode == null || selectedNode.isGroupNode || selectedNode.isPhantom)
		{
			return;
		}

		Rect rect = new Rect(inRect.width - RightPanelWidth, TopBarHeight, RightPanelWidth, inRect.height - TopBarHeight - BottomBarHeight);
		Widgets.DrawBoxSolid(rect, Widgets.WindowBGFillColor);
		Text.Anchor = TextAnchor.MiddleCenter;
		Text.Font = GameFont.Medium;
		if (Widgets.ButtonText(new Rect(rect.x + num, rect.y + num, num2, num2), "—", drawBackground: false, doMouseoverSound: true, Color.white))
		{
			CollapseNode(selectedNode);
			selectedNode = null;
			selectedProject = null;
		}

		if (Widgets.ButtonText(new Rect(rect.xMax - num2 - 5f, rect.y + num, num2, num2), "x", drawBackground: false, doMouseoverSound: true, Color.white))
		{
			selectedNode = null;
			selectedProject = null;
		}

		if (Widgets.ButtonImage(new Rect(rect.xMax - num2 * 2f - 15f, rect.y + num, num2, num2), TexAnchor, selectedNode.isAnchor ? Color.white : Color.gray))
		{
			selectedNode.isAnchor = !selectedNode.isAnchor;
			if (selectedNode.isAnchor)
			{
				State.anchoredNodes.Add(selectedNode.def.defName);
				selectedNode.anchorPosition = selectedNode.pos;
				State.anchorPositions[selectedNode.def.defName] = selectedNode.pos;
			}
			else
			{
				State.anchoredNodes.Remove(selectedNode.def.defName);
				State.anchorPositions.Remove(selectedNode.def.defName);
			}

			physicsTemperature = Mathf.Max(physicsTemperature, 100f);
			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		Rect rect2 = new Rect(rect.xMax - num2 * 2f - 130f, rect.y + num + 8f, 100f, 16f);
		Color color = GUI.color;
		GUI.color = ((selectedNode.customScale > 1.01f) ? Color.white : Color.gray);
		GUI.DrawTexture(new Rect(rect2.x - 25f, rect2.y - 4f, 24f, 24f), TexScale);
		GUI.color = color;
		float num3 = Widgets.HorizontalSlider(rect2, selectedNode.customScale, 1f, 3f);
		if (!Mathf.Approximately(num3, selectedNode.customScale))
		{
			selectedNode.customScale = num3;
			State.nodeScales[selectedNode.def.defName] = num3;
			physicsTemperature = Mathf.Max(physicsTemperature, 100f);
		}

		Text.Anchor = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		if (selectedProject != selectedNode.def)
		{
			selectedProject = selectedNode.def;
			descHeightCache.Clear();
		}

		ResearchProjectDef researchProjectDef = selectedProject;
		float y = rect.y + 50f;
		using (new TextBlock(GameFont.Medium, TextAnchor.MiddleLeft))
		{
			Widgets.Label(new Rect(rect.x + 10f, y, rect.width - 20f, 50f), ref y, selectedProject.LabelCap);
		}

		y += 10f;
		if (!descHeightCache.TryGetValue(researchProjectDef, out var value))
		{
			string text = researchProjectDef.Description;
			if (ModsConfig.AnomalyActive && researchProjectDef.knowledgeCategory != null)
			{
				text = text + "\n\n" + "AnomalyResearchDescriptionHelpText".Translate().Colorize(ColoredText.SubtleGrayColor);
			}

			value = Text.CalcHeight(text, rect.width - 20f);
			descHeightCache[researchProjectDef] = value;
		}

		Widgets.Label(new Rect(rect.x + 10f, y, rect.width - 20f, value), researchProjectDef.Description);
		y += value;
		y += 10f;
		Widgets.DrawLineHorizontal(rect.x + 2f, y, rect.width - 4f, Color.gray);
		y += 10f;
		if (ModsConfig.AnomalyActive && selectedProject.knowledgeCategory != null)
		{
			Widgets.Label(rect.x + 10f, ref y, rect.width - 20f, "KnowledgeCategory".Translate() + ": " + selectedProject.knowledgeCategory.LabelCap);
		}

		Rect rect3 = new Rect(rect.x + 10f, y, rect.width - 20f, 500f);
		DrawTechprintInfo(rect3, ref y);
		Rect rect4 = new Rect(rect.x + 10f, y, rect.width - 20f, rect.height - y - 70f);
		SuppressUnlockedWithGroups = FIPProgressionMod.settings.hideUnlockedWithSection;
		try
		{
			DrawProjectScrollView(rect4);
		}
		finally
		{
			SuppressUnlockedWithGroups = false;
		}

		Rect startButRect = new Rect(rect.x + 10f, rect.yMax - 60f, rect.width - 20f, 40f);
		DrawStartButton(startButRect);
		if (Prefs.DevMode && !researchProjectDef.IsFinished && Widgets.ButtonText(new Rect(startButRect.x, startButRect.y - 30f, startButRect.width, 25f), "Debug: Finish now"))
		{
			Find.ResearchManager.FinishProject(researchProjectDef);
		}
	}

	private void DrawResearchTabs(Rect rect)
	{
		float num = 120f;
		float num2 = 30f;
		float num3 = 10f;
		float num4 = 5f;
		bool flag = DefsOf.Anomaly != null && (DebugSettings.godMode || HasAccessToAnomalyTab());
		bool flag2 = DefsOf.VGE_Gravtech != null && (DebugSettings.godMode || DefsOf.BasicGravtech.IsFinished);
		int num5 = 1 + (flag ? 1 : 0) + (flag2 ? 1 : 0);
		float num6 = num * (float)num5;
		Rect rect2 = new Rect(rect.xMax - num6 - num3, rect.yMax - num2 - num4, num6, num2);
		float x = rect2.x;
		if (Widgets.ButtonText(new Rect(x, rect2.y, num, rect2.height), "FIPProgression_StandardStudy".Translate()))
		{
			SetType(DefsOf.Main);
		}

		x += num;
		if (flag)
		{
			if (Widgets.ButtonText(new Rect(x, rect2.y, num, rect2.height), "FIPProgression_DarkStudy".Translate()))
			{
				SetType(DefsOf.Anomaly);
			}

			x += num;
		}

		if (flag2 && Widgets.ButtonText(new Rect(x, rect2.y, num, rect2.height), "FIPProgression_GravStudy".Translate()))
		{
			SetType(DefsOf.VGE_Gravtech);
		}
	}

	private void QueueHint(string text)
	{
		if (!text.NullOrEmpty())
		{
			hintQueue.Add(text);
			if (hintQueue.Count == 1)
			{
				hintStartTime = Time.realtimeSinceStartup;
			}
		}
	}

	private void TriggerTutorialHints()
	{
		if (!State.seenNodeTutorial)
		{
			State.seenNodeTutorial = true;
			QueueHint("FIPProgression_TutorialHintCollapse".Translate());
			QueueHint("FIPProgression_TutorialHintQueue".Translate());
			tutorialEndTime = hintStartTime + (float)hintQueue.Count * 6.4f;
		}
	}

	private void AnnounceFirstPopOut(ResearchNode node)
	{
		if (node != null && !node.isPhantom && !node.isGroupNode && (node.isFoundation || node.isEmergence) && (node.isEmergence || (State.seenNodeTutorial && !(Time.realtimeSinceStartup < tutorialEndTime))))
		{
			if (State.announcedNodes == null)
			{
				State.announcedNodes = new HashSet<string>();
			}

			if (State.announcedNodes.Add(node.def.defName))
			{
				QueueHint((node.isEmergence ? "FIPProgression_HintReadyToEmerge" : "FIPProgression_HintFoundationDiscovered").Translate());
			}
		}
	}

	private void DrawHintOverlay(Rect inRect)
	{
		if (hintQueue.Count == 0)
		{
			return;
		}

		float num = Time.realtimeSinceStartup - hintStartTime;
		while (num >= 6.4f)
		{
			hintQueue.RemoveAt(0);
			hintStartTime += 6.4f;
			num -= 6.4f;
			if (hintQueue.Count == 0)
			{
				return;
			}
		}

		float num2 = ((num < 0.8f) ? (num / 0.8f) : ((num < 4.8f) ? 1f : ((!(num < 5.9f)) ? 0f : (1f - (num - 0.8f - 4f) / 1.1f))));
		if (!(num2 <= 0.001f))
		{
			Color color = GUI.color;
			GUI.color = new Color(0.78f, 0.78f, 0.78f, Mathf.SmoothStep(0f, 1f, num2));
			Rect rect = new Rect(60f, TopBarHeight + 55f, Mathf.Min(620f, inRect.width - 120f), 60f);
			using (new TextBlock(GameFont.Medium, TextAnchor.UpperLeft))
			{
				Widgets.Label(rect, hintQueue[0]);
			}

			GUI.color = color;
		}
	}

	private void DrawBottomBar(Rect inRect)
	{
		float num = 10f;
		float num2 = 60f;
		float iconPadding = 8f;
		float height = 30f;
		float height2 = 24f;
		Rect rect = new Rect(0f, inRect.height - BottomBarHeight, inRect.width, BottomBarHeight);
		Widgets.DrawBoxSolid(rect, ColorBoxBackground);
		List<ResearchProjectDef> activeProjectsCached = GetActiveProjectsCached(base.CurTab);
		bool flag = DefsOf.Anomaly != null && (DebugSettings.godMode || HasAccessToAnomalyTab());
		bool flag2 = DefsOf.VGE_Gravtech != null && (DebugSettings.godMode || DefsOf.BasicGravtech.IsFinished);
		int num3 = 1 + (flag ? 1 : 0) + (flag2 ? 1 : 0);
		float num4 = 120f * (float)num3;
		float num5 = rect.width - num4 - 20f;
		for (int i = 0; i < activeProjectsCached.Count; i++)
		{
			ResearchProjectDef researchProjectDef = activeProjectsCached[i];
			float num6 = num5 / (float)activeProjectsCached.Count;
			float num7 = (float)i * num6;
			Rect rect2 = new Rect(num7 + num, rect.y + 10f, num2, num2);
			bool square = ResearchNode.DynamicScalingMode && researchProjectDef.IsFoundation();
			DrawBubble(rect2, researchProjectDef, iconPadding, activeProjectsCached, drawSilhouette: false, null, square);
			Text.Anchor = TextAnchor.MiddleLeft;
			Text.Font = GameFont.Small;
			Widgets.Label(label: (base.CurTab != DefsOf.Anomaly || researchProjectDef.knowledgeCategory == null) ? ((string)"FIPProgression_CurrentlyResearching".Translate(researchProjectDef.LabelCap)) : ((string)((researchProjectDef.knowledgeCategory == KnowledgeCategoryDefOf.Advanced) ? "FIPProgression_ActiveAdvancedResearch" : "FIPProgression_ActiveBasicResearch").Translate(researchProjectDef.LabelCap)), rect: new Rect(num7 + 80f, rect.y + 10f, num6 - 80f, height));
			Rect rect3 = new Rect(num7 + 80f, rect.y + 40f, num6 - 100f, height2);
			Widgets.FillableBar(rect3, researchProjectDef.ProgressPercent, TexBarFill, TexBarBg, doBorder: true);
			Text.Anchor = TextAnchor.MiddleCenter;
			Widgets.Label(rect3, $"{researchProjectDef.ProgressApparent:F0} / {researchProjectDef.CostApparent:F0}");
			Text.Anchor = TextAnchor.UpperLeft;
		}

		DrawResearchTabs(rect);
		Text.Anchor = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
	}

	private static bool IsAutoOpenCandidate(ResearchNode n)
	{
		if ((n.state == NodeState.Minimized || n.state == NodeState.Dot) && !n.isPhantom && !n.isGroupNode && !n.isFinishedCache && !n.isLockedCache)
		{
			return n.matchesSearchCache;
		}

		return false;
	}

	private void RevealAllNodes()
	{
		List<ResearchNode> list = nodes.Where((ResearchNode n) => IsAutoOpenCandidate(n) && !WasEverOpened(n)).ToList();
		if (list.Count == 0)
		{
			Messages.Message("FIPProgression_RevealAllNothing".Translate(), MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		foreach (ResearchNode item in list)
		{
			item.state = NodeState.Expanded;
			State.nodeStates[item.def.defName] = NodeState.Expanded;
			State.snoozedNodes?.Remove(item.def.defName);
		}

		RefreshExpandedChildCounts();
		FastForwardPhysics(reinit: false);
		DefsOf.FIPProgression_ExpandingNode.PlayOneShotOnCamera();
	}

	private static bool SharesEndpoint(ResearchEdge a, ResearchEdge b)
	{
		if (a.from != b.from && a.from != b.to && a.to != b.from)
		{
			return a.to == b.to;
		}

		return true;
	}

	private static bool TryGetSegmentIntersection(Vector2 a, Vector2 b, Vector2 c, Vector2 d, out float alongA)
	{
		alongA = 0f;
		if (Mathf.Max(a.x, b.x) < Mathf.Min(c.x, d.x) || Mathf.Max(c.x, d.x) < Mathf.Min(a.x, b.x) || Mathf.Max(a.y, b.y) < Mathf.Min(c.y, d.y) || Mathf.Max(c.y, d.y) < Mathf.Min(a.y, b.y))
		{
			return false;
		}

		Vector2 vector = b - a;
		Vector2 vector2 = d - c;
		float num = vector.x * vector2.y - vector.y * vector2.x;
		if (Mathf.Abs(num) < 0.001f)
		{
			return false;
		}

		Vector2 vector3 = c - a;
		float num2 = (vector3.x * vector2.y - vector3.y * vector2.x) / num;
		float num3 = (vector3.x * vector.y - vector3.y * vector.x) / num;
		if (num2 <= 0.06f || num2 >= 0.94f || num3 <= 0.06f || num3 >= 0.94f)
		{
			return false;
		}

		alongA = num2;
		return true;
	}

	private static void DrawEdgeWithCrossingBridges(EdgeDrawInfo info, List<float> crossings, float zoom)
	{
		Vector2 vector = info.to - info.from;
		float magnitude = vector.magnitude;
		if (magnitude < 0.01f)
		{
			return;
		}

		if (crossings.Count == 0)
		{
			Widgets.DrawLine(info.from, info.to, info.color, info.thickness);
			return;
		}

		crossings.Sort();
		Vector2 vector2 = vector / magnitude;
		Vector2 vector3 = new Vector2(0f - vector2.y, vector2.x);
		if (vector3.y > 0f)
		{
			vector3 = -vector3;
		}

		float num = Mathf.Clamp(Mathf.Max(10f * zoom, info.thickness * 4f), 10f, 42f);
		float num2 = num * 2.3f / magnitude;
		float num3 = -10f;
		Vector2 start = info.from;
		for (int i = 0; i < crossings.Count; i++)
		{
			float num4 = crossings[i];
			if (!(num4 - num3 < num2))
			{
				Vector2 vector4 = info.from + vector * num4;
				Vector2 vector5 = vector4 - vector2 * num;
				Vector2 vector6 = vector4 + vector2 * num;
				Widgets.DrawLine(start, vector5, info.color, info.thickness);
				int num5 = Mathf.Clamp(Mathf.CeilToInt(num * 0.75f), 12, 32);
				Vector2 start2 = vector5;
				for (int j = 1; j <= num5; j++)
				{
					float t = (float)j / (float)num5;
					float num6 = Mathf.Lerp(0f - num, num, t);
					float num7 = Mathf.Sqrt(Mathf.Max(0f, num * num - num6 * num6));
					Vector2 vector7 = vector4 + vector2 * num6 + vector3 * num7;
					Widgets.DrawLine(start2, vector7, info.color, info.thickness);
					start2 = vector7;
				}

				start = vector6;
				num3 = num4;
			}
		}

		Widgets.DrawLine(start, info.to, info.color, info.thickness);
	}

	private void ReleaseAllNodeAnchors()
	{
		State.anchoredNodes.Clear();
		State.anchorPositions.Clear();
		foreach (ResearchNode node in nodes)
		{
			node.isAnchor = false;
			node.velocity = Vector2.zero;
			node.dampVelocity = Vector2.zero;
		}

		FIPProgressionMod.settings.physicsEnabled = true;
		FIPProgressionMod.instance?.WriteSettings();
		FastForwardPhysics(reinit: false);
		SoundDefOf.Click.PlayOneShotOnCamera();
	}

	private void DrawGraphControls(Rect controlAreaRect)
	{
		if (Time.realtimeSinceStartup - lastNodeStateCountTime > 0.5f)
		{
			lastNodeStateCountTime = Time.realtimeSinceStartup;
			RefreshNodeStateCounts();
		}

		if (nodeStateSummaryStyle == null)
		{
			nodeStateSummaryStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 7,
				alignment = TextAnchor.LowerLeft,
				wordWrap = false
			};
		}

		nodeStateSummaryStyle.normal.textColor = ColorNodeStateSummary;
		GUI.Label(new Rect(controlAreaRect.x, controlAreaRect.y - 19f, controlAreaRect.width, 14f), "FIPProgression_NodeStateSummary".Translate(nodesReadyToPop, nodesSnoozed, nodesLocked), nodeStateSummaryStyle);
		Rect rect = new Rect(controlAreaRect.x, controlAreaRect.y, 104f, 24f);
		Rect rect2 = new Rect(rect.xMax + 8f, controlAreaRect.y, 104f, 24f);
		Rect rect3 = new Rect(rect2.xMax + 8f, controlAreaRect.y, 24f, 24f);
		bool flag = Event.current.type == EventType.MouseDown && Event.current.button == 1 && rect.Contains(Event.current.mousePosition);
		if (flag)
		{
			Event.current.Use();
		}

		if (Widgets.ButtonText(rect, string.Empty))
		{
			FIPProgressionMod.settings.physicsEnabled = !FIPProgressionMod.settings.physicsEnabled;
			if (!FIPProgressionMod.settings.physicsEnabled)
			{
				physicsTemperature = 0f;
				foreach (ResearchNode node in nodes)
				{
					node.velocity = Vector2.zero;
					node.dampVelocity = Vector2.zero;
					node.drawPos = node.pos;
				}
			}
			else
			{
				physicsTemperature = Mathf.Max(physicsTemperature, 100f);
			}

			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		Rect position = new Rect(rect.x + 3f, rect.y + 3f, 18f, 18f);
		GUI.color = (FIPProgressionMod.settings.physicsEnabled ? Color.white : Color.gray);
		GUI.DrawTexture(position, TexPhysics);
		GUI.color = Color.white;
		using (new TextBlock(GameFont.Tiny, TextAnchor.MiddleCenter))
		{
			string label = (FIPProgressionMod.settings.physicsEnabled ? "FIPProgression_MovementOn".Translate() : "FIPProgression_MovementOff".Translate());
			Widgets.Label(new Rect(rect.x + 20f, rect.y, rect.width - 22f, rect.height), label);
		}

		if (flag)
		{
			Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption> { new FloatMenuOption("FIPProgression_AccelerateSimulation".Translate(), delegate
			{
				FastForwardPhysics();
			}) }));
			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		TooltipHandler.TipRegion(rect, (FIPProgressionMod.settings.physicsEnabled ? "FIPProgression_DisableMovement" : "FIPProgression_EnableMovement").Translate());
		if (Widgets.ButtonText(rect2, string.Empty))
		{
			ReleaseAllNodeAnchors();
		}

		GUI.DrawTexture(new Rect(rect2.x + 3f, rect2.y + 3f, 18f, 18f), TexAnchor);
		using (new TextBlock(GameFont.Tiny, TextAnchor.MiddleCenter))
		{
			Widgets.Label(new Rect(rect2.x + 20f, rect2.y, rect2.width - 22f, rect2.height), "FIPProgression_ReleaseNodes".Translate());
		}

		TooltipHandler.TipRegion(rect2, "FIPProgression_ReleaseNodesDesc".Translate());
		if (!FIPProgressionMod.settings.forbidVanillaMenu && Widgets.ButtonImage(rect3, TexVanilla))
		{
			Close();
			Startup.Restore();
			MainTabWindow_Research mainTabWindow_Research = new MainTabWindow_Research();
			mainTabWindow_Research.def = MainButtonDefOf.Research;
			Find.WindowStack.Add(mainTabWindow_Research);
			SoundDefOf.TabOpen.PlayOneShotOnCamera();
		}

		TooltipHandler.TipRegion(rect3, "FIPProgression_OpenVanillaMenu".Translate());
		Rect rect4 = new Rect(rect3.xMax + 8f, controlAreaRect.y, 24f, 24f);
		if (Widgets.ButtonImage(rect4, TexSettings))
		{
			Find.WindowStack.Add(new Dialog_ModSettings(LoadedModManager.GetMod<FIPProgressionMod>()));
			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		TooltipHandler.TipRegion(rect4, "FIPProgression_OpenSettings".Translate());
		Rect rect5 = new Rect(rect4.xMax + 8f, controlAreaRect.y, 24f, 24f);
		int num;
		if (Event.current.type == EventType.MouseDown && Event.current.button == 1)
		{
			num = (rect5.Contains(Event.current.mousePosition) ? 1 : 0);
			if (num != 0)
			{
				Event.current.Use();
			}
		}
		else
		{
			num = 0;
		}

		if (Widgets.ButtonImage(rect5, TexAutoOpen, autoOpenEnabled ? Color.white : Color.gray))
		{
			autoOpenEnabled = !autoOpenEnabled;
			if (autoOpenEnabled)
			{
				autoOpenTimer = FIPProgressionMod.settings.autoOpenRate;
			}

			FIPProgressionMod.instance?.WriteSettings();
			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		if (num != 0)
		{
			Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption> { new FloatMenuOption("FIPProgression_RevealAllNow".Translate(), RevealAllNodes) }));
			SoundDefOf.Click.PlayOneShotOnCamera();
		}

		TooltipHandler.TipRegion(rect5, "FIPProgression_ToggleAutoOpen".Translate());
		float centerForceMultiplier = FIPProgressionMod.settings.centerForceMultiplier;
		float spacingForceMultiplier = FIPProgressionMod.settings.spacingForceMultiplier;
		float contractingForceMultiplier = FIPProgressionMod.settings.contractingForceMultiplier;
		float height = 22f;
		float num2 = 6f;
		float num3 = 16f;
		float width = controlAreaRect.width - 25f;
		Rect rect6 = new Rect(controlAreaRect.x + 25f, controlAreaRect.y + 24f + num2, width, height);
		Rect rect7 = new Rect(controlAreaRect.x + 25f, rect6.yMax + num2, width, height);
		Rect rect8 = new Rect(controlAreaRect.x + 25f, rect7.yMax + num2, width, height);
		GUI.DrawTexture(new Rect(rect6.x - 24f, rect6.y + 1f, 16f, 16f), TexCenter);
		FIPProgressionMod.settings.centerForceMultiplier = Widgets.HorizontalSlider(rect6, FIPProgressionMod.settings.centerForceMultiplier, 0.1f, 5f, middleAlignment: true);
		GUI.DrawTexture(new Rect(rect7.x - 24f, rect7.y + 1f, num3, num3), TexSpacing);
		FIPProgressionMod.settings.spacingForceMultiplier = Widgets.HorizontalSlider(rect7, FIPProgressionMod.settings.spacingForceMultiplier, 0.1f, 10f, middleAlignment: true);
		GUI.DrawTexture(new Rect(rect8.x - 24f, rect8.y + 1f, num3, num3), TexContracting);
		FIPProgressionMod.settings.contractingForceMultiplier = Widgets.HorizontalSlider(rect8, FIPProgressionMod.settings.contractingForceMultiplier, 0.1f, 5f, middleAlignment: true);
		if (!Mathf.Approximately(centerForceMultiplier, FIPProgressionMod.settings.centerForceMultiplier) || !Mathf.Approximately(spacingForceMultiplier, FIPProgressionMod.settings.spacingForceMultiplier) || !Mathf.Approximately(contractingForceMultiplier, FIPProgressionMod.settings.contractingForceMultiplier))
		{
			FIPProgressionMod.instance.WriteSettings();
			physicsTemperature = Mathf.Max(physicsTemperature, 100f);
		}
	}

	private void SetType(ResearchTabDef newTab)
	{
		if (base.CurTab != newTab)
		{
			base.CurTab = newTab;
			lastCurTab = newTab;
			selectionLocked = false;
			zoom = 1f;
			InitPhysics(instant: true);
		}
	}

	private static bool IsResearchNowModifier()
	{
		if (!Event.current.control)
		{
			return Event.current.command;
		}

		return true;
	}

	private void TryResearchNow(ResearchProjectDef def)
	{
		if (def == null)
		{
			return;
		}

		if (def.IsFinished)
		{
			Messages.Message("FIPProgression_QueueAlreadyFinished".Translate(def.LabelCap), MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (def == Find.ResearchManager.currentProj)
		{
			Messages.Message("FIPProgression_QueueAlreadyActive".Translate(def.LabelCap), MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		if (!def.CanStartNow)
		{
			List<string> list = GetLockedReasons(def);
			Messages.Message("Locked".Translate() + ((list.Count > 0) ? (": " + list[0]) : ""), MessageTypeDefOf.RejectInput, historical: false);
			return;
		}

		ResearchProjectDef currentProj = Find.ResearchManager.currentProj;
		AttemptBeginResearch(def);
		if (Find.ResearchManager.currentProj == def)
		{
			ResearchQueue.Remove(def);
			if (currentProj != null && currentProj != def && ResearchQueue.CanQueue(currentProj, out var _))
			{
				ResearchQueue.InsertFront(currentProj);
				Messages.Message("FIPProgression_ResearchNowRequeued".Translate(def.LabelCap, currentProj.LabelCap), MessageTypeDefOf.TaskCompletion, historical: false);
			}
		}
	}

	private void ToggleQueueEntry(ResearchProjectDef def)
	{
		string reason;
		if (ResearchQueue.Contains(def))
		{
			ResearchQueue.Remove(def);
			SoundDefOf.Tick_Low.PlayOneShotOnCamera();
		}
		else if (!ResearchQueue.CanQueue(def, out reason))
		{
			if (!reason.NullOrEmpty())
			{
				Messages.Message(reason, MessageTypeDefOf.RejectInput, historical: false);
			}
		}
		else
		{
			ResearchQueue.Add(def);
			SoundDefOf.Tick_High.PlayOneShotOnCamera();
		}
	}

	private void BuildQueueRows(List<ResearchProjectDef> queue)
	{
		queueRows.Clear();
		HashSet<string> hashSet = new HashSet<string>();
		ResearchProjectDef current = Find.ResearchManager?.currentProj;
		string currentRoot = ((current != null) ? ResearchQueueGroups.GroupRootOf(current) : null);
		if (current != null && currentRoot == null && State.queueActive == current.defName)
		{
			queueRows.Add(new QueueRow { def = current, isCurrent = true });
		}

		foreach (ResearchProjectDef item in queue)
		{
			string text = ResearchQueueGroups.GroupRootOf(item);
			if (text == null)
			{
				queueRows.Add(new QueueRow { def = item });
			}
			else
			{
				if (!hashSet.Add(text))
				{
					continue;
				}

				ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(text);
				if (namedSilentFail == null)
				{
					continue;
				}

				List<ResearchProjectDef> list = new List<ResearchProjectDef>();
				foreach (ResearchProjectDef item2 in queue)
				{
					if (ResearchQueueGroups.GroupRootOf(item2) == text)
					{
						list.Add(item2);
					}
				}

				EmitGroup(text, namedSilentFail, list);
			}
		}

		foreach (string root in ResearchQueueGroups.Roots)
		{
			if (hashSet.Add(root))
			{
				ResearchProjectDef namedSilentFail2 = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(root);
				if (namedSilentFail2 != null)
				{
					EmitGroup(root, namedSilentFail2, new List<ResearchProjectDef>());
				}
			}
		}

		void EmitGroup(string root, ResearchProjectDef rootDef, List<ResearchProjectDef> members)
		{
			bool flag = ResearchQueueGroups.IsCollapsed(root);
			queueRows.Add(new QueueRow { def = rootDef, groupRoot = root, isHeader = true, hiddenCount = (flag ? members.Count : 0) });
			if (flag)
			{
				return;
			}

			if (currentRoot == root)
			{
				queueRows.Add(new QueueRow { def = current, groupRoot = root, isCurrent = true });
			}

			foreach (ResearchProjectDef member in members)
			{
				queueRows.Add(new QueueRow { def = member, groupRoot = root });
			}
		}
	}

	private Rect GetQueueStripRect(Rect inRect, int count, float panelWidth)
	{
		if (count <= 0)
		{
			return default(Rect);
		}

		float num = 46f;
		float x = inRect.width - panelWidth - num - 6f;
		float num2 = TopBarHeight + 36f;
		float b = Mathf.Max(46f, inRect.height - num2 - BottomBarHeight - 10f);
		float height = Mathf.Min(5f + (float)count * 41f, b);
		return new Rect(x, num2, num, height);
	}

	private Rect GetQueueHoverRect(Rect compact)
	{
		if (compact.width <= 0f)
		{
			return default(Rect);
		}

		return new Rect(compact.x - 230f, compact.y, 230f + compact.width, compact.height);
	}

	private static int QueueSlotOf(int index, int dragIndex, int dragTarget)
	{
		if (dragIndex < 0 || dragTarget < 0)
		{
			return index;
		}

		if (index == dragIndex)
		{
			return dragTarget;
		}

		if (dragIndex < dragTarget && index > dragIndex && index <= dragTarget)
		{
			return index - 1;
		}

		if (dragIndex > dragTarget && index >= dragTarget && index < dragIndex)
		{
			return index + 1;
		}

		return index;
	}

	private void QueueDragBounds(int index, int shown, out int lo, out int hi)
	{
		lo = 0;
		hi = shown - 1;
		string groupRoot = queueRows[index].groupRoot;
		if (groupRoot != null)
		{
			lo = (hi = index);
			while (lo - 1 >= 0 && !queueRows[lo - 1].isHeader && queueRows[lo - 1].groupRoot == groupRoot)
			{
				lo--;
			}

			while (hi + 1 < shown && !queueRows[hi + 1].isHeader && queueRows[hi + 1].groupRoot == groupRoot)
			{
				hi++;
			}
		}
	}

	private int SnapQueueDragTarget(int dragIndex, int raw, int shown)
	{
		if (queueRows[dragIndex].groupRoot != null)
		{
			return raw;
		}

		int result = dragIndex;
		int num = int.MaxValue;
		for (int i = 0; i < shown; i++)
		{
			QueueRow queueRow = queueRows[i];
			if (!queueRow.isCurrent && (queueRow.groupRoot == null || queueRow.isHeader))
			{
				int num2 = Mathf.Abs(i - raw);
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}

		return result;
	}

	private bool QueueRowClicked(QueueRow row, Rect rowRect, Vector2 mousePos)
	{
		if (Event.current.type != EventType.MouseDown || !rowRect.Contains(mousePos))
		{
			return false;
		}

		if (row.isCurrent)
		{
			if (Event.current.button == 0)
			{
				JumpToProject(row.def);
			}

			Event.current.Use();
			return true;
		}

		if (row.isHeader)
		{
			if (Event.current.button == 1)
			{
				ResearchQueueGroups.RemoveGroup(row.groupRoot);
			}
			else
			{
				ResearchQueueGroups.ToggleCollapsed(row.groupRoot);
			}

			SoundDefOf.Tick_Low.PlayOneShotOnCamera();
			Event.current.Use();
			return true;
		}

		if (Event.current.button != 2 && IsResearchNowModifier())
		{
			TryResearchNow(row.def);
			Event.current.Use();
			return true;
		}

		if (Event.current.button == 1)
		{
			if (row.groupRoot != null)
			{
				SnoozeProject(row.def);
			}
			else
			{
				ResearchQueue.Remove(row.def);
			}

			SoundDefOf.Tick_Low.PlayOneShotOnCamera();
			Event.current.Use();
			return true;
		}

		return false;
	}

	private void DrawQueueRowLabel(QueueRow row, float entryY)
	{
		Rect rect = new Rect(queueHoverRect.x, entryY, 230f, 36f);
		Widgets.DrawBoxSolid(rect, row.isCurrent ? ColorQueueCurrentRow : ColorSearchResultsBg);
		float num = ((row.groupRoot != null && !row.isHeader) ? 14f : 0f);
		Rect rect2 = new Rect(rect.xMax - 52f, rect.y, 46f, rect.height);
		using (new TextBlock(GameFont.Tiny, TextAnchor.MiddleRight))
		{
			GUI.color = ColorSearchResultCost;
			Widgets.Label(rect2, (row.isHeader && row.hiddenCount > 0) ? ("+" + row.hiddenCount) : row.def.Cost.ToString("F0"));
			GUI.color = Color.white;
		}

		Rect rect3 = new Rect(rect.x + 6f + num, rect.y, rect2.x - rect.x - 10f - num, rect.height);
		using (new TextBlock(GameFont.Small, TextAnchor.MiddleLeft))
		{
			if (row.isHeader)
			{
				GUI.color = ColorQueueGroupHeader;
			}
			else if (row.isCurrent)
			{
				GUI.color = Color.white;
			}
			else if (row.def.IsFinished)
			{
				GUI.color = ColorEdgeFinished;
			}

			string str = (row.isHeader ? ((string)((ResearchQueueGroups.IsCollapsed(row.groupRoot) ? "▸ " : "▾ ") + row.def.LabelCap)) : ((string)row.def.LabelCap));
			Widgets.Label(rect3, str.Truncate(rect3.width));
			GUI.color = Color.white;
		}
	}

	private void DrawResearchQueue(List<ResearchProjectDef> queue)
	{
		if (queueRows.Count == 0 || queueStripRect.width <= 0f)
		{
			queueDragIndex = -1;
			return;
		}

		Rect rect = queueCompactRect;
		Widgets.DrawBoxSolid(rect, new Color(0f, 0f, 0f, 0.5f));
		GUI.color = new Color(1f, 1f, 1f, 0.12f);
		Widgets.DrawBox(rect);
		GUI.color = Color.white;
		List<ResearchProjectDef> activeProjectsCached = GetActiveProjectsCached(base.CurTab);
		float num = 41f;
		float num2 = rect.y + 5f;
		int num3 = Mathf.Max(1, Mathf.FloorToInt((rect.height - 5f) / num));
		bool flag = queueRows.Count > num3;
		int num4 = (flag ? (num3 - 1) : queueRows.Count);
		Vector2 vector = Event.current.mousePosition;
		Rect searchResultsWindowRect = SearchResultsWindowRect;
		if (searchResultsWindowRect.width > 0f && searchResultsWindowRect.Contains(vector))
		{
			vector = new Vector2(-9999f, -9999f);
		}

		if (queueDragIndex >= num4)
		{
			queueDragIndex = -1;
		}

		if (queueDragIndex >= 0 && (queueRows[queueDragIndex].isHeader || queueRows[queueDragIndex].isCurrent))
		{
			queueDragIndex = -1;
		}

		float num5 = 0f;
		int num6 = -1;
		int lo = 0;
		int hi = num4 - 1;
		if (queueDragIndex >= 0)
		{
			QueueDragBounds(queueDragIndex, num4, out lo, out hi);
			num5 = Mathf.Clamp(vector.y - queueDragGrabOffset, num2 + (float)lo * num, num2 + (float)hi * num);
			num6 = Mathf.Clamp(Mathf.RoundToInt((num5 - num2) / num), lo, hi);
			num6 = SnapQueueDragTarget(queueDragIndex, num6, num4);
			if (Mathf.Abs(vector.y - queueDragStartY) > 4f)
			{
				queueDragMoved = true;
			}
		}

		for (int i = 0; i < num4; i++)
		{
			QueueRow row = queueRows[i];
			int num7 = QueueSlotOf(i, queueDragIndex, num6);
			bool flag2 = i == queueDragIndex && queueDragMoved;
			float num8 = (flag2 ? num5 : (num2 + (float)num7 * num));
			Rect rect2 = new Rect(rect.x + 5f, num8, 36f, 36f);
			if (queueExpanded)
			{
				DrawQueueRowLabel(row, num8);
			}

			DrawBubble(rect2, row.def, 7f, activeProjectsCached, drawSilhouette: false, row.isHeader ? new Color? (ColorQueueGroupHeader) : ((Color? )null), ResearchNode.DynamicScalingMode && row.def.IsFoundation());
			if (row.groupRoot != null && !row.isHeader)
			{
				Widgets.DrawBoxSolid(new Rect(rect.x + 1f, num8, 2f, 36f), ColorQueueGroupTie);
			}

			if (!row.isCurrent)
			{
				using (new TextBlock(GameFont.Tiny, TextAnchor.LowerRight))
				{
					GUI.color = new Color(1f, 1f, 1f, 0.75f);
					Widgets.Label(rect2, (row.isHeader && row.hiddenCount > 0) ? ("+" + row.hiddenCount) : (num7 + 1).ToString());
					GUI.color = Color.white;
				}
			}

			Rect rect3 = (queueExpanded ? new Rect(queueHoverRect.x, num8, queueHoverRect.width, 36f) : rect2);
			if (flag2)
			{
				Widgets.DrawHighlight(rect2);
			}
			else if (queueDragIndex < 0 && rect3.Contains(vector))
			{
				Widgets.DrawHighlight(rect3);
			}

			if (QueueRowClicked(row, rect3, vector))
			{
				break;
			}

			if (Event.current.type == EventType.MouseDown && rect3.Contains(vector) && Event.current.button == 0)
			{
				queueDragIndex = i;
				queueDragMoved = false;
				queueDragStartY = vector.y;
				queueDragGrabOffset = vector.y - rect2.y;
				Event.current.Use();
			}
		}

		if (queueDragIndex >= 0 && Event.current.rawType == EventType.MouseUp)
		{
			if (queueDragMoved)
			{
				MoveQueueRow(queueDragIndex, num6);
			}
			else
			{
				JumpToProject(queueRows[queueDragIndex].def);
			}

			queueDragIndex = -1;
			queueDragMoved = false;
			if (Event.current.type == EventType.MouseUp)
			{
				Event.current.Use();
			}
		}

		if (!flag)
		{
			return;
		}

		Rect rect4 = new Rect(rect.x + 5f, num2 + (float)num4 * num, 36f, 36f);
		using (new TextBlock(GameFont.Tiny, TextAnchor.MiddleCenter))
		{
			GUI.color = new Color(1f, 1f, 1f, 0.6f);
			Widgets.Label(rect4, "+" + (queueRows.Count - num4));
			GUI.color = Color.white;
		}
	}

	private void TryPopOpenGroupChild(ResearchProjectDef def)
	{
		if (def == null || ResearchQueueGroups.GroupRootOf(def) == null || (State.snoozedNodes != null && State.snoozedNodes.Contains(def.defName)) || (State.nodeStates.TryGetValue(def.defName, out var value) && value == NodeState.Expanded))
		{
			return;
		}

		if (State.openedNodes == null)
		{
			State.openedNodes = new HashSet<string>();
		}

		State.openedNodes.Add(def.defName);
		State.nodeStates[def.defName] = NodeState.Expanded;
		if (FIPProgressionMod.settings.maxExpandedNodes > 0)
		{
			State.expandedNodeOrder.Remove(def.defName);
			State.expandedNodeOrder.Add(def.defName);
			while (State.expandedNodeOrder.Count > FIPProgressionMod.settings.maxExpandedNodes)
			{
				string oldestDefName = State.expandedNodeOrder[0];
				State.expandedNodeOrder.RemoveAt(0);
				if (State.nodeStates.TryGetValue(oldestDefName, out var value2) && value2 == NodeState.Expanded)
				{
					State.nodeStates[oldestDefName] = NodeState.Minimized;
					ResearchNode researchNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && n.def.defName == oldestDefName);
					if (researchNode != null)
					{
						researchNode.state = NodeState.Minimized;
					}
				}
			}
		}

		ResearchNode researchNode2 = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && !n.isGroupNode && n.def == def);
		if (researchNode2 != null && researchNode2.state != NodeState.Hidden)
		{
			researchNode2.state = NodeState.Expanded;
			researchNode2.RefreshRecollapsed();
			RefreshExpandedChildCounts();
			physicsTemperature = Mathf.Max(physicsTemperature, 100f);
			DefsOf.FIPProgression_ExpandingNode.PlayOneShotOnCamera();
		}
	}

	private void SnoozeProject(ResearchProjectDef def)
	{
		if (def != null)
		{
			State.nodeStates[def.defName] = NodeState.Minimized;
			if (State.snoozedNodes == null)
			{
				State.snoozedNodes = new HashSet<string>();
			}

			State.snoozedNodes.Add(def.defName);
			ResearchNode researchNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && !n.isGroupNode && n.def == def);
			if (researchNode != null)
			{
				researchNode.state = NodeState.Minimized;
				researchNode.RefreshRecollapsed();
			}

			ResearchQueue.Remove(def);
			ResearchQueueGroups.GroupOf.Remove(def.defName);
		}
	}

	private void TryFollowProject(ResearchProjectDef def)
	{
		if (def == null)
		{
			return;
		}

		if (ResearchQueueGroups.IsFollowed(def))
		{
			ResearchQueueGroups.RemoveGroup(def.defName);
			Messages.Message("FIPProgression_QueueFollowStopped".Translate(def.LabelCap), MessageTypeDefOf.TaskCompletion, historical: false);
			SoundDefOf.Tick_Low.PlayOneShotOnCamera();
		}
		else if (!ResearchQueueGroups.HasChildren(def))
		{
			ToggleQueueEntry(def);
		}
		else
		{
			Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("FIPProgression_QueueFollowConfirm".Translate(def.LabelCap), delegate
			{
				ResearchQueueGroups.AddGroup(def);
				SoundDefOf.Tick_High.PlayOneShotOnCamera();
			}));
		}
	}

	private void MoveQueueRow(int fromRow, int toRow)
	{
		if (fromRow < 0 || toRow < 0 || fromRow == toRow || fromRow >= queueRows.Count || toRow >= queueRows.Count)
		{
			return;
		}

		List<QueueRow> list = new List<QueueRow>(queueRows);
		QueueRow item = list[fromRow];
		list.RemoveAt(fromRow);
		list.Insert(toRow, item);
		List<string> defNames = ResearchQueue.DefNames;
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (string item2 in defNames)
		{
			if (ResearchQueueGroups.GroupOf.TryGetValue(item2, out var value))
			{
				if (!dictionary.TryGetValue(value, out var value2))
				{
					value2 = (dictionary[value] = new List<string>());
				}

				value2.Add(item2);
			}
		}

		List<string> list3 = new List<string>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (QueueRow item3 in list)
		{
			if (item3.isHeader)
			{
				if (!ResearchQueueGroups.IsCollapsed(item3.groupRoot) || !dictionary.TryGetValue(item3.groupRoot, out var value3))
				{
					continue;
				}

				foreach (string item4 in value3)
				{
					if (hashSet.Add(item4))
					{
						list3.Add(item4);
					}
				}
			}
			else if (!item3.isCurrent && hashSet.Add(item3.def.defName))
			{
				list3.Add(item3.def.defName);
			}
		}

		foreach (string item5 in defNames)
		{
			if (hashSet.Add(item5))
			{
				list3.Add(item5);
			}
		}

		defNames.Clear();
		defNames.AddRange(list3);
		SoundDefOf.Tick_High.PlayOneShotOnCamera();
	}

	private void JumpToProject(ResearchProjectDef proj)
	{
		SoundDefOf.Click.PlayOneShotOnCamera();
		ResearchNode researchNode = nodes.FirstOrDefault((ResearchNode n) => !n.isPhantom && !n.isGroupNode && n.def == proj);
		if (researchNode != null)
		{
			selectedNode = researchNode;
			selectedProject = proj;
			selectionLocked = true;
			cameraOffset = -researchNode.pos;
			cachedCameraOffsets[$"{base.CurTab.defName}_{currentEra}_{GodModeReveal}"] = cameraOffset;
		}
	}

	private float GetExpandedNodeSize(ResearchNode node)
	{
		return (node.UsesLargeNodeStyle ? (NodeSizeExpanded * 2.6f) : (NodeSizeExpanded * node.DynamicScale)) * zoom * node.customScale;
	}

	private static bool IsOverNode(Vector2 screenPos, Vector2 mousePos, float size, bool square)
	{
		if (!square)
		{
			return Vector2.Distance(screenPos, mousePos) < size / 2f;
		}

		if (Mathf.Abs(mousePos.x - screenPos.x) < size / 2f)
		{
			return Mathf.Abs(mousePos.y - screenPos.y) < size / 2f;
		}

		return false;
	}

	private void DrawBubble(Rect rect, ResearchProjectDef proj, float iconPadding, List<ResearchProjectDef> activeProjs, bool drawSilhouette = false, Color? bubbleTint = null, bool square = false, Color? iconTint = null)
	{
		Texture2D image = ((!proj.IsFinished) ? ((!activeProjs.Contains(proj)) ? (square ? TexSquare : TexBubble) : (square ? TexOrangeSquare : TexOrangeBubble)) : (square ? TexGreenSquare : TexGreenBubble));
		if (bubbleTint.HasValue)
		{
			GUI.color = bubbleTint.Value;
		}

		GUI.DrawTexture(rect, image);
		if (bubbleTint.HasValue)
		{
			GUI.color = Color.white;
		}

		if (proj.ProgressPercent > 0f && !proj.IsFinished)
		{
			float progressPercent = proj.ProgressPercent;
			GUI.color = ColorBubbleProgress;
			GUI.DrawTextureWithTexCoords(new Rect(rect.x, rect.y + rect.height * (1f - progressPercent), rect.width, rect.height * progressPercent), square ? TexSquare : TexBubble, new Rect(0f, 0f, 1f, progressPercent));
			GUI.color = Color.white;
		}

		CachedProjInfo projInfo = GetProjInfo(proj);
		Rect rect2 = rect.ContractedBy(iconPadding);
		Color? color = (drawSilhouette ? new Color? (new Color(0.1f, 0.1f, 0.1f, 0.8f)) : iconTint);
		if (projInfo.hasEmergence && TechLevelIcons.TryGetValue(projInfo.emergenceLevel, out var value))
		{
			if (color.HasValue)
			{
				GUI.color = color.Value;
			}

			Widgets.DrawTextureFitted(rect2, value, 1f);
			if (color.HasValue)
			{
				GUI.color = Color.white;
			}
		}
		else if (projInfo.hasCustomIcon && projInfo.customTex != null)
		{
			if (color.HasValue)
			{
				GUI.color = color.Value;
			}

			Widgets.DrawTextureFitted(rect2, projInfo.customTex, 1f);
			if (color.HasValue)
			{
				GUI.color = Color.white;
			}
		}
		else
		{
			Def iconDef = projInfo.iconDef;
			if (iconDef != null)
			{
				Color color2 = Color.white;
				TerrainDef terrainDef = iconDef as TerrainDef;
				ThingDef thingDef = iconDef as ThingDef;
				List<StuffCategoryDef> list = null;
				Material uiIconMaterial = null;
				if (terrainDef != null)
				{
					color2 = terrainDef.uiIconColor;
					terrainDef.uiIconColor = color ?? color2;
				}
				else if (thingDef != null)
				{
					color2 = thingDef.uiIconColor;
					thingDef.uiIconColor = color ?? color2;
					if (color.HasValue)
					{
						list = thingDef.stuffCategories;
						thingDef.stuffCategories = null;
						uiIconMaterial = thingDef.uiIconMaterial;
						thingDef.uiIconMaterial = null;
					}
				}

				if (color.HasValue)
				{
					GUI.color = color.Value;
				}

				if (!TryDrawHalfTurnIcon(rect2, iconDef, color))
				{
					Widgets.DefIcon(rect2, iconDef, null, 1f, null, drawPlaceholder: false, color);
				}

				if (color.HasValue)
				{
					GUI.color = Color.white;
				}

				if (terrainDef != null)
				{
					terrainDef.uiIconColor = color2;
				}
				else if (thingDef != null)
				{
					thingDef.uiIconColor = color2;
					if (list != null)
					{
						thingDef.stuffCategories = list;
					}

					if (color.HasValue)
					{
						thingDef.uiIconMaterial = uiIconMaterial;
					}
				}
			}
		}

		if (projInfo.markerTex != null)
		{
			float num = rect.width * 0.45f;
			GUI.DrawTexture(new Rect(rect.xMax - num * 0.9f, rect.y - num * 0.1f, num, num), projInfo.markerTex);
		}
	}

	private static bool TryDrawHalfTurnIcon(Rect rect, Def iconDef, Color? iconColor)
	{
		if (!(iconDef is ThingDef { IsFrame: false } thingDef))
		{
			return false;
		}

		if (thingDef.uiIconAngle == 0f || Mathf.Abs(Mathf.DeltaAngle(thingDef.uiIconAngle, 180f)) > 0.01f)
		{
			return false;
		}

		if (thingDef.uiIcon == null || thingDef.uiIcon == BaseContent.BadTex)
		{
			return false;
		}

		if (Event.current.type != EventType.Repaint)
		{
			return true;
		}

		Material material;
		Texture2D iconFor = Widgets.GetIconFor(thingDef, out material);
		if (iconFor == null)
		{
			return true;
		}

		rect.position += new Vector2(thingDef.uiIconOffset.x * rect.size.x, thingDef.uiIconOffset.y * rect.size.y);
		Color color = GUI.color;
		if (iconColor.HasValue)
		{
			GUI.color = iconColor.Value;
		}
		else if (material != null)
		{
			GUI.color = Color.white;
		}
		else
		{
			GUI.color = (thingDef.MadeFromStuff ? thingDef.GetColorForStuff(GenStuff.DefaultStuffFor(thingDef)) : thingDef.uiIconColor);
		}

		float num = (float)iconFor.width / (float)iconFor.height;
		rect = ((num < 1f) ? rect.MiddlePart(num, 1f) : rect.MiddlePart(1f, num));
		Rot4 defaultPlacingRot = thingDef.defaultPlacingRot;
		Vector2 vector = new Vector2(iconFor.width, iconFor.height);
		Rect rect2 = new Rect(0f, 0f, 1f, 1f);
		if (thingDef.graphicData != null)
		{
			vector = (defaultPlacingRot.IsHorizontal ? thingDef.graphicData.drawSize.Rotated() : thingDef.graphicData.drawSize);
			if (thingDef.uiIconPath.NullOrEmpty() && thingDef.graphicData.linkFlags != LinkFlags.None)
			{
				rect2 = new Rect(0f, 0.5f, 0.25f, 0.25f);
			}
		}

		Rect rect3 = new Rect(0f, 0f, vector.x, vector.y);
		float num2 = ((rect3.width / rect3.height < rect.width / rect.height) ? (rect.height / rect3.height) : (rect.width / rect3.width));
		num2 *= GenUI.IconDrawScale(thingDef);
		rect3.width *= num2;
		rect3.height *= num2;
		rect3.x = rect.x + rect.width / 2f - rect3.width / 2f;
		rect3.y = rect.y + rect.height / 2f - rect3.height / 2f;
		GenUI.DrawTextureWithMaterial(rect3, iconFor, material, new Rect(rect2.x + rect2.width, rect2.y + rect2.height, 0f - rect2.width, 0f - rect2.height));
		GUI.color = color;
		return true;
	}

	public override void Notify_ClickOutsideWindow()
	{
		base.Notify_ClickOutsideWindow();
		base.quickSearchWidget.Unfocus();
	}

	public static float GetAdvancementProgressRaw(TechLevel playerEra, ResearchTabDef tab, out int finished, out int total)
	{
		if (FIPProgressionMod.settings.advancementTiedTo == AdvancementType.Foundations)
		{
			List<ResearchProjectDef> list = DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => x.techLevel == playerEra && x.tab == tab && x.HasModExtension<ResearchFoundationExtension>()).ToList();
			total = list.Count;
			finished = list.Count((ResearchProjectDef x) => x.IsFinished);
		}
		else
		{
			List<ResearchProjectDef> list2 = DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef x) => x.techLevel == playerEra && x.tab == tab && !x.HasModExtension<EmergenceExtension>()).ToList();
			total = Mathf.Max(1, Mathf.RoundToInt((float)list2.Count * FIPProgressionMod.settings.eraCompletionPercentage));
			finished = list2.Count((ResearchProjectDef x) => x.IsFinished);
		}

		if (total <= 0)
		{
			return 1f;
		}

		return Mathf.Clamp01((float)finished / (float)total);
	}

	private float GetAdvancementProgress(out int finished, out int total)
	{
		return GetAdvancementProgressRaw(Faction.OfPlayer.def.techLevel, base.CurTab, out finished, out total);
	}

	private List<string> GetLockedReasons(ResearchProjectDef proj)
	{
		List<string> list = new List<string>();
		ResearchProjectDef researchProjectDef = selectedProject;
		ResearchTabDef researchTabDef = base.curTabInt;
		selectedProject = proj;
		base.curTabInt = proj.tab;
		GUI.BeginGroup(new Rect(-9999f, -9999f, 1f, 1f));
		DrawStartButton(new Rect(0f, 0f, 1f, 1f));
		GUI.EndGroup();
		selectedProject = researchProjectDef;
		base.curTabInt = researchTabDef;
		List<string> list2 = MainTabWindow_Research.lockedReasons;
		if (list2 != null && list2.Count > 0)
		{
			list.AddRange(list2);
		}

		return list;
	}

	private static bool IsMysteryNode(ResearchNode node)
	{
		if (node.isPhantom || node.isGroupNode)
		{
			return false;
		}

		if (node.state == NodeState.Expanded)
		{
			return false;
		}

		return !(State.openedNodes?.Contains(node.def.defName) ?? false);
	}

	private bool HasVisibleResearch(ResearchNode node, HashSet<ResearchNode> visited)
	{
		if (!visited.Add(node))
		{
			return false;
		}

		foreach (ResearchEdge nodeEdge in node.nodeEdges)
		{
			ResearchNode researchNode = ((nodeEdge.from == node) ? nodeEdge.to : nodeEdge.from);
			if (researchNode.isPhantom)
			{
				continue;
			}

			if (!researchNode.isGroupNode)
			{
				if (researchNode.state != NodeState.Hidden)
				{
					return true;
				}
			}
			else if (HasVisibleResearch(researchNode, visited))
			{
				return true;
			}
		}

		return false;
	}

	private void DrawScaledLabel(Rect rect, string text, float zoom, float baseFontSize = 12f)
	{
		if (zoom < 0.4f)
		{
			int fontSize = Mathf.RoundToInt(baseFontSize * (zoom / 0.4f));
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = fontSize,
				alignment = TextAnchor.UpperCenter,
				wordWrap = true
			};
			gUIStyle.normal.textColor = Color.white;
			GUI.Label(rect, text, gUIStyle);
		}
		else
		{
			Text.Anchor = TextAnchor.UpperCenter;
			Text.Font = GameFont.Tiny;
			Widgets.Label(rect, text);
		}
	}

	private void DrawScaledResearchLabels(ResearchNode node, Vector2 screenPos, float nodeSize, float zoom)
	{
		GameFont font = ((!(zoom < 0.6f)) ? ((!(zoom > 1.2f)) ? GameFont.Small : GameFont.Medium) : GameFont.Tiny);
		float num = 200f * zoom;
		Rect rect = new Rect(screenPos.x - num / 2f, screenPos.y + nodeSize / 2f + 2f * zoom, num, 500f);
		if (zoom < 0.4f)
		{
			float num2 = zoom / 0.4f;
			int fontSize = Mathf.RoundToInt(12f * num2);
			int fontSize2 = Mathf.RoundToInt(11f * num2);
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = fontSize,
				alignment = TextAnchor.UpperCenter,
				wordWrap = true,
				padding = new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(0, 0, 0, 0)
			};
			gUIStyle.normal.textColor = Color.white;
			GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.label)
			{
				fontSize = fontSize2,
				alignment = TextAnchor.UpperCenter,
				wordWrap = true,
				padding = new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(0, 0, 0, 0)
			};
			gUIStyle2.normal.textColor = Color.white;
			float num3 = gUIStyle.CalcHeight(new GUIContent(node.def.LabelCap), num);
			GUI.Label(rect, node.def.LabelCap, gUIStyle);
			GUI.Label(new Rect(rect.x, rect.y + num3 - 1f * zoom, rect.width, 500f), node.cachedSubLabel, gUIStyle2);
		}
		else
		{
			Text.Anchor = TextAnchor.UpperCenter;
			Text.Font = font;
			Widgets.Label(rect, node.def.LabelCap);
			float cachedTitleHeight = node.GetCachedTitleHeight(font, num, zoom);
			Text.Font = GameFont.Tiny;
			Widgets.Label(new Rect(rect.x, rect.y + cachedTitleHeight, rect.width, 500f), node.cachedSubLabel);
		}
	}
}
