using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.RobCo;

public class Building_RobCoMechGestator : Building_MechGestator
{
	private Graphic glowGraphic;
	private Graphic softGlowGraphic;
	protected override void DrawAt(Vector3 drawLoc, bool flip = false)
	{
		base.DrawAt(drawLoc, flip);
		if (!base.PoweredOn)
		{
			return;
		}

		string text = null;
		string text2 = null;
		if (def.defName == "MechGestator")
		{
			text = "FIP-RobCo/Buildings/MechGestator/RobCo_MechGestatorGlassGlow";
		}
		else if (def.defName == "LargeMechGestator")
		{
			text = "FIP-RobCo/Buildings/LargeMechGestator/RobCo_LargeMechGestatorGlassGlow";
			text2 = "FIP-RobCo/Buildings/LargeMechGestator/RobCo_LargeMechGestatorGlassGlowSoft";
		}
		else if (def.defName == "RobCo_UndergroundMechanicLair")
		{
			text = "FIP-RobCo/Buildings/UndergroundMechanicalLair/RobCo_MechGestatorGlassGlow";
			text2 = "FIP-RobCo/Buildings/UndergroundMechanicalLair/RobCo_MechGestatorGlassGlowSoft";
		}

		if (text2 != null)
		{
			if (softGlowGraphic == null)
			{
				softGlowGraphic = MakeGlowGraphic(text2);
			}

			DrawGlowLayer(softGlowGraphic, drawLoc, 1f);
		}

		if (text != null)
		{
			if (glowGraphic == null)
			{
				glowGraphic = MakeGlowGraphic(text);
			}

			DrawGlowLayer(glowGraphic, drawLoc, 2f);
		}
	}

	private Graphic MakeGlowGraphic(string texturePath)
	{
		if (def.defName == "RobCo_UndergroundMechanicLair")
		{
			return GraphicDatabase.Get<Graphic_Single>(texturePath, ShaderDatabase.MoteGlow, def.graphicData.drawSize, Color.white);
		}

		return GraphicDatabase.Get<Graphic_Multi>(texturePath, ShaderDatabase.MoteGlow, def.graphicData.drawSize, Color.white);
	}

	private void DrawGlowLayer(Graphic graphic, Vector3 drawLoc, float subLayerOffset)
	{
		if (def.defName == "RobCo_UndergroundMechanicLair")
		{
			drawLoc.y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.03658537f * subLayerOffset;
			graphic.Draw(drawLoc, Rot4.North, this);
		}
		else
		{
			drawLoc.y = AltitudeLayer.BuildingBelowTop.AltitudeFor() + 0.03658537f * subLayerOffset;
			graphic.Draw(drawLoc, base.Rotation, this);
		}
	}
}
