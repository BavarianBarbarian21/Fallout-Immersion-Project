using System.Collections.Generic;
using Verse;

namespace FIP.WestTek;

public sealed class CompProperties_TargetEffectFaunaGenePackageMutagen : CompProperties
{
	public List<GeneDef> genesToAdd;
	public bool blockIfAnyFaunaPackageGenePresent = true;
	public string packageLabel = "fauna package";
	public CompProperties_TargetEffectFaunaGenePackageMutagen()
	{
		compClass = typeof(CompTargetEffect_FaunaGenePackageMutagen);
	}
}
