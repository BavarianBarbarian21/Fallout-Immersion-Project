using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace FIP.PrewarRelics;

[HarmonyPatch(typeof(GenRecipe), "MakeRecipeProducts")]
public static class RecipeProductPatch
{
	[HarmonyPostfix]
	public static void Products(RecipeDef recipeDef, List<Thing> ingredients, ref IEnumerable<Thing> __result)
	{
		if (!(((Def)recipeDef).defName == "FIP_MakeConcreteFromRubble") && !(((Def)recipeDef).defName == "FIP_SearchPileOfRubble"))
		{
			List<SpecialProductType> specialProducts = recipeDef.specialProducts;
			if (specialProducts == null || !specialProducts.Contains((SpecialProductType)2))
			{
				return;
			}
		}

		if (ingredients != null && GenCollection.Any<Thing>(ingredients, (Predicate<Thing>)((Thing x) => ((Def)x.def).defName == "FIP_PileOfRubble")))
		{
			__result = Make(ingredients, ((Def)recipeDef).defName == "FIP_SearchPileOfRubble");
		}
	}

	private static IEnumerable<Thing> Make(List<Thing> ingredients, bool search)
	{
		foreach (Thing item in ingredients)
		{
			if (((Def)item.def).defName == "FIP_PileOfRubble")
			{
				for (int i = 0; i < item.stackCount; i++)
				{
					foreach (Thing item2 in RubbleLoot.Generate(search))
					{
						yield return item2;
					}
				}

				continue;
			}

			foreach (Thing item3 in item.StoneBlockProducts((Pawn)null, 1f))
			{
				yield return item3;
			}
		}
	}
}
