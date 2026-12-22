using RimWorld;
using Verse;

namespace FIP.Progression;

public static class Extensions
{
	public static string ToFIPAgeLabel(this TechLevel level)
	{
		return level switch
		{
			TechLevel.Animal => "FIPProgression_AgeWastelander".Translate(), 
			TechLevel.Neolithic => "FIPProgression_AgeTribal".Translate(), 
			TechLevel.Medieval => "FIPProgression_AgeRaider".Translate(), 
			TechLevel.Industrial => "FIPProgression_AgeSettler".Translate(), 
			TechLevel.Spacer => "FIPProgression_AgeOldWorld".Translate(), 
			TechLevel.Ultra => "FIPProgression_AgePreWar".Translate(), 
			TechLevel.Archotech => "FIPProgression_AgePreWar".Translate(), 
			_ => level.ToStringHuman().CapitalizeFirst(), 
		};
	}

	public static bool IsFoundation(this ResearchNode node)
	{
		if (!node.isPhantom)
		{
			return node.def.IsFoundation();
		}
		return false;
	}

	public static bool IsFoundation(this ResearchProjectDef def)
	{
		return def.HasModExtension<ResearchFoundationExtension>();
	}
}
