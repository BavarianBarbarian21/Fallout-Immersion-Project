using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.PrewarRelics;

[HarmonyPatch(typeof(TerrainDefGenerator_Stone), "ImpliedTerrainDefs")]
public static class RubbleTerrainTextures
{
	private static IEnumerable<TerrainDef> Postfix(IEnumerable<TerrainDef> __result)
	{
		foreach (TerrainDef terrain in __result)
		{
			string texture = ((Def)terrain).defName switch
			{
				"FIP_RubbleBlock_Rough" => "RubbleRough",
				"FIP_RubbleBlock_RoughHewn" => "RubbleHewn",
				"FIP_RubbleBlock_Smooth" => "RubbleSmooth",
				_ => null,
			};
			if (texture != null)
			{
				terrain.texturePath = "FIP-Arktos/PrewarRelics/Terrain/Arktos_" + texture;
				terrain.pollutedTexturePath = terrain.texturePath;
			}

			yield return terrain;
		}
	}
}
