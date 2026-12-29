using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace FIP.WestTek;

public sealed class PawnRenderSubWorker_WestTekGeneBody : PawnRenderSubWorker
{
	private static Gene BodyGeneFor(Pawn pawn)
	{
		return pawn?.genes?.GenesListForReading.FirstOrDefault((Gene g) => g.Active && !string.IsNullOrEmpty(g.def.GetModExtension<WestTekBodyAppearanceExtension>()?.texPath));
	}

	public static WestTekBodyAppearanceExtension AppearanceFor(Pawn pawn)
	{
		return BodyGeneFor(pawn)?.def.GetModExtension<WestTekBodyAppearanceExtension>();
	}

	private static bool HasSuppressedBody(Pawn pawn)
	{
		if (pawn == null)
		{
			return false;
		}

		return pawn.genes?.GenesListForReading.Any((Gene g) => !g.Active && !string.IsNullOrEmpty(g.def.GetModExtension<WestTekBodyAppearanceExtension>()?.texPath)) == true;
	}

	private static HeadTypeDef SelectHead(Pawn pawn, IEnumerable<HeadTypeDef> options)
	{
		List<HeadTypeDef> list = options.Where((HeadTypeDef h) => (h.gender == Gender.None || h.gender == pawn.gender) && (h.requiredGenes == null || h.requiredGenes.All((GeneDef g) => pawn.genes.HasActiveGene(g)))).ToList();
		if (list.Count == 0)
		{
			return null;
		}

		float num = list.Sum((HeadTypeDef h) => h.selectionWeight);
		float num2 = (float)((uint)(pawn.thingIDNumber * -1640531535) % 104729u) / 104729f * num;
		foreach (HeadTypeDef item in list)
		{
			num2 -= item.selectionWeight;
			if (num2 <= 0f)
			{
				return item;
			}
		}

		return list[list.Count - 1];
	}

	private static HeadTypeDef HeadFor(Pawn pawn)
	{
		Gene gene = BodyGeneFor(pawn);
		if (gene != null && gene.def.forcedHeadTypes?.Count > 0)
		{
			if (!gene.def.forcedHeadTypes.Contains(pawn.story.headType))
			{
				return SelectHead(pawn, gene.def.forcedHeadTypes);
			}

			return null;
		}

		if (!HasSuppressedBody(pawn))
		{
			return null;
		}

		if (!pawn.genes.GenesListForReading.Any((Gene g) => !g.Active && !string.IsNullOrEmpty(g.def.GetModExtension<WestTekBodyAppearanceExtension>()?.texPath) && (g.def.forcedHeadTypes?.Contains(pawn.story.headType) ?? false)))
		{
			return null;
		}

		Gene gene2 = pawn.genes.GenesListForReading.FirstOrDefault(delegate (Gene g)
		{
			if (g.Active)
			{
				List<HeadTypeDef> forcedHeadTypes = g.def.forcedHeadTypes;
				if (forcedHeadTypes == null)
				{
					return false;
				}

				return forcedHeadTypes.Count > 0;
			}

			return false;
		});
		Pawn pawn2 = pawn;
		IEnumerable<HeadTypeDef> enumerable = gene2?.def.forcedHeadTypes;
		return SelectHead(pawn2, enumerable ?? DefDatabase<HeadTypeDef>.AllDefsListForReading.Where((HeadTypeDef h) => h.randomChosen));
	}

	public static Color? SkinColorFor(Pawn pawn)
	{
		Color? result = null;
		int num = int.MinValue;
		if (pawn?.genes == null)
		{
			return null;
		}

		foreach (Gene item in pawn.genes.GenesListForReading)
		{
			if (item.Active)
			{
				WestTekBodyAppearanceExtension modExtension = item.def.GetModExtension<WestTekBodyAppearanceExtension>();
				if (modExtension != null && modExtension.useSkinColorOverride && modExtension.colorPriority >= num && item.def.skinColorOverride.HasValue)
				{
					result = item.def.skinColorOverride.Value;
					num = modExtension.colorPriority;
				}
			}
		}

		if (!result.HasValue && HasSuppressedBody(pawn))
		{
			foreach (Gene item2 in pawn.genes.GenesListForReading)
			{
				if (item2.Active)
				{
					if (item2.def.skinIsHairColor)
					{
						return pawn.story.HairColor;
					}

					if (item2.def.skinColorOverride.HasValue)
					{
						result = item2.def.skinColorOverride;
					}
				}
			}

			Color valueOrDefault = result.GetValueOrDefault();
			if (!result.HasValue)
			{
				valueOrDefault = pawn.story.SkinColorBase;
				result = valueOrDefault;
			}
		}

		return result;
	}

	public override void EditMaterial(PawnRenderNode node, PawnDrawParms parms, ref Material material)
	{
		if (material == null)
		{
			return;
		}

		WestTekBodyAppearanceExtension westTekBodyAppearanceExtension = ((node.Props.tagDef?.defName == "Body") ? AppearanceFor(parms.pawn) : null);
		HeadTypeDef headTypeDef = ((node.Props.tagDef?.defName == "Head" && parms.rotDrawMode != RotDrawMode.Dessicated) ? HeadFor(parms.pawn) : null);
		Color? color = SkinColorFor(parms.pawn);
		if (westTekBodyAppearanceExtension != null || headTypeDef != null || color.HasValue)
		{
			Color color2 = material.color;
			if (color.HasValue && parms.rotDrawMode != RotDrawMode.Dessicated && !parms.pawn.Drawer.renderer.StatueColor.HasValue)
			{
				color2 = ((parms.rotDrawMode == RotDrawMode.Rotting) ? PawnRenderUtility.GetRottenColor(color.Value) : color.Value);
			}

			string text = ((parms.rotDrawMode == RotDrawMode.Dessicated && !string.IsNullOrEmpty(westTekBodyAppearanceExtension?.dessicatedTexPath)) ? westTekBodyAppearanceExtension.dessicatedTexPath : westTekBodyAppearanceExtension?.texPath);
			if (headTypeDef != null)
			{
				text = headTypeDef.graphicPath;
			}

			Graphic graphic = (string.IsNullOrEmpty(text) ? node.PrimaryGraphic?.GetColoredVersion(material.shader, color2, node.PrimaryGraphic.ColorTwo) : GraphicDatabase.Get<Graphic_Multi>(text, material.shader, node.PrimaryGraphic?.drawSize ?? Vector2.one, color2));
			if (graphic != null)
			{
				material = graphic.MatAt(parms.facing);
			}
		}
	}
}
