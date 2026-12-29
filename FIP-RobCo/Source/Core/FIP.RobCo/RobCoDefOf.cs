using RimWorld;
using Verse;

namespace FIP.RobCo;

[DefOf]
internal static class RobCoDefOf
{
	public static GeneDef RobCo_Gene_SynthComponents;
	public static GeneDef RobCo_Gene_SynthBody;
	public static GeneDef RobCo_Gene_Courser;
	public static GeneDef RobCo_Gene_SystemOfCells;
	public static GeneDef RobCo_Gene_WithinOneStem;
	public static GeneDef RobCo_Gene_DreadfullyDistinct;
	public static GeneDef RobCo_Gene_TallWhiteFountain;
	public static GeneDef RobCo_Gene_Interlinked;
	public static GeneDef RobCo_Gene_AgainstTheDark;
	public static GeneDef RobCo_Gene_BloodBlackNothingness;
	public static GeneDef RobCo_Gene_ThinkTankCore;
	public static GeneDef RobCo_Gene_Biosphere;
	public static GeneDef RobCo_Gene_ThinkTankEyes;
	public static GeneDef RobCo_Gene_Lobotomized;
	public static XenotypeDef RobCo_ThinkTank;
	public static BodyTypeDef RobCo_ThinkTankBodyType;
	public static HeadTypeDef RobCo_ThinkTankHead;
	public static ThingDef RobCo_Gen1Synth;
	static RobCoDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(RobCoDefOf));
	}
}
