using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FIP.RobCo;

public class ChoiceLetter_RobCoPlatinumChipOpportunity : ChoiceLetter
{
	public List<string> branchDefNames = new List<string>();
	public List<int> factionIds = new List<int>();
	public override IEnumerable<DiaOption> Choices
	{
		get
		{
			for (int index = 0; index < branchDefNames.Count && index < factionIds.Count; index++)
			{
				RobCoPlatinumQuestBranchDef branch = DefDatabase<RobCoPlatinumQuestBranchDef>.GetNamedSilentFail(branchDefNames[index]);
				Faction faction = Find.FactionManager.AllFactions.FirstOrDefault((Faction f) => f.loadID == factionIds[index]);
				if (branch == null || faction == null)
				{
					continue;
				}

				DiaOption diaOption = new DiaOption(RobCoQuestUtility.FormatOptionLabel(branch, faction));
				diaOption.action = delegate
				{
					RobCoQuestGameComponent component = Current.Game.GetComponent<RobCoQuestGameComponent>();
					if (component != null && component.AcceptOffer(branch, faction))
					{
						Find.LetterStack.RemoveLetter(this);
					}
				};
				diaOption.resolveTree = true;
				yield return diaOption;
			}

			DiaOption diaOption2 = new DiaOption("RobCoQuestIgnore".Translate().Resolve());
			diaOption2.action = delegate
			{
				Current.Game.GetComponent<RobCoQuestGameComponent>()?.DeclineOffer();
				Find.LetterStack.RemoveLetter(this);
			};
			diaOption2.resolveTree = true;
			yield return diaOption2;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Collections.Look(ref branchDefNames, "branchDefNames", LookMode.Value);
		Scribe_Collections.Look(ref factionIds, "factionIds", LookMode.Value);
	}
}
