using System.Xml;
using Verse;

namespace FIP.RobCo;

public class PatchOperationRemoveUnlessRestoreMechanoids : PatchOperationRemove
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
