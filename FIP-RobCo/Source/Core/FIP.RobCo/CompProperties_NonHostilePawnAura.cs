using Verse;

namespace FIP.RobCo;

public class CompProperties_NonHostilePawnAura : CompProperties
{
	public HediffDef hediffDef;
	public float radius = 8f;
	public int refreshTicks = 60;
	public bool toolUserOnly = true;
	public bool humanlikeOnly;
	public bool mechanoidOnly;
	public bool alliesOnly;
	public bool sameFactionOnly;
	public bool mapWide;
	public bool affectSelf;
	public string targetThingDefName;
	public CompProperties_NonHostilePawnAura() => compClass = typeof(CompNonHostilePawnAura);
}
