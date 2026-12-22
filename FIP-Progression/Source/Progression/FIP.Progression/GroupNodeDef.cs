using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.Progression;

public class GroupNodeDef : Def
{
	public string texPath;

	public ResearchTabDef tab;

	public TechLevel techLevel;

	public List<ResearchProjectDef> prerequisites;

	public List<GroupNodeDef> groupPrerequisites;

	private Texture2D resolvedTex;

	public Texture2D GetTexture()
	{
		if (resolvedTex == null && !texPath.NullOrEmpty())
		{
			resolvedTex = ContentFinder<Texture2D>.Get(texPath, reportFailure: false);
		}
		return resolvedTex;
	}
}
