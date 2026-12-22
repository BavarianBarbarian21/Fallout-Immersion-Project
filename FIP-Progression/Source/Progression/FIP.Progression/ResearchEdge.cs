namespace FIP.Progression;

public class ResearchEdge
{
	public ResearchNode from;

	public ResearchNode to;

	public bool isGroupEdge;

	public int childSlot;

	public int siblingCount = 1;
}
