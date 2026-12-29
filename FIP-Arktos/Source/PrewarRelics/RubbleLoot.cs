using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace FIP.PrewarRelics;

public static class RubbleLoot
{
	public readonly struct Entry
	{
		public readonly string Id, Package;
		public readonly int Weight, Min, Max;
		public Entry(string id, int weight, int min, int max, string package = null)
		{
			Id = id;
			Weight = weight;
			Min = min;
			Max = max;
			Package = package;
		}

		public ThingDef Resolve() => (Package == null || ModsConfig.IsActive(Package)) ? DefDatabase<ThingDef>.GetNamedSilentFail(Id) : null;
	}

	public static readonly Entry[] Extras =
	{
		new Entry("Plasteel", 12, 1, 3),
		new Entry("ComponentIndustrial", 35, 1, 1),
		new Entry("ComponentSpacer", 2, 1, 1),
		new Entry("Chocolate", 30, 1, 3),
		new Entry("VBE_RawTea", 30, 1, 3, "VanillaExpanded.VBrewE"),
		new Entry("VBE_RawCoffee", 30, 1, 3, "VanillaExpanded.VBrewE"),
		new Entry("VCE_RawSugar", 30, 1, 3, "VanillaExpanded.VCookE"),
		new Entry("VRecyclingE_ReclaimedBiopack", 12, 1, 1, "VanillaExpanded.Recycling"),
		new Entry("VRecyclingE_ReactiveChempack", 8, 1, 1, "VanillaExpanded.Recycling"),
		new Entry("VRecyclingE_StabilizedAlloypack", 6, 1, 1, "VanillaExpanded.Recycling"),
		new Entry("VRecyclingE_VolatileToxpack", 6, 1, 1, "VanillaExpanded.Recycling"),
		new Entry("VRecyclingE_RadioactiveIsotopack", 3, 1, 1, "VanillaExpanded.Recycling")
	};
	public const int SnowGlobePercent = 6, BobbleheadPercent = 15, WastePercent = 2, BasicMaterialPercent = 30;
	private static List<ThingDef> globes, heads, foods;
	public static List<ThingDef> SnowGlobes() => globes ?? (globes = DefDatabase<ThingDef>.AllDefs.Where(d => d.defName.StartsWith("FIP_SnowGlobe_")).OrderBy(d => d.defName).ToList());
	public static List<ThingDef> Bobbleheads() => heads ?? (heads = ModsConfig.IsActive("FIP.Bobbleheads") ? DefDatabase<ThingDef>.AllDefs.Where(d => d.defName.StartsWith("FIP_Bobblehead_") && d.thingCategories?.Any(c => c.defName == "FIP_Bobbleheads") == true).OrderBy(d => d.defName).ToList() : new List<ThingDef>());
	public static List<ThingDef> PreservedFoods() => foods ?? (foods = ModsConfig.IsActive("Rick.FCP.PreWarFood") ? DefDatabase<ThingDef>.AllDefs.Where(d => string.Equals(d.modContentPack?.PackageId, "rick.fcp.prewarfood", StringComparison.OrdinalIgnoreCase) && d.IsIngestible && !d.IsDrug).ToList() : new List<ThingDef>());
	public static ThingDef ChooseSnowGlobe(SnowGlobeCollection collection)
	{
		var available = SnowGlobes().Where(d => collection == null || collection.Weight(d) > 0f).ToList();
		return available.Count == 0 ? null : available.RandomElement();
	}

	private static ThingDefCountClass SmallMaterial()
	{
		string[] names =
		{
			"WoodLog",
			"Steel",
			"FIP_Concrete"
		};
		return new ThingDefCountClass(DefDatabase<ThingDef>.GetNamed(names[Rand.Range(0, names.Length)]), Rand.RangeInclusive(1, 3));
	}

	private static ThingDefCountClass NormalFind()
	{
		var available = Extras.Where(e => e.Resolve() != null).ToList();
		var food = PreservedFoods();
		int total = available.Sum(e => e.Weight) + (food.Count > 0 ? 90 : 0), ticket = Rand.Range(0, total);
		foreach (var entry in available)
		{
			if (ticket < entry.Weight)
				return new ThingDefCountClass(entry.Resolve(), Rand.RangeInclusive(entry.Min, entry.Max));
			ticket -= entry.Weight;
		}

		return food.Count > 0 ? new ThingDefCountClass(food.RandomElement(), Rand.RangeInclusive(1, 2)) : SmallMaterial();
	}

	public static IEnumerable<ThingDefCountClass> Roll(bool search)
	{
		if (!search)
		{
			yield return new ThingDefCountClass(DefDatabase<ThingDef>.GetNamed("FIP_Concrete"), 20);
			int bonus = Rand.Range(0, 100);
			string name = bonus < 15 ? "WoodLog" : bonus < 29 ? "Steel" : bonus < 30 ? "Wastepack" : null;
			var def = name == null ? null : DefDatabase<ThingDef>.GetNamedSilentFail(name);
			if (def != null)
				yield return new ThingDefCountClass(def, name == "Wastepack" ? 1 : Rand.RangeInclusive(1, 3));
			yield break;
		}

		int roll = Rand.Range(0, 100);
		if (roll < SnowGlobePercent)
		{
			var globe = ChooseSnowGlobe(Current.Game?.GetComponent<SnowGlobeCollection>());
			if (globe != null)
				yield return new ThingDefCountClass(globe, 1);
			yield break;
		}

		if (roll < SnowGlobePercent + BobbleheadPercent)
		{
			var pool = Bobbleheads();
			yield return pool.Count > 0 ? new ThingDefCountClass(pool.RandomElement(), 1) : NormalFind();
			yield break;
		}

		if (roll < SnowGlobePercent + BobbleheadPercent + WastePercent)
		{
			var waste = DefDatabase<ThingDef>.GetNamedSilentFail("Wastepack");
			yield return waste != null ? new ThingDefCountClass(waste, 1) : SmallMaterial();
			yield break;
		}

		yield return roll < SnowGlobePercent + BobbleheadPercent + WastePercent + BasicMaterialPercent ? SmallMaterial() : NormalFind();
	}

	public static IEnumerable<Thing> Generate(bool search)
	{
		foreach (var drop in Roll(search))
		{
			int left = drop.count;
			while (left > 0)
			{
				var item = ThingMaker.MakeThing(drop.thingDef);
				item.stackCount = Math.Min(left, item.def.stackLimit);
				left -= item.stackCount;
				if (item.def.defName.StartsWith("FIP_SnowGlobe_"))
					Current.Game?.GetComponent<SnowGlobeCollection>()?.Register(item.def);
				yield return item;
			}
		}
	}
}
