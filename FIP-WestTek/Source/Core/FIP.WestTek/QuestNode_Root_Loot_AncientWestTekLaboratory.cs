using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FIP.WestTek;

public class QuestNode_Root_Loot_AncientWestTekLaboratory : QuestNode_Root_Loot_AncientComplex
{
	protected override LayoutDef LayoutDef => DefDatabase<LayoutDef>.GetNamed("WestTek_AncientWestTekLaboratory_Loot");
	protected override SitePartDef SitePartDef => DefDatabase<SitePartDef>.GetNamed("WestTek_AncientWestTekLaboratory");

	protected override bool BeforeRunInt()
	{
		return ModLister.CheckBiotech("Ancient West Tek laboratory");
	}

	protected override void RunInt()
	{
		Slate slate = QuestGen.slate;
		if (!slate.TryGet<bool>("discovered", out var _))
		{
			slate.Set("discovered", var: false);
		}

		base.RunInt();
	}
}
