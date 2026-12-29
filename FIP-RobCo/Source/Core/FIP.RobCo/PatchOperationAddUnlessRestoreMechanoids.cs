using System.Xml;
using Verse;

namespace FIP.RobCo;

public class PatchOperationAddUnlessRestoreMechanoids : PatchOperationAdd
{
	protected override bool ApplyWorker(XmlDocument xml)
	{
		if (PatchOperationReplaceUnlessRestoreMechanoids.OnlyImmersiveMechanoidsRequested())
		{
			return base.ApplyWorker(xml);
		}

		return true;
	}
}
