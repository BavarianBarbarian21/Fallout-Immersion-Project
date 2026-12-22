using System.IO;
using HarmonyLib;
using Verse;

namespace FIP.Progression.ProductionTree;

public static class FIPTechTreeMod
{
	internal static ModContentPack ContentPack;

	internal static Harmony Harmony;

	internal static string AuditFolder
	{
		get
		{
			string text = Path.Combine(GenFilePaths.SaveDataFolderPath, "FIP", "Progression");
			Directory.CreateDirectory(text);
			return text;
		}
	}

	public static void Initialize(ModContentPack content)
	{
		if (ContentPack != null)
		{
			return;
		}
		ContentPack = content;
		Harmony = new Harmony("FIP.ProductionTechTree");
		Harmony.PatchAll();
		LongEventHandler.ExecuteWhenFinished(delegate
		{
			LongEventHandler.ExecuteWhenFinished(delegate
			{
				LongEventHandler.ExecuteWhenFinished(ProductionTreeBuilder.Apply);
			});
		});
	}
}
