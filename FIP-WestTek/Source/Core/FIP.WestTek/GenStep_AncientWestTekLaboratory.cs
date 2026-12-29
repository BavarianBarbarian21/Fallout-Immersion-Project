using RimWorld;
using RimWorld.BaseGen;
using Verse;

namespace FIP.WestTek;

public class GenStep_AncientWestTekLaboratory : GenStep_AncientComplex
{
	protected override void GenerateComplex(Map map, ResolveParams parms)
	{
		BaseGen.globalSettings.map = map;
		BaseGen.symbolStack.Push("ancientWestTekLaboratory", parms);
		BaseGen.Generate();
	}
}
