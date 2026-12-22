using RimWorld;
using Verse;

namespace FIP.Progression;

[DefOf]
public static class DefsOf
{
	public static ResearchTabDef Main;

	[MayRequireAnomaly]
	public static ResearchTabDef Anomaly;

	[MayRequire("vanillaexpanded.gravship")]
	public static ResearchTabDef VGE_Gravtech;

	[MayRequire("vanillaexpanded.gravship")]
	public static ResearchProjectDef BasicGravtech;

	public static SoundDef FIPProgression_ExpandingNode;

	public static SoundDef FIPProgression_CollapsingNode;

	public static SoundDef FIPProgression_Discovery;

	static DefsOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(DefsOf));
	}
}
