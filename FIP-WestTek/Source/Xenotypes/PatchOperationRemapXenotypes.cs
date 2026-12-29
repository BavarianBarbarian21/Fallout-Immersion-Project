using System.Globalization;
using System.Linq;
using System.Xml;
using Verse;

namespace FIP.WestTek
{
	public sealed class PatchOperationRemapXenotypes : PatchOperation
	{
		public string xpath;
		public string source;
		protected override bool ApplyWorker(XmlDocument xml)
		{
			var pools = xml.SelectNodes(xpath);
			if (pools.Count == 0)
				return false;
			foreach (XmlNode pool in pools)
				foreach (var original in pool.ChildNodes.OfType<XmlElement>().ToList())
				{
					if (source != null && original.Name != source)
						continue;
					var name = WestTekXenotypePolicy.ReplacementName(original.Name);
					if (name == original.Name)
						continue;
					var existing = pool.SelectSingleNode(name);
					if (existing != null)
					{
						var weight = decimal.Parse(existing.InnerText, CultureInfo.InvariantCulture) + decimal.Parse(original.InnerText, CultureInfo.InvariantCulture);
						existing.InnerText = weight.ToString(CultureInfo.InvariantCulture);
						pool.RemoveChild(original);
					}
					else
					{
						var replacement = xml.CreateElement(name);
						foreach (XmlAttribute attribute in original.Attributes)
							replacement.Attributes.Append((XmlAttribute)attribute.CloneNode(true));
						replacement.InnerXml = original.InnerXml;
						pool.ReplaceChild(replacement, original);
					}
				}

			return true;
		}
	}
}
