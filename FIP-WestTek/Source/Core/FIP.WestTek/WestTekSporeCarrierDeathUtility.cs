using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FIP.WestTek;

public static class WestTekSporeCarrierDeathUtility
{
	public static bool ShouldFertilizeOnDeath(Pawn pawn)
	{
		if (pawn == null || pawn.genes == null)
		{
			return false;
		}

		if (!pawn.Spawned || pawn.Map == null)
		{
			return false;
		}

		return pawn.genes.HasActiveGene(WestTekDefOf.WestTek_Gene_SporeCarrier);
	}

	public static void FertilizeDeathArea(Map map, IntVec3 center)
	{
		if (map == null)
		{
			return;
		}

		TerrainDef namedSilentFail = DefDatabase<TerrainDef>.GetNamedSilentFail("SoilRich");
		if (namedSilentFail == null)
		{
			Log.Warning("[FIP.WestTek] Could not find TerrainDef SoilRich for Spore Carrier death fertility.");
			return;
		}

		foreach (IntVec3 item in CellsInSquare(center, 1))
		{
			if (item.InBounds(map) && CanReplaceTerrain(map, item, namedSilentFail))
			{
				map.terrainGrid.SetTerrain(item, namedSilentFail);
				FilthMaker.TryMakeFilth(item, map, ThingDefOf.Filth_Dirt);
			}
		}
	}

	private static IEnumerable<IntVec3> CellsInSquare(IntVec3 center, int radius)
	{
		for (int x = -radius; x <= radius; x++)
		{
			for (int z = -radius; z <= radius; z++)
			{
				yield return new IntVec3(center.x + x, center.y, center.z + z);
			}
		}
	}

	private static bool CanReplaceTerrain(Map map, IntVec3 cell, TerrainDef targetTerrain)
	{
		TerrainDef terrainDef = map.terrainGrid.TerrainAt(cell);
		if (terrainDef == null)
		{
			return false;
		}

		if (terrainDef == targetTerrain)
		{
			return false;
		}

		if (terrainDef.fertility >= targetTerrain.fertility)
		{
			return false;
		}

		if (terrainDef.IsWater || terrainDef.IsFloor)
		{
			return false;
		}

		if (terrainDef.passability == Traversability.Impassable)
		{
			return false;
		}

		if (map.edificeGrid[cell] != null)
		{
			return false;
		}

		return true;
	}
}
