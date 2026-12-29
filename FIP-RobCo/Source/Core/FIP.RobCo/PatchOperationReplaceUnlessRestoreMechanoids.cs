using System.Xml;
using Verse;

namespace FIP.RobCo;

public class PatchOperationReplaceUnlessRestoreMechanoids : PatchOperationReplace
{
	protected override bool ApplyWorker(XmlDocument xml)
	{
		if (OnlyImmersiveMechanoidsRequested())
		{
			return base.ApplyWorker(xml);
		}

		return true;
	}

	internal static bool OnlyImmersiveMechanoidsRequested()
	{
		return RobCoMod.Settings?.onlyImmersiveMechanoids ?? true;
	}
}
