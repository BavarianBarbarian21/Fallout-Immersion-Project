using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.RobCo;

public class GenStep_RobCoVaultThreats : GenStep
{
	public override int SeedPart => 18042026;

	public override void Generate(Map map, GenStepParams parms)
	{
		BuildVaultFacility(map);
		if (map.Parent is RobCoVaultSite robCoVaultSite)
		{
			robCoVaultSite.EnsureMapInitialized(map);
		}
	}

	private static void BuildVaultFacility(Map map)
	{
		IntVec3 center = map.Center;
		CellRect rect = new CellRect(center.x - 18, center.z - 13, 37, 27);
		TerrainDef named = DefDatabase<TerrainDef>.GetNamed("Concrete");
		IntVec3 item = new IntVec3(center.x, 0, rect.minZ);
		IntVec3 item2 = new IntVec3(center.x, 0, rect.maxZ);
		BuildRoomShell(rect, map, named, new HashSet<IntVec3> { item, item2 }, prepareCells: true);
		CellRect rect2 = new CellRect(center.x - 6, center.z - 5, 13, 11);
		IntVec3 item3 = new IntVec3(center.x, 0, rect2.minZ);
		BuildRoomShell(rect2, map, named, new HashSet<IntVec3> { item3 }, prepareCells: false);
		BuildWallLine(rect.minX + 1, rect2.minX - 1, center.z, new IntVec3(rect2.minX - 3, 0, center.z), map);
		BuildWallLine(rect2.maxX + 1, rect.maxX - 1, center.z, new IntVec3(rect2.maxX + 3, 0, center.z), map);
		MapGenerator.UsedRects.Add(rect.ExpandedBy(4));
	}

	private static void BuildRoomShell(CellRect rect, Map map, TerrainDef floor, HashSet<IntVec3> doorCells, bool prepareCells)
	{
		foreach (IntVec3 item in rect)
		{
			if (item.InBounds(map))
			{
				if (prepareCells)
				{
					ClearCellForStructure(item, map);
					map.terrainGrid.SetTerrain(item, floor);
					map.roofGrid.SetRoof(item, RoofDefOf.RoofConstructed);
				}

				if (item.x == rect.minX || item.x == rect.maxX || item.z == rect.minZ || item.z == rect.maxZ)
				{
					SpawnSteelBarrier(item, map, doorCells.Contains(item));
				}
			}
		}
	}

	private static void BuildWallLine(int minX, int maxX, int z, IntVec3 doorCell, Map map)
	{
		for (int i = minX; i <= maxX; i++)
		{
			IntVec3 intVec = new IntVec3(i, 0, z);
			if (intVec.InBounds(map))
			{
				SpawnSteelBarrier(intVec, map, intVec == doorCell);
			}
		}
	}

	private static void SpawnSteelBarrier(IntVec3 cell, Map map, bool door)
	{
		GenSpawn.Spawn(ThingMaker.MakeThing(door ? ThingDefOf.Door : ThingDefOf.Wall, ThingDefOf.Steel), cell, map);
	}

	private static void ClearCellForStructure(IntVec3 cell, Map map)
	{
		foreach (Thing item in cell.GetThingList(map).ToList())
		{
			if ((int)(item.def.category - 2) <= 2)
			{
				item.Destroy();
			}
		}
	}
}
