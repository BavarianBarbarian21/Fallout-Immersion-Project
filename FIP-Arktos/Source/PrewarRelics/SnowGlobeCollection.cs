using System.Collections.Generic;
using Verse;

namespace FIP.PrewarRelics;

public sealed class SnowGlobeCollection : GameComponent
{
	private HashSet<string> found = new HashSet<string>();
	public SnowGlobeCollection(Game game)
	{
	}

	public float Weight(ThingDef globe)
	{
		return found.Contains(((Def)globe).defName) ? 0f : 1f;
	}

	public void Register(ThingDef globe)
	{
		if (globe != null && ((Def)globe).defName.StartsWith("FIP_SnowGlobe_"))
		{
			found.Add(((Def)globe).defName);
		}
	}

	public override void ExposeData()
	{
		Scribe_Collections.Look<string>(ref found, "FIP_FoundSnowGlobes", (LookMode)1);
		if ((int)Scribe.mode == 4 && found == null)
		{
			found = new HashSet<string>();
		}
	}
}
