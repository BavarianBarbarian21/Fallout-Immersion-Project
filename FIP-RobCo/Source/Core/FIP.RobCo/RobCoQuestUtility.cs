using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FIP.RobCo;

public static class RobCoQuestUtility
{
	public const int TicksPerDay = 60000;
	public const int OfferDelayTicks = 840000;
	public const int CourierExpiryTicks = 420000;
	public static PlanetTile PlayerTile => Find.AnyPlayerHomeMap?.Tile ?? Find.WorldObjects.Settlements.FirstOrDefault((Settlement s) => s.Faction != null && s.Faction.IsPlayer)?.Tile ?? Find.WorldObjects.Caravans.FirstOrDefault((Caravan c) => c.Faction != null && c.Faction.IsPlayer)?.Tile ?? PlanetTile.Invalid;

	public static List<Faction> EligibleCourierFactions()
	{
		HashSet<Faction> factionsWithBases = (
			from settlement in Find.WorldObjects.Settlements
			where settlement.Faction != null && !settlement.Faction.IsPlayer
			select settlement.Faction).ToHashSet();
		List<Faction> list = Find.FactionManager.AllFactionsListForReading.Where((Faction faction) => faction != null && !faction.IsPlayer && !faction.def.hidden && factionsWithBases.Contains(faction)).ToList();
		if (list.Count > 0)
		{
			return list;
		}

		return Find.FactionManager.AllFactionsListForReading.Where((Faction faction) => faction != null && !faction.IsPlayer).ToList();
	}

	public static bool TryFindSiteTile(int minDistance, int maxDistance, out PlanetTile tile)
	{
		PlanetTile playerTile = PlayerTile;
		if (!playerTile.Valid)
		{
			tile = PlanetTile.Invalid;
			return false;
		}

		if (TileFinder.TryFindPassableTileWithTraversalDistance(playerTile, minDistance, maxDistance, out var result, IsUnusedWorldTile, ignoreFirstTilePassability: false, TileFinderMode.Near))
		{
			tile = result;
			return true;
		}

		int maxDist = Math.Max(100, maxDistance + 40);
		if (TileFinder.TryFindPassableTileWithTraversalDistance(playerTile, 1, maxDist, out result, IsUnusedWorldTile, ignoreFirstTilePassability: false, TileFinderMode.Near))
		{
			tile = result;
			return true;
		}

		tile = PlanetTile.Invalid;
		return false;
		static bool IsUnusedWorldTile(PlanetTile candidate)
		{
			return !Find.WorldObjects.AnyWorldObjectAt(candidate);
		}
	}

	public static string FormatOptionLabel(RobCoPlatinumQuestBranchDef branch, Faction faction)
	{
		return "RobCoQuestOptionLabel".Translate(branch.courierNumber, faction.Name, GetBranchChipTitle(branch)).Resolve();
	}

	public static string FormatOfferText(IEnumerable<(RobCoPlatinumQuestBranchDef branch, Faction faction)> options)
	{
		string text = string.Join("\n", options.Select(((RobCoPlatinumQuestBranchDef branch, Faction faction) option) => "- " + FormatOptionLabel(option.branch, option.faction)));
		return "RobCoQuestOfferText".Translate(text).Resolve();
	}

	public static string GetBranchChipTitle(RobCoPlatinumQuestBranchDef branch)
	{
		return ("RobCoQuestBranch." + branch.defName + ".ChipTitle").Translate().Resolve();
	}

	public static string GetBranchStage2LetterLabel(RobCoPlatinumQuestBranchDef branch)
	{
		return ("RobCoQuestBranch." + branch.defName + ".Stage2LetterLabel").Translate().Resolve();
	}

	public static string GetBranchStage2LetterText(RobCoPlatinumQuestBranchDef branch)
	{
		return ("RobCoQuestBranch." + branch.defName + ".Stage2LetterText").Translate().Resolve();
	}

	public static void SendLetter(string label, string text, LetterDef letterDef, LookTargets lookTargets = null)
	{
		Find.LetterStack.ReceiveLetter(label, text, letterDef, lookTargets ?? LookTargets.Invalid);
	}

	public static void DestroyWorldObject(WorldObject worldObject)
	{
		if (worldObject != null && Find.WorldObjects.Contains(worldObject))
		{
			worldObject.Destroy();
		}
	}
}
