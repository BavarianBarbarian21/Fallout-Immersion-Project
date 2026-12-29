using RimWorld;
using Verse;

namespace FIP.WestTek;

public sealed class CompProperties_BehemothEquipment : CompProperties
{
	public CompProperties_BehemothEquipment()
	{
		compClass = typeof(CompBehemothEquipment);
	}
}

public sealed class CompBehemothEquipment : ThingComp
{
	public override void PostPostMake()
	{
		base.PostPostMake();
		Pawn pawn = (Pawn)parent;
		if (pawn.equipment == null)
			pawn.equipment = new Pawn_EquipmentTracker(pawn);
	}

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		Pawn pawn = (Pawn)parent;
		if (pawn.equipment == null)
			pawn.equipment = new Pawn_EquipmentTracker(pawn);
		if (respawningAfterLoad || pawn.equipment.Primary != null || weaponIssued)
			return;
		ThingDef weapon = DefDatabase<ThingDef>.GetNamed("WestTek_BehemothFireHydrantClub");
		ThingWithComps club = (ThingWithComps)ThingMaker.MakeThing(weapon, ThingDefOf.Steel);
		PawnGenerator.PostProcessGeneratedGear(club, pawn);
		pawn.equipment.AddEquipment(club);
		weaponIssued = true;
	}

	private bool weaponIssued;
	public override void PostExposeData()
	{
		base.PostExposeData();
		Scribe_Values.Look(ref weaponIssued, "behemothWeaponIssued");
	}
}
