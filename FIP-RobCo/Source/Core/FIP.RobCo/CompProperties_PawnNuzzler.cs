using Verse;

namespace FIP.RobCo;

public class CompProperties_PawnNuzzler : CompProperties
{
	public float nuzzleMtbHours = 12f;
	public float radius = 18f;
	public CompProperties_PawnNuzzler()
	{
		compClass = typeof(CompPawnNuzzler);
	}
}
