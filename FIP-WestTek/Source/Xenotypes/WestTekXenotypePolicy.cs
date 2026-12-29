using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace FIP.WestTek
{
	public static class WestTekXenotypePolicy
	{
		public const string Moleman = "WestTek_Xenotype_Moleman";
		public const string Wendigo = "WestTek_Xenotype_Wendigo";
		public const string ScorchedWendigo = "WestTek_Xenotype_ScorchedWendigo";
		private static readonly Dictionary<string, string> ReplacementNames = new Dictionary<string, string>
		{
			{
				"Dirtmole",
				Moleman
			},
			{
				"Sanguophage",
				Wendigo
			},
			{
				"Yttakin",
				"WestTek_Xenotype_SLanter"
			},
			{
				"Highmate",
				"WestTek_Xenotype_SNuffy"
			},
			{
				"Genie",
				"WestTek_Xenotype_Yangzi"
			},
			{
				"Pigskin",
				"WestTek_Xenotype_Swamper"
			},
			{
				"Hussar",
				"WestTek_Xenotype_SuperMutantFirst"
			},
			{
				"Neanderthal",
				"WestTek_Xenotype_SuperMutantSecond"
			},
			{
				"Impid",
				"WestTek_Xenotype_NuevoTexico"
			},
			{
				"Waster",
				"WestTek_Xenotype_Atlantic"
			},
			{
				"Starjack",
				"WestTek_Xenotype_VaultDweller"
			},
			{
				"VRE_Strigoi",
				ScorchedWendigo
			},
			{
				"VRE_Ekkimian",
				Wendigo
			},
			{
				"VRE_Bruxa",
				Wendigo
			}
		};
		private static readonly WestTekModSettings Settings = (WestTekModSettings)AccessTools.Field(typeof(WestTekMod), "Settings").GetValue(null);
		private static readonly Dictionary<string, XenotypeDef> Replacements = new Dictionary<string, XenotypeDef>();
		private static readonly AccessTools.FieldRef<XenotypeSet, List<XenotypeChance>> Chances = AccessTools.FieldRefAccess<XenotypeSet, List<XenotypeChance>>("xenotypeChances");
		public static bool Enabled => Settings?.onlyImmersiveXenotypes ?? true;

		public static string ReplacementName(string name)
		{
			return ReplacementNames.TryGetValue(name, out var replacement) ? replacement : name;
		}

		public static void Initialize()
		{
			Replacements.Clear();
			foreach (var pair in ReplacementNames)
			{
				if (DefDatabase<XenotypeDef>.GetNamedSilentFail(pair.Key) == null)
					continue;
				var target = DefDatabase<XenotypeDef>.GetNamedSilentFail(pair.Value);
				if (target == null)
				{
					Log.Error("[FIP WestTek] Missing xenotype failsafe target " + pair.Value + " for " + pair.Key + ". Using Wastelander.");
					target = XenotypeDefOf.Baseliner;
				}

				Replacements.Add(pair.Key, target);
			}
		}

		public static bool IsExcluded(XenotypeDef xenotype)
		{
			return xenotype != null && ReplacementNames.ContainsKey(xenotype.defName);
		}

		public static XenotypeDef Resolve(XenotypeDef xenotype)
		{
			if (!Enabled || xenotype == null)
				return xenotype;
			return Replacements.TryGetValue(xenotype.defName, out var replacement) ? replacement : xenotype;
		}

		public static void NormalizeRequest(ref PawnGenerationRequest request)
		{
			if (!Enabled)
				return;
			request.ForcedXenotype = Resolve(request.ForcedXenotype);
			if (request.AllowedXenotypes != null && request.AllowedXenotypes.Any(IsExcluded))
				request.AllowedXenotypes = request.AllowedXenotypes.Select(Resolve).Distinct().ToList();
		}

		private static void NormalizePool(List<XenotypeChance> pool, bool inheritableOnly = false)
		{
			if (pool == null || !pool.Any(c => IsExcluded(c.xenotype)))
				return;
			var merged = new Dictionary<XenotypeDef, XenotypeChance>();
			for (int i = 0; i < pool.Count; i++)
			{
				var entry = pool[i];
				var target = Resolve(entry.xenotype);
				if (target == null)
					continue;
				if (inheritableOnly && IsExcluded(entry.xenotype) && !target.inheritable)
				{
					pool.RemoveAt(i--);
					continue;
				}

				entry.xenotype = target;
				if (merged.TryGetValue(target, out var existing))
				{
					existing.chance += entry.chance;
					pool.RemoveAt(i--);
				}
				else
					merged.Add(target, entry);
			}
		}

		public static void ApplySpawnPolicy()
		{
			if (!Enabled)
				return;
			foreach (var def in DefDatabase<FactionDef>.AllDefs)
				if (def.xenotypeSet != null)
					NormalizePool(Chances(def.xenotypeSet));
			foreach (var def in DefDatabase<PawnKindDef>.AllDefs)
				if (def.xenotypeSet != null)
					NormalizePool(Chances(def.xenotypeSet));
			foreach (var def in DefDatabase<MemeDef>.AllDefs)
				if (def.xenotypeSet != null)
					NormalizePool(Chances(def.xenotypeSet));
			foreach (var def in DefDatabase<XenotypeDef>.AllDefs)
			{
				if (IsExcluded(def))
					def.factionlessGenerationWeight = 0f;
				NormalizePool(def.doubleXenotypeChances, inheritableOnly: true);
			}
		}
	}

	[StaticConstructorOnStartup]
	public static class WestTekXenotypePolicyBootstrap
	{
		static WestTekXenotypePolicyBootstrap()
		{
			WestTekXenotypePolicy.Initialize();
			new Harmony("FIP.WestTek.XenotypePolicy").PatchAll(Assembly.GetExecutingAssembly());
			LongEventHandler.ExecuteWhenFinished(WestTekXenotypePolicy.ApplySpawnPolicy);
		}
	}

	[HarmonyPatch(typeof(PawnGenerator), "GeneratePawn", new Type[] { typeof(PawnGenerationRequest) })]
	internal static class Patch_GeneratePawn_ImmersiveXenotypes
	{
		[HarmonyPriority(Priority.Last)]
		private static void Prefix(ref PawnGenerationRequest request)
		{
			WestTekXenotypePolicy.NormalizeRequest(ref request);
		}
	}

	[HarmonyPatch(typeof(PawnGenerator), "GetXenotypeForGeneratedPawn")]
	internal static class Patch_GetXenotype_ImmersiveXenotypes
	{
		[HarmonyPriority(Priority.Last)]
		private static void Postfix(ref XenotypeDef __result)
		{
			__result = WestTekXenotypePolicy.Resolve(__result);
		}
	}

	[HarmonyPatch(typeof(PawnGenerator), "AdjustXenotypeForFactionlessPawn")]
	internal static class Patch_Factionless_ImmersiveXenotypes
	{
		[HarmonyPriority(Priority.Last)]
		private static void Postfix(ref XenotypeDef xenotype)
		{
			xenotype = WestTekXenotypePolicy.Resolve(xenotype);
		}
	}

	[HarmonyPatch]
	internal static class Patch_NewXenotypes_MutationBlocks
	{
		private static MethodBase TargetMethod()
		{
			return AccessTools.Method("FIP.WestTek.WestTekMutationUtility:IsMutationBlockedXenotype");
		}

		private static void Postfix(Pawn pawn, ref bool __result)
		{
			var name = pawn?.genes?.Xenotype?.defName;
			if (name == WestTekXenotypePolicy.Wendigo || name == WestTekXenotypePolicy.ScorchedWendigo)
				__result = true;
		}
	}

	[HarmonyPatch]
	internal static class Patch_Moleman_FloraEligibility
	{
		private static MethodBase TargetMethod()
		{
			return AccessTools.Method("FIP.WestTek.WestTekFloraMutationUtility:IsAllowedHumanXenotype");
		}

		private static void Postfix(XenotypeDef xenotype, ref bool __result)
		{
			if (xenotype?.defName == WestTekXenotypePolicy.Moleman)
				__result = true;
		}
	}
}
