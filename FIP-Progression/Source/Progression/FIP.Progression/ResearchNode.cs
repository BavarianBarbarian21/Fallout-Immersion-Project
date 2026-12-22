using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.Progression;

[HotSwappable]
public class ResearchNode
{
	public ResearchProjectDef def;

	public Vector2 pos;

	public Vector2 dampVelocity;

	public Vector2 drawPos;

	public Vector2 velocity;

	public NodeState state;

	public bool isDragging;

	public int edgeCount;

	public bool isAnchor;

	public Vector2 anchorPosition;

	public int nodeIndex;

	public string cachedKey;

	public float cachedMass;

	public float cachedWeight;

	public float collisionRadius;

	public float customScale = 1f;

	public Vector2 lastRepulsionForce;

	public Vector2 lastAttractionForce;

	public Vector2 lastCenterForce;

	public bool isPhantom;

	public bool isHistorical;

	public TechLevel phantomEra;

	public bool isGroupNode;

	public GroupNodeDef groupNodeDef;

	public bool isFoundation;

	public bool isEmergence;

	public bool isFinishedCache;

	public bool canStartNowCache;

	public bool isLockedCache;

	public bool matchesSearchCache;

	public int childCount;

	public int expandedChildCount;

	public float smoothedScale = -1f;

	public bool isRecollapsedCache;

	public HashSet<ResearchNode> connectedNodes = new HashSet<ResearchNode>();

	public List<ResearchEdge> nodeEdges = new List<ResearchEdge>();

	public string cachedSubLabel;

	public float cachedPhase;

	public float cachedTitleHeight_Tiny;

	public float cachedTitleHeight_Small;

	public float cachedTitleHeight_Medium;

	public float lastCachedZoom = -1f;

	public List<string> cachedSearchTerms;

	public const float DynamicScaleStep = 0.62f;

	public const float DynamicScaleMax = 2.4f;

	public const float RecollapsedScale = 0.5f;

	public const float LockedScale = 0.6f;

	public static bool DynamicScalingMode => FIPProgressionMod.settings?.dynamicScalingMode ?? false;

	public bool UsesLargeNodeStyle
	{
		get
		{
			if (!isEmergence)
			{
				if (isFoundation)
				{
					return !DynamicScalingMode;
				}
				return false;
			}
			return true;
		}
	}

	public bool DrawAsSquare
	{
		get
		{
			if (isFoundation && !isPhantom)
			{
				return DynamicScalingMode;
			}
			return false;
		}
	}

	public float TargetDynamicScale
	{
		get
		{
			if (!DynamicScalingMode || UsesLargeNodeStyle)
			{
				return 1f;
			}
			return Mathf.Min(1f + (Mathf.Sqrt((float)expandedChildCount + 1f) - 1f) * 0.62f, 2.4f);
		}
	}

	public float DynamicScale
	{
		get
		{
			if (!(smoothedScale < 0f))
			{
				return smoothedScale;
			}
			return TargetDynamicScale;
		}
	}

	public float CollapsedShrink
	{
		get
		{
			if (!isRecollapsedCache)
			{
				return 1f;
			}
			return 0.5f;
		}
	}

	public float RadiusMultiplier
	{
		get
		{
			if (!UsesLargeNodeStyle)
			{
				return DynamicScale;
			}
			return 1.95f;
		}
	}

	public float SpacingMultiplier
	{
		get
		{
			if (state != NodeState.Dot && state != NodeState.Minimized)
			{
				return 1f;
			}
			return 0.5f;
		}
	}

	public void RefreshRecollapsed()
	{
		isRecollapsedCache = state == NodeState.Minimized && !isPhantom && !isGroupNode && (isFinishedCache || (State.openedNodes?.Contains(def.defName) ?? false));
	}

	public void UpdateSmoothedScale(float dt)
	{
		float targetDynamicScale = TargetDynamicScale;
		if (smoothedScale < 0f || dt >= 1f)
		{
			smoothedScale = targetDynamicScale;
			return;
		}
		smoothedScale = Mathf.Lerp(smoothedScale, targetDynamicScale, 1f - Mathf.Exp(-9f * dt));
		if (Mathf.Abs(smoothedScale - targetDynamicScale) < 0.002f)
		{
			smoothedScale = targetDynamicScale;
		}
	}

	public float GetDynamicScale(NodeState currentState)
	{
		float dynamicScale = DynamicScale;
		if (currentState != NodeState.Dot && currentState != NodeState.Minimized)
		{
			return dynamicScale;
		}
		dynamicScale = Mathf.Sqrt(dynamicScale);
		return dynamicScale * CollapsedShrink;
	}

	public float GetCachedTitleHeight(GameFont font, float labelWidth, float zoom)
	{
		if (lastCachedZoom != zoom)
		{
			cachedTitleHeight_Tiny = 0f;
			cachedTitleHeight_Small = 0f;
			cachedTitleHeight_Medium = 0f;
			lastCachedZoom = zoom;
		}
		return font switch
		{
			GameFont.Tiny => (cachedTitleHeight_Tiny > 0f) ? cachedTitleHeight_Tiny : (cachedTitleHeight_Tiny = Text.CalcHeight(def.LabelCap, labelWidth)), 
			GameFont.Medium => (cachedTitleHeight_Medium > 0f) ? cachedTitleHeight_Medium : (cachedTitleHeight_Medium = Text.CalcHeight(def.LabelCap, labelWidth)), 
			_ => (cachedTitleHeight_Small > 0f) ? cachedTitleHeight_Small : (cachedTitleHeight_Small = Text.CalcHeight(def.LabelCap, labelWidth)), 
		};
	}

	public float GetNodeSize(float baseSize, NodeState currentState)
	{
		if (!UsesLargeNodeStyle)
		{
			return baseSize * GetDynamicScale(currentState);
		}
		if (currentState != NodeState.Minimized)
		{
			return baseSize * 2.275f;
		}
		return baseSize * 2.4375f * CollapsedShrink;
	}
}
