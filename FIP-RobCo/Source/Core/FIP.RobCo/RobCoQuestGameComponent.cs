using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FIP.RobCo;

public class RobCoQuestGameComponent : GameComponent
{
	private bool offerScheduled;
	private bool offerResolved;
	private bool offerSent;
	private int offerFireTick = -1;
	private string pendingVaultBranchDefName;
	private bool vaultPlacementFailureLogged;
	private Corpse protectedQuestCorpse;
	public RobCoQuestGameComponent(Game game)
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref offerScheduled, "offerScheduled", defaultValue: false);
		Scribe_Values.Look(ref offerResolved, "offerResolved", defaultValue: false);
		Scribe_Values.Look(ref offerSent, "offerSent", defaultValue: false);
		Scribe_Values.Look(ref offerFireTick, "offerFireTick", -1);
		Scribe_Values.Look(ref pendingVaultBranchDefName, "pendingVaultBranchDefName");
		Scribe_Values.Look(ref vaultPlacementFailureLogged, "vaultPlacementFailureLogged", defaultValue: false);
		Scribe_References.Look(ref protectedQuestCorpse, "protectedQuestCorpse");
	}

	public override void GameComponentTick()
	{
		if (Find.TickManager.TicksGame % 250 != 0)
		{
			return;
		}

		MaintainProtectedQuestCorpse();
		EnsureCombatAbilities();
		TryRevealPendingVaultSite();
		if (offerResolved)
		{
			return;
		}

		if (!offerScheduled)
		{
			if (RobCoQuestDefOf.UltraMechtech.IsFinished)
			{
				offerScheduled = true;
				offerFireTick = Find.TickManager.TicksGame + 840000;
			}
		}
		else if (!offerSent && Find.TickManager.TicksGame >= offerFireTick)
		{
			TrySendOfferLetter();
		}
	}

	public bool AcceptOffer(RobCoPlatinumQuestBranchDef branch, Faction faction)
	{
		if (offerResolved || branch?.unlockResearch == null || faction == null)
		{
			return false;
		}

		if (!RobCoQuestUtility.TryFindSiteTile(12, 24, out var tile))
		{
			RobCoQuestUtility.SendLetter("RobCoQuestTrailLostLabel".Translate().Resolve(), "RobCoQuestTrailLostText".Translate().Resolve(), LetterDefOf.NegativeEvent);
			return false;
		}

		RobCoCourierCamp robCoCourierCamp = (RobCoCourierCamp)WorldObjectMaker.MakeWorldObject(RobCoQuestDefOf.RobCo_CourierCamp);
		robCoCourierCamp.Tile = tile;
		robCoCourierCamp.SetFaction(faction);
		robCoCourierCamp.branchDefName = branch.defName;
		robCoCourierCamp.expirationTick = Find.TickManager.TicksGame + 420000;
		robCoCourierCamp.EnsureSitePart();
		Find.WorldObjects.Add(robCoCourierCamp);
		offerResolved = true;
		offerSent = true;
		UnlockBranchResearch(branch);
		RobCoQuestUtility.SendLetter("RobCoQuestCourierInterceptedLabel".Translate().Resolve(), "RobCoQuestCourierInterceptedText".Translate(RobCoQuestUtility.FormatOptionLabel(branch, faction)).Resolve(), LetterDefOf.PositiveEvent, new LookTargets(robCoCourierCamp));
		return true;
	}

	public void DeclineOffer()
	{
		offerResolved = true;
		offerSent = true;
	}

	private static void UnlockBranchResearch(RobCoPlatinumQuestBranchDef branch)
	{
		if (branch?.unlockResearch?.requiredAnalyzed == null || Find.AnalysisManager == null)
		{
			return;
		}

		try
		{
			foreach (ThingDef item in branch.unlockResearch.requiredAnalyzed)
			{
				CompProperties_CompAnalyzableUnlockResearch compProperties_CompAnalyzableUnlockResearch = item?.GetCompProperties<CompProperties_CompAnalyzableUnlockResearch>();
				if (compProperties_CompAnalyzableUnlockResearch != null)
				{
					Find.AnalysisManager.ForceCompleteAnalysisProgress(compProperties_CompAnalyzableUnlockResearch.analysisID);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("RobCo quest branch unlock failed for " + branch.defName + ": " + ex.Message);
		}
	}

	public void QueueVaultSite(RobCoPlatinumQuestBranchDef branch)
	{
		if (branch != null)
		{
			pendingVaultBranchDefName = branch.defName;
			vaultPlacementFailureLogged = false;
			TryRevealPendingVaultSite();
		}
	}

	public void RegisterProtectedQuestCorpse(Corpse corpse)
	{
		if (corpse != null)
		{
			protectedQuestCorpse = corpse;
			ProtectCorpseFromRot(corpse);
		}
	}

	private bool TryRevealPendingVaultSite()
	{
		if (pendingVaultBranchDefName.NullOrEmpty())
		{
			return true;
		}

		RobCoPlatinumQuestBranchDef branch = DefDatabase<RobCoPlatinumQuestBranchDef>.GetNamedSilentFail(pendingVaultBranchDefName);
		if (branch == null)
		{
			if (!vaultPlacementFailureLogged)
			{
				Log.Error("RobCo quest cannot reveal vault: branch '" + pendingVaultBranchDefName + "' no longer exists.");
				vaultPlacementFailureLogged = true;
			}

			return false;
		}

		if (Find.WorldObjects.AllWorldObjects.OfType<RobCoVaultSite>().FirstOrDefault((RobCoVaultSite site) => site.branchDefName == branch.defName) != null)
		{
			pendingVaultBranchDefName = null;
			vaultPlacementFailureLogged = false;
			return true;
		}

		if (!RobCoQuestUtility.TryFindSiteTile(30, 60, out var tile))
		{
			if (!vaultPlacementFailureLogged)
			{
				Log.Warning("RobCo quest could not place the " + branch.defName + " vault yet; it will retry automatically.");
				vaultPlacementFailureLogged = true;
			}

			return false;
		}

		RobCoVaultSite robCoVaultSite = (RobCoVaultSite)WorldObjectMaker.MakeWorldObject(RobCoQuestDefOf.RobCo_VaultSite);
		robCoVaultSite.Tile = tile;
		robCoVaultSite.SetFaction(Faction.OfMechanoids);
		robCoVaultSite.branchDefName = branch.defName;
		robCoVaultSite.parts = new List<SitePart>
		{
			new SitePart(robCoVaultSite, RobCoQuestDefOf.RobCo_AncientVault, new SitePartParams { threatPoints = branch.stage2ThreatPoints, points = branch.stage2ThreatPoints, interiorThreatPoints = branch.stage2ThreatPoints, exteriorThreatPoints = 0f })
		};
		Find.WorldObjects.Add(robCoVaultSite);
		string branchStage2LetterText = RobCoQuestUtility.GetBranchStage2LetterText(branch);
		RobCoQuestUtility.SendLetter(RobCoQuestUtility.GetBranchStage2LetterLabel(branch), branchStage2LetterText, LetterDefOf.PositiveEvent, new LookTargets(robCoVaultSite));
		pendingVaultBranchDefName = null;
		vaultPlacementFailureLogged = false;
		return true;
	}

	private void MaintainProtectedQuestCorpse()
	{
		if (protectedQuestCorpse != null)
		{
			if (protectedQuestCorpse.Destroyed)
			{
				protectedQuestCorpse = null;
			}
			else
			{
				ProtectCorpseFromRot(protectedQuestCorpse);
			}
		}
	}

	private static void ProtectCorpseFromRot(Corpse corpse)
	{
		corpse.debugRotLocked = true;
		CompRottable comp = corpse.GetComp<CompRottable>();
		if (comp != null)
		{
			comp.disabled = true;
			if (comp.RotProgress > 0f)
			{
				comp.RotProgress = 0f;
			}
		}
	}

	private static void EnsureCombatAbilities()
	{
		foreach (Map map in Find.Maps)
		{
			foreach (Pawn item in map.mapPawns.AllPawnsSpawned)
			{
				if (item.abilities != null)
				{
					if (item.kindDef?.defName == "RobCo_SentrybotSiegebreaker")
					{
						EnsureAbility(item, "RobCo_SentrybotRocketSalvo");
					}
					else if (item.kindDef?.defName == "RobCo_SentrybotDeathbot")
					{
						EnsureAbility(item, "RobCo_DeathbotFlamer");
						EnsureAbility(item, "RobCo_SentrybotRocketSalvo");
					}
				}
			}
		}
	}

	private static void EnsureAbility(Pawn pawn, string abilityDefName)
	{
		AbilityDef namedSilentFail = DefDatabase<AbilityDef>.GetNamedSilentFail(abilityDefName);
		if (namedSilentFail != null && pawn.abilities.GetAbility(namedSilentFail) == null)
		{
			pawn.abilities.GainAbility(namedSilentFail);
		}
	}

	private void TrySendOfferLetter()
	{
		List<RobCoPlatinumQuestBranchDef> list = DefDatabase<RobCoPlatinumQuestBranchDef>.AllDefsListForReading.OrderBy((RobCoPlatinumQuestBranchDef branch) => branch.defName).ToList();
		List<Faction> list2 = RobCoQuestUtility.EligibleCourierFactions();
		if (list.Count == 0 || list2.Count == 0)
		{
			return;
		}

		List<(RobCoPlatinumQuestBranchDef, Faction)> list3 = new List<(RobCoPlatinumQuestBranchDef, Faction)>();
		List<Faction> list4 = list2.InRandomOrder().ToList();
		for (int num = 0; num < list.Count; num++)
		{
			list3.Add((list[num], list4[num % list4.Count]));
		}

		if (list3.Count == 0)
		{
			return;
		}

		ChoiceLetter_RobCoPlatinumChipOpportunity choiceLetter_RobCoPlatinumChipOpportunity = (ChoiceLetter_RobCoPlatinumChipOpportunity)LetterMaker.MakeLetter("RobCoQuestOfferLabel".Translate().Resolve(), RobCoQuestUtility.FormatOfferText(list3), RobCoQuestDefOf.RobCo_PlatinumChipOpportunity);
		foreach (var(robCoPlatinumQuestBranchDef, faction)in list3)
		{
			choiceLetter_RobCoPlatinumChipOpportunity.branchDefNames.Add(robCoPlatinumQuestBranchDef.defName);
			choiceLetter_RobCoPlatinumChipOpportunity.factionIds.Add(faction.loadID);
		}

		Find.LetterStack.ReceiveLetter(choiceLetter_RobCoPlatinumChipOpportunity);
		offerSent = true;
	}
}
