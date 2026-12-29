using System.Linq;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

public sealed class Bill_FabricateSynth : Bill_Mech
{
	public override float BandwidthCost => 0f;

	public Bill_FabricateSynth()
	{
	}

	public Bill_FabricateSynth(RecipeDef recipe, Precept_ThingStyle precept = null) : base(recipe, precept)
	{
	}

	public override Thing CreateProducts()
	{
		return Create((recipe.defName == "RobCo_FabricateGen2") ? 2 : 3, recipe.defName == "RobCo_FabricateGen3Baby");
	}

	public static Pawn Create(int gen, bool newborn = false)
	{
		float value = (newborn ? 0f : 20f);
		PawnKindDef named = DefDatabase<PawnKindDef>.GetNamed("RobCo_FactorySynthGen" + gen);
		Faction ofPlayer = Faction.OfPlayer;
		bool allowDowned = newborn;
		float? fixedBiologicalAge = value;
		float? fixedChronologicalAge = value;
		DevelopmentalStage developmentalStages = (newborn ? DevelopmentalStage.Newborn : DevelopmentalStage.Adult);
		Pawn pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(named, ofPlayer, PawnGenerationContext.NonPlayer, null, forceGenerateNewPawn: true, allowDead: false, allowDowned, canGeneratePawnRelations: false, mustBeCapableOfViolence: false, 1f, forceAddFreeWarmLayerIfNeeded: false, allowGay: true, allowPregnant: false, allowFood: true, allowAddictions: false, inhabitant: false, certainlyBeenInCryptosleep: false, forceRedressWorldPawnIfFormerColonist: false, worldPawnFactionDoesntMatter: false, 0f, 0f, null, 1f, null, null, null, null, null, fixedBiologicalAge, fixedChronologicalAge, null, null, null, null, null, forceNoIdeo: false, forceNoBackstory: false, forbidAnyTitle: true, forceDead: false, null, null, null, null, null, 0f, developmentalStages));
		pawn.equipment?.DestroyAllEquipment();
		if (pawn.apparel != null)
		{
			foreach (Apparel item in pawn.apparel.WornApparel.ToList())
			{
				item.Destroy();
			}
		}

		if (newborn)
		{
			pawn.story.Adulthood = null;
		}

		SynthRules.FactorySetup(pawn);
		return pawn;
	}
}
