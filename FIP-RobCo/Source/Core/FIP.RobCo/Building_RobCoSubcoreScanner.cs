using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.RobCo;

public class Building_RobCoSubcoreScanner : Building_SubcoreScanner
{
	private Graphic foregroundGraphic;
	public override void DynamicDrawPhaseAt(DrawPhase phase, Vector3 drawLoc, bool flip = false)
	{
		base.DynamicDrawPhaseAt(phase, drawLoc, flip);
		if (phase != DrawPhase.Draw || base.Occupant == null)
		{
			return;
		}

		string text = null;
		if (def.defName == "SubcoreSoftscanner")
		{
			text = "FIP-RobCo/Buildings/SubcoreSoftscanner/RobCo_SubcoreSoftscannerTop";
		}
		else if (def.defName == "SubcoreRipscanner")
		{
			text = "FIP-RobCo/Buildings/SubcoreRipscanner/RobCo_SubcoreRipscannerTop";
		}

		if (text != null)
		{
			if (foregroundGraphic == null)
			{
				foregroundGraphic = GraphicDatabase.Get<Graphic_Multi>(text, ShaderDatabase.Cutout, def.graphicData.drawSize, Color.white);
			}

			foregroundGraphic.Draw(drawLoc + Altitudes.AltIncVect * 2f, base.Rotation, this);
		}
	}
}
