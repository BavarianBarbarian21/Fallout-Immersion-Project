using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.Progression;

[HarmonyPatch(typeof(ResearchManager), "SetCurrentProject")]
public static class ResearchManager_SetCurrentProject_Patch
{
	private const string ClassicalPackageId = "oskarpotocki.vfe.classical";

	private static readonly bool tribalsActive = ModCompat.IsActive("OskarPotocki.VFE.Tribals");

	private static readonly bool classicalActive = ModCompat.IsActive("oskarpotocki.vfe.classical");

	public static bool Prepare()
	{
		if (!tribalsActive)
		{
			return classicalActive;
		}
		return true;
	}

	public static void Postfix(ResearchProjectDef proj)
	{
		if (proj != null && Current.ProgramState == ProgramState.Playing)
		{
			if (tribalsActive && !State.seenAnimalResearchTip && proj.techLevel == TechLevel.Animal)
			{
				State.seenAnimalResearchTip = true;
				Find.WindowStack.Add(new Dialog_MessageBox("FIPProgression_AnimalResearchTip".Translate()));
			}
			else if (classicalActive && !State.seenRepublicResearchTip && IsRepublicProject(proj))
			{
				State.seenRepublicResearchTip = true;
				Find.WindowStack.Add(new Dialog_MessageBox("FIPProgression_RepublicResearchTip".Translate()));
			}
		}
	}

	private static bool IsRepublicProject(ResearchProjectDef proj)
	{
		return proj.modContentPack?.PackageId.StartsWith("oskarpotocki.vfe.classical", StringComparison.OrdinalIgnoreCase) ?? false;
	}
}
