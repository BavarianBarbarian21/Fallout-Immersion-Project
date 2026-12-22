using System.Collections.Generic;
using Verse;

namespace FIP.Progression;

public static class ModCompat
{
	private static readonly Dictionary<string, bool> cache = new Dictionary<string, bool>();

	public static bool IsActive(string packageId)
	{
		if (cache.TryGetValue(packageId, out var value))
		{
			return value;
		}
		value = ModsConfig.IsActive(packageId) || ModLister.GetActiveModWithIdentifier(packageId, ignorePostfix: true) != null;
		cache[packageId] = value;
		return value;
	}
}
