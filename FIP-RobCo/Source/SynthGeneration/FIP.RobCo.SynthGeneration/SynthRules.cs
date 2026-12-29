using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public static class SynthRules
{
	public const string Mind = "RobCo_Gene_SynthComponents";
	public const string AI = "RobCo_Gene_ArtificialIntelligence";
	public const string Reset = "RobCo_Gene_MemoryReset";
	public const string Courser = "RobCo_Gene_Courser";
	public const string Factory = "RobCo_FactorySettings";
	public const string Adult = "RobCo_FactoryMindset";
	public const string FactoryHediff = "RobCo_FactoryConditioning";
	public static readonly string[] Functions = new string[7]
	{
		"RobCo_Gene_SystemOfCells",
		"RobCo_Gene_WithinOneStem",
		"RobCo_Gene_DreadfullyDistinct",
		"RobCo_Gene_TallWhiteFountain",
		"RobCo_Gene_Interlinked",
		"RobCo_Gene_AgainstTheDark",
		"RobCo_Gene_BloodBlackNothingness"
	};
	public static readonly string[] Cores = new string[4]
	{
		"RobCo_Gene_SynthComponents",
		"RobCo_Gene_ArtificialIntelligence",
		"RobCo_Gene_MemoryReset",
		"RobCo_Gene_Courser"
	};
	public static bool Gen1(Pawn p)
	{
		return p?.def?.defName == "RobCo_Gen1Synth";
	}

	public static bool Has(Pawn p, string id)
	{
		return p != null && p.genes?.GenesListForReading.Any((Gene g) => g.Active && g.def.defName == id) == true;
	}

	public static bool Synthetic(Pawn p)
	{
		return Cores.Any((string id) => Has(p, id));
	}

	public static bool FactoryChild(Pawn p)
	{
		return p?.story?.Childhood?.defName == "RobCo_FactorySettings";
	}

	public static int Generation(Pawn p)
	{
		return p?.genes?.Xenotype?.defName switch
		{
			"RobCo_Gen2Synth" => 2,
			"RobCo_Gen3Synth" => 3,
			"RobCo_Gen4Synth" => 4,
			_ => 0,
		};
	}

	public static bool Intellectual(WorkTypeDef w)
	{
		return w != null && ((w.workTags & WorkTags.Intellectual) != WorkTags.None || (w.relevantSkills?.Contains(SkillDefOf.Intellectual) ?? false));
	}

	public static Gene Add(Pawn p, string id, bool exo = false)
	{
		return p.genes.AddGene(DefDatabase<GeneDef>.GetNamed(id), exo);
	}

	public static void FactorySetup(Pawn p)
	{
		if (p?.story != null)
		{
			p.story.Childhood = DefDatabase<BackstoryDef>.GetNamed("RobCo_FactorySettings");
			if (p.DevelopmentalStage == DevelopmentalStage.Adult)
			{
				p.story.Adulthood = DefDatabase<BackstoryDef>.GetNamed("RobCo_FactoryMindset");
			}

			p.Notify_DisabledWorkTypesChanged();
			SyncFactory(p);
		}
	}

	public static void SyncFactory(Pawn p)
	{
		if (!FactoryChild(p))
		{
			return;
		}

		HediffDef named = DefDatabase<HediffDef>.GetNamed("RobCo_FactoryConditioning");
		if (!p.health.hediffSet.HasHediff(named))
		{
			p.health.AddHediff(named);
		}

		if (p.skills != null)
		{
			foreach (SkillRecord skill in p.skills.skills)
			{
				skill.passion = Passion.None;
			}
		}

		if (Generation(p) == 0 && p.health.hediffSet.BleedRateTotal > 0f)
		{
			Reveal(p);
		}
	}

	public static void Normalize(Pawn p)
	{
		int num = Generation(p);
		if (num == 0 || p.genes == null)
		{
			return;
		}

		string wanted = num switch
		{
			4 => "RobCo_Gene_Courser",
			2 => "RobCo_Gene_ArtificialIntelligence",
			_ => Has(p, "RobCo_Gene_MemoryReset") ? "RobCo_Gene_MemoryReset" : "RobCo_Gene_SynthComponents",
		};
		foreach (Gene item in p.genes.GenesListForReading.Where((Gene g) => Cores.Contains(g.def.defName) && g.def.defName != wanted).ToList())
		{
			p.genes.RemoveGene(item);
		}

		if (!Has(p, wanted))
		{
			Add(p, wanted);
		}
	}

	public static void ReconditionCourser(Pawn p)
	{
		if (Generation(p) != 4)
		{
			return;
		}

		foreach (Gene item in p.genes.GenesListForReading.Where((Gene g) => Cores.Contains(g.def.defName)).ToList())
		{
			p.genes.RemoveGene(item);
		}

		Add(p, "RobCo_Gene_Courser");
		string[] functions = Functions;
		foreach (string id in functions)
		{
			if (!p.genes.GenesListForReading.Any((Gene g) => g.def.defName == id))
			{
				Add(p, id);
			}
		}

		FactorySetup(p);
		foreach (var skill in p.skills.skills)
			skill.levelInt = System.Math.Max(skill.levelInt, skill.def == SkillDefOf.Shooting ? 16 : skill.def == SkillDefOf.Melee ? 14 : 8);
		var frame = DefDatabase<HediffDef>.GetNamed("RobCo_CourserCombatFrame");
		if (!p.health.hediffSet.HasHediff(frame))
			p.health.AddHediff(frame);
		if (p.equipment.Primary == null)
			p.equipment.AddEquipment((ThingWithComps)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("RobCo_ServiceLaser")));
		p.needs?.AddOrRemoveNeedsAsAppropriate();
	}

	public static void GeneLossEvent(Pawn p)
	{
		if (!Has(p, "RobCo_Gene_SynthComponents"))
		{
			return;
		}

		List<Gene> list = p.genes.GenesListForReading.Where((Gene g) => Functions.Contains(g.def.defName)).ToList();
		if (list.Count > 0)
		{
			Gene gene = list.RandomElement();
			string labelCap = gene.LabelCap;
			p.genes.RemoveGene(gene);
			p.needs?.AddOrRemoveNeedsAsAppropriate();
			Messages.Message(p.LabelShortCap + " loses the synth function " + labelCap + ".", p, MessageTypeDefOf.NeutralEvent);
			return;
		}

		foreach (Gene item in p.genes.GenesListForReading.Where((Gene g) => g.def.defName == "RobCo_Gene_SynthComponents").ToList())
		{
			p.genes.RemoveGene(item);
		}

		Add(p, "RobCo_Gene_MemoryReset");
		List<BackstoryDef> list2 = DefDatabase<BackstoryDef>.AllDefs.Where((BackstoryDef b) => b.slot == BackstorySlot.Childhood && b.shuffleable && b.defName != "RobCo_FactorySettings" && (p.DevelopmentalStage != DevelopmentalStage.Adult || !b.spawnCategories.Contains("Child"))).ToList();
		if (list2.Count > 0)
		{
			p.story.Childhood = list2.RandomElement();
		}

		foreach (Hediff item2 in p.health.hediffSet.hediffs.Where((Hediff h) => h.def.defName == "RobCo_FactoryConditioning").ToList())
		{
			p.health.RemoveHediff(item2);
		}

		p.Notify_DisabledWorkTypesChanged();
		foreach (SkillRecord skill in p.skills.skills)
		{
			skill.passion = Passion.None;
		}

		foreach (SkillRecord item3 in p.skills.skills.Where((SkillRecord s) => !s.TotallyDisabled).InRandomOrder().Take(2))
		{
			item3.passion = Passion.Major;
		}

		p.needs?.AddOrRemoveNeedsAsAppropriate();
		Messages.Message(p.LabelShortCap + " awakens after a memory reset and discovers new passions.", p, MessageTypeDefOf.PositiveEvent);
	}

	public static void Reveal(Pawn p)
	{
		if (p.genes == null || Generation(p) != 0)
		{
			return;
		}

		foreach (Gene item in p.genes.Endogenes.ToList())
		{
			p.genes.Endogenes.Remove(item);
			p.genes.Xenogenes.Add(item);
		}

		XenotypeDef named = DefDatabase<XenotypeDef>.GetNamed("RobCo_Gen3Synth");
		p.genes.SetXenotypeDirect(named);
		foreach (GeneDef def in named.genes)
		{
			if (!p.genes.GenesListForReading.Any((Gene g) => g.def == def))
			{
				p.genes.AddGene(def, xenogene: false);
			}
		}

		p.needs?.AddOrRemoveNeedsAsAppropriate();
		Messages.Message(p.LabelShortCap + " is revealed to be a generation 3 synth.", p, MessageTypeDefOf.NeutralEvent);
	}

	public static void NewPawn(Pawn p)
	{
		if (p != null)
		{
			if (Gen1(p))
			{
				CleanMech(p);
			}
			else if (Generation(p) > 0)
			{
				Normalize(p);
				if (Generation(p) == 4)
					ReconditionCourser(p);
				else
				{
					FactorySetup(p);
					p.equipment?.DestroyAllEquipment();
				}
			}
			else
			{
				SyncFactory(p);
			}
		}
	}

	public static void CleanMech(Pawn p)
	{
		p.story = null;
		p.genes = null;
		p.ideo = null;
		Pawn pawn = p;
		if (pawn.skills == null)
		{
			pawn.skills = new Pawn_SkillTracker(p);
		}

		foreach (SkillRecord skill in p.skills.skills)
		{
			skill.levelInt = p.RaceProps.mechFixedSkillLevel;
			skill.xpSinceLastLevel = 0f;
			skill.passion = Passion.None;
		}

		pawn = p;
		if (pawn.interactions == null)
		{
			pawn.interactions = new Pawn_InteractionsTracker(p);
		}

		p.needs?.AddOrRemoveNeedsAsAppropriate();
	}
}
