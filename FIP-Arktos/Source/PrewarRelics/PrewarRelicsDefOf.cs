using RimWorld;
using Verse;

namespace FIP.PrewarRelics;

[DefOf]
public static class PrewarRelicsDefOf
{
	public static ThingDef FIP_PileOfRubble;
	public static ThingDef FIP_RubbleBlock;
	static PrewarRelicsDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(PrewarRelicsDefOf));
	}
}
