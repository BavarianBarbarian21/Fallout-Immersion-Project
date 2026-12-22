using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace FIP.Progression.ProductionTree;

[HarmonyPatch(typeof(ResearchProjectDef), "UnlockedDefs", MethodType.Getter)]
internal static class UtilityRecipeUnlocks
{
    private static Dictionary<ResearchProjectDef, List<Def>> index;
    private static int thingCount = -1;
    private static int recipeCount = -1;

    internal static void Invalidate()
    {
        index = null;
        thingCount = recipeCount = -1;
    }

    private static void Rebuild()
    {
        var rebuilt = new Dictionary<ResearchProjectDef, List<Def>>();
        void Add(ResearchProjectDef research, Def unlocked)
        {
            if (research == null) return;
            if (!rebuilt.TryGetValue(research, out var list)) rebuilt[research] = list = new List<Def>();
            if (!list.Contains(unlocked)) list.Add(unlocked);
        }
        foreach (var plant in DefDatabase<ThingDef>.AllDefs)
            if (plant.plant != null && plant.plant.Sowable && plant.plant.sowResearchPrerequisites != null)
                foreach (var research in plant.plant.sowResearchPrerequisites) Add(research, plant);
        foreach (var recipe in DefDatabase<RecipeDef>.AllDefs)
            if (recipe.products.NullOrEmpty())
            {
                Add(recipe.researchPrerequisite, recipe);
                if (recipe.researchPrerequisites != null)
                    foreach (var research in recipe.researchPrerequisites) Add(research, recipe);
            }
        thingCount = DefDatabase<ThingDef>.AllDefsListForReading.Count;
        recipeCount = DefDatabase<RecipeDef>.AllDefsListForReading.Count;
        index = rebuilt;
    }

    private static void Postfix(ResearchProjectDef __instance, ref List<Def> __result)
    {
        if (index == null || thingCount != DefDatabase<ThingDef>.AllDefsListForReading.Count || recipeCount != DefDatabase<RecipeDef>.AllDefsListForReading.Count) Rebuild();
        if (__result == null) __result = new List<Def>();
        if (index.TryGetValue(__instance, out var extras))
            foreach (var extra in extras)
                if (!__result.Contains(extra)) __result.Add(extra);
    }
}
