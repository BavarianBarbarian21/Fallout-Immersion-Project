using RimWorld;
using RimWorld.BaseGen;
using Verse;

namespace FIP.WestTek;

public class SymbolResolver_AncientWestTekLaboratory : SymbolResolver_AncientComplex_Base
{
	protected override LayoutDef DefaultLayoutDef => DefDatabase<LayoutDef>.GetNamed("WestTek_AncientWestTekLaboratory_Loot");

	public override void Resolve(ResolveParams rp)
	{
		ResolveParams resolveParams = rp;
		resolveParams.floorDef = TerrainDefOf.PackedDirt;
		BaseGen.symbolStack.Push("outdoorsPath", resolveParams);
		BaseGen.symbolStack.Push("ensureCanReachMapEdge", rp);
		ResolveComplex(rp);
	}
}
