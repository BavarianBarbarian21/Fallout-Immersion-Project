using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.RobCo.SynthGeneration;

[HarmonyPatch(typeof(JobGiver_Work), "PawnCanUseWorkGiver")]
public static class Gen1MechJobs
{
	public static bool CanMechDo(WorkGiverDef giver, Pawn p)
	{
		return giver.canBeDoneByMechs || (SynthRules.Gen1(p) && !SynthRules.Intellectual(giver.workType));
	}

	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		FieldInfo field = AccessTools.Field(typeof(WorkGiverDef), "canBeDoneByMechs");
		MethodInfo helper = AccessTools.Method(typeof(Gen1MechJobs), "CanMechDo");
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.LoadsField(field))
			{
				yield return new CodeInstruction(OpCodes.Ldarg_1).MoveLabelsFrom(instruction);
				instruction.opcode = OpCodes.Call;
				instruction.operand = helper;
			}

			yield return instruction;
		}
	}
}
