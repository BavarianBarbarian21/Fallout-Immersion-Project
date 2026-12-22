using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace FIP.Progression.Discovery;

[StaticConstructorOnStartup]
[HotSwappable]
public class Window_FIPDiscovery : Window
{
	private static Texture2D snoozeTex;

	private readonly Def def;

	private readonly Thing thingContext;

	private readonly Pawn pawn;

	private readonly bool isHumanlike;

	private readonly DiscoveryDefType defType;

	private Vector2 scrollPosition = Vector2.zero;

	private static Texture2D SnoozeTex => snoozeTex ?? (snoozeTex = ContentFinder<Texture2D>.Get("FIP-Progression/UI/Progression_Snooze"));

	public override Vector2 InitialSize => new Vector2(600f, 700f);

	public Window_FIPDiscovery(Def def, Thing thingContext = null)
	{
		this.def = def;
		this.thingContext = thingContext;
		pawn = thingContext as Pawn;
		isHumanlike = pawn != null && pawn.RaceProps.Humanlike && pawn.genes != null;
		defType = ((def is FactionDef) ? DiscoveryDefType.Faction : ((def is XenotypeDef) ? DiscoveryDefType.Xenotype : DiscoveryDefType.Thing));
		forcePause = true;
		absorbInputAroundWindow = true;
		closeOnClickedOutside = false;
		doCloseX = false;
	}

	public override void DoWindowContents(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Text.Anchor = TextAnchor.UpperCenter;
		Rect rect = new Rect(inRect.x, inRect.y, inRect.width, 40f);
		Widgets.Label(rect, "FIPProgression_Discovery_Title".Translate());
		Rect rect2 = new Rect(inRect.width / 2f - 125f, rect.yMax + 50f, 250f, 250f);
		if (defType == DiscoveryDefType.Xenotype)
		{
			GUI.color = XenotypeDef.IconColor;
			GUI.DrawTexture(rect2, ((XenotypeDef)def).Icon);
			GUI.color = Color.white;
		}
		else if (defType == DiscoveryDefType.Faction)
		{
			GUI.DrawTexture(rect2, ((FactionDef)def).FactionIcon);
		}
		else
		{
			Widgets.DefIcon(rect2, def as ThingDef);
		}
		if (thingContext != null)
		{
			Widgets.InfoCardButton(rect2.xMax, rect2.y, thingContext);
		}
		Text.Anchor = TextAnchor.UpperCenter;
		Rect rect3 = new Rect(inRect.width / 2f - 200f, rect2.yMax + 10f, 400f, 30f);
		Widgets.Label(rect3, def.LabelCap);
		Text.Font = GameFont.Small;
		Text.Anchor = TextAnchor.UpperLeft;
		Rect rect4 = new Rect(inRect.width / 2f - 187.5f, rect3.yMax + 10f, 375f, 200f);
		string label = ((defType == DiscoveryDefType.Faction) ? ((FactionDef)def).Description : def.description);
		Widgets.LabelScrollable(rect4, label, ref scrollPosition);
		if (isHumanlike && Widgets.ButtonText(new Rect(inRect.width / 2f - 187.5f, inRect.height - 60f - 10f, 375f, 30f), "FIPProgression_Discovery_ViewGenes".Translate()))
		{
			Find.WindowStack.Add(new Dialog_ViewGenes(pawn));
		}
		if (Widgets.ButtonText(new Rect(inRect.width / 2f - 187.5f, inRect.height - 30f, 375f, 30f), "FIPProgression_Discovery_GotIt".Translate()))
		{
			Close();
		}
		Rect rect5 = new Rect(inRect.width - 26f, 6f, 20f, 20f);
		if (Widgets.ButtonImage(rect5, SnoozeTex))
		{
			ShowSnoozeMenu();
		}
		TooltipHandler.TipRegion(rect5, "FIPProgression_Discovery_SnoozeTooltip".Translate());
	}

	private void ShowSnoozeMenu()
	{
		List<FloatMenuOption> options = new List<FloatMenuOption>
		{
			new FloatMenuOption("FIPProgression_Discovery_SnoozeHalfDay".Translate(), delegate
			{
				Snooze(30000);
			}),
			new FloatMenuOption("FIPProgression_Discovery_SnoozeOneDay".Translate(), delegate
			{
				Snooze(60000);
			}),
			new FloatMenuOption("FIPProgression_Discovery_SnoozeTwoDays".Translate(), delegate
			{
				Snooze(120000);
			}),
			new FloatMenuOption("FIPProgression_Discovery_SnoozeFiveDays".Translate(), delegate
			{
				Snooze(300000);
			}),
			new FloatMenuOption("FIPProgression_Discovery_SnoozeQuadrum".Translate(), delegate
			{
				Snooze(900000);
			}),
			new FloatMenuOption("FIPProgression_Discovery_SnoozeYear".Translate(), delegate
			{
				Snooze(3600000);
			})
		};
		Find.WindowStack.Add(new FloatMenu(options));
	}

	private void Snooze(int ticks)
	{
		FIPDiscoveryTracker.Snooze(ticks);
		FIPDiscoveryQueue.Clear();
		Close();
	}

	public override void Close(bool doCloseSound = true)
	{
		base.Close(doCloseSound);
		if (FIPProgressionMod.settings.discoveryPauseAfterClose && Current.ProgramState == ProgramState.Playing)
		{
			Find.TickManager.Pause();
		}
		FIPDiscoveryQueue.TryShowNext();
	}
}
