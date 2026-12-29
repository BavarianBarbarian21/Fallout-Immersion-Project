using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.PrewarRelics;

[HarmonyPatch(typeof(MapGenerator), "GenerateContentsIntoMap")]
public static class UrbanRockReplacementPatch
{
	public static bool TargetBiome(string id)
	{
		return id == "Arktos_Crater" || id == "Arktos_Ruin";
	}

	[HarmonyPostfix]
	public static void ReplaceNaturalRockWithRubble(Map map)
	{
		if (map != null && TargetBiome(map.Biome?.defName))
		{
			Replace(map);
		}
	}

	public static void Replace(Map map)
	{
		ThingDef rubble = PrewarRelicsDefOf.FIP_RubbleBlock;
		Dictionary<TerrainDef, TerrainDef> dictionary = new Dictionary<TerrainDef, TerrainDef>();
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef d) => d.IsNonResourceNaturalRock && d != rubble))
		{
			if (item.building.naturalTerrain != null)
			{
				dictionary[item.building.naturalTerrain] = rubble.building.naturalTerrain;
			}

			if (item.building.leaveTerrain != null)
			{
				dictionary[item.building.leaveTerrain] = rubble.building.leaveTerrain;
			}

			TerrainDef namedSilentFail = DefDatabase<TerrainDef>.GetNamedSilentFail(((Def)item).defName + "_Smooth");
			TerrainDef namedSilentFail2 = DefDatabase<TerrainDef>.GetNamedSilentFail(((Def)rubble).defName + "_Smooth");
			if (namedSilentFail != null && namedSilentFail2 != null)
			{
				dictionary[namedSilentFail] = namedSilentFail2;
			}
		}

		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool enabled = map.regionAndRoomUpdater.Enabled;
		map.regionAndRoomUpdater.Enabled = false;
		try
		{
			foreach (IntVec3 allCell in map.AllCells)
			{
				TerrainDef key = map.terrainGrid.TerrainAt(allCell);
				TerrainDef val = map.terrainGrid.UnderTerrainAt(allCell);
				if (dictionary.TryGetValue(key, out var value))
				{
					map.terrainGrid.SetTerrain(allCell, value);
					num++;
				}

				if (val != null && dictionary.TryGetValue(val, out value))
				{
					map.terrainGrid.SetUnderTerrain(allCell, value);
					num++;
				}
			}

			foreach (Thing item2 in map.listerThings.AllThings.ToList())
			{
				bool flag = item2.def != rubble && item2.def.IsNonResourceNaturalRock && item2.def.building.mineableThing?.thingCategories?.Contains(ThingCategoryDefOf.StoneChunks) == true;
				bool flag2 = item2.def != PrewarRelicsDefOf.FIP_PileOfRubble && (item2.def.thingCategories?.Contains(ThingCategoryDefOf.StoneChunks) ?? false);
				if (flag || flag2)
				{
					IntVec3 position = item2.Position;
					int hitPoints = item2.HitPoints;
					int maxHitPoints = item2.MaxHitPoints;
					bool flag3 = ForbidUtility.IsForbidden(item2, Faction.OfPlayer);
					item2.Destroy((DestroyMode)0);
					Thing val2 = GenSpawn.Spawn(flag ? rubble : PrewarRelicsDefOf.FIP_PileOfRubble, position, map, (WipeMode)0);
					if (flag)
					{
						val2.HitPoints = Math.Max(1, (int)Math.Round((float)val2.MaxHitPoints * (float)hitPoints / (float)maxHitPoints));
						num2++;
					}
					else
					{
						ForbidUtility.SetForbidden(val2, flag3, false);
						num3++;
					}
				}
			}
		}
		finally
		{
			map.regionAndRoomUpdater.Enabled = enabled;
		}

		Log.Message($"[FIP Rubble] {((Def)map.Biome).defName}: converted {num2} rocks, {num} stone surfaces and {num3} loose chunks. Ore and constructed floors retained.");
	}
}
