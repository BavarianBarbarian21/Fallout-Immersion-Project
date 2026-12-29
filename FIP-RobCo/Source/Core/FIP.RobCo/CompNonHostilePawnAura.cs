using System;
using RimWorld;
using Verse;

namespace FIP.RobCo;

public class CompNonHostilePawnAura : ThingComp
{
	public CompProperties_NonHostilePawnAura Props => (CompProperties_NonHostilePawnAura)props;

	public override void CompTick()
	{
		if (!(parent is Pawn source) || !source.Spawned || source.Dead || source.Downed || !source.IsHashIntervalTick(Math.Max(1, Props.refreshTicks)))
			return;
		foreach (var target in source.Map.mapPawns.AllPawnsSpawned)
		{
			if ((!Props.affectSelf && target == source) || target.Dead || target.health == null || target.HostileTo(source))
				continue;
			if (!Props.mapWide && !target.Position.InHorDistOf(source.Position, Props.radius))
				continue;
			if (Props.toolUserOnly && !target.RaceProps.ToolUser)
				continue;
			if (Props.humanlikeOnly && !target.RaceProps.Humanlike)
				continue;
			if (Props.mechanoidOnly && !target.RaceProps.IsMechanoid)
				continue;
			if (Props.targetThingDefName != null && target.def.defName != Props.targetThingDefName)
				continue;
			if (Props.alliesOnly && !Allied(source.Faction, target.Faction))
				continue;
			if (Props.sameFactionOnly && source.Faction != target.Faction)
				continue;
			var hediff = target.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef) ?? target.health.AddHediff(Props.hediffDef);
			var expiry = hediff.TryGetComp<HediffComp_Disappears>();
			if (expiry != null)
				expiry.ticksToDisappear = Math.Max(90, Props.refreshTicks * 3);
		}
	}

	private static bool Allied(Faction source, Faction target) => source != null && target != null && (source == target || (source.IsPlayer && target.IsPlayer) || source.RelationKindWith(target) == FactionRelationKind.Ally);
}
