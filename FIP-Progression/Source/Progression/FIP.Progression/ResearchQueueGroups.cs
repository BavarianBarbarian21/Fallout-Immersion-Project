using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace FIP.Progression;

public static class ResearchQueueGroups
{
	private static Dictionary<ResearchProjectDef, List<ResearchProjectDef>> childMap;
	private static readonly Dictionary<ResearchProjectDef, List<ResearchProjectDef>> subtreeCache = new Dictionary<ResearchProjectDef, List<ResearchProjectDef>>();
	private static float lastSyncTime = -99f;
	private const float SyncInterval = 0.4f;
	public static List<string> Roots => State.queueGroupRoots ?? (State.queueGroupRoots = new List<string>());
	public static Dictionary<string, string> GroupOf => State.queueGroupOf ?? (State.queueGroupOf = new Dictionary<string, string>());
	public static HashSet<string> Collapsed => State.queueGroupsCollapsed ?? (State.queueGroupsCollapsed = new HashSet<string>());

	private static Dictionary<ResearchProjectDef, List<ResearchProjectDef>> ChildMap
	{
		get
		{
			if (childMap != null)
			{
				return childMap;
			}

			childMap = new Dictionary<ResearchProjectDef, List<ResearchProjectDef>>();
			foreach (ResearchProjectDef item in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
			{
				if (item.prerequisites == null)
				{
					continue;
				}

				foreach (ResearchProjectDef prerequisite in item.prerequisites)
				{
					if (prerequisite != null)
					{
						if (!childMap.TryGetValue(prerequisite, out var value))
						{
							value = new List<ResearchProjectDef>();
							childMap[prerequisite] = value;
						}

						if (!value.Contains(item))
						{
							value.Add(item);
						}
					}
				}
			}

			return childMap;
		}
	}

	public static bool HasChildren(ResearchProjectDef def)
	{
		if (def != null && ChildMap.TryGetValue(def, out var value))
		{
			return value.Count > 0;
		}

		return false;
	}

	public static List<ResearchProjectDef> Subtree(ResearchProjectDef root)
	{
		if (root == null)
		{
			return new List<ResearchProjectDef>();
		}

		if (subtreeCache.TryGetValue(root, out var value))
		{
			return value;
		}

		List<ResearchProjectDef> list = new List<ResearchProjectDef>();
		HashSet<ResearchProjectDef> hashSet = new HashSet<ResearchProjectDef>
		{
			root
		};
		List<ResearchProjectDef> list2 = new List<ResearchProjectDef>
		{
			root
		};
		while (list2.Count > 0)
		{
			List<ResearchProjectDef> list3 = new List<ResearchProjectDef>();
			foreach (ResearchProjectDef item in list2)
			{
				if (!ChildMap.TryGetValue(item, out var value2))
				{
					continue;
				}

				foreach (ResearchProjectDef item2 in value2)
				{
					if (hashSet.Add(item2))
					{
						list.Add(item2);
						list3.Add(item2);
					}
				}
			}

			list2 = list3;
		}

		subtreeCache[root] = list;
		return list;
	}

	public static bool IsFollowed(ResearchProjectDef def)
	{
		if (def != null)
		{
			return Roots.Contains(def.defName);
		}

		return false;
	}

	public static string GroupRootOf(ResearchProjectDef def)
	{
		if (def == null || !GroupOf.TryGetValue(def.defName, out var value))
		{
			return null;
		}

		return value;
	}

	public static bool IsCollapsed(string root)
	{
		return Collapsed.Contains(root);
	}

	public static void ToggleCollapsed(string root)
	{
		if (!Collapsed.Remove(root))
		{
			Collapsed.Add(root);
		}
	}

	public static void AddGroup(ResearchProjectDef root)
	{
		if (root != null && !Roots.Contains(root.defName))
		{
			Roots.Add(root.defName);
			Sync(force: true);
		}
	}

	public static void RemoveGroup(string root)
	{
		if (root == null)
		{
			return;
		}

		Roots.Remove(root);
		Collapsed.Remove(root);
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> item in GroupOf)
		{
			if (item.Value == root)
			{
				list.Add(item.Key);
			}
		}

		foreach (string item2 in list)
		{
			GroupOf.Remove(item2);
			ResearchQueue.DefNames.Remove(item2);
		}
	}

	private static bool IsDiscovered(string defName)
	{
		if (State.openedNodes != null)
		{
			return State.openedNodes.Contains(defName);
		}

		return false;
	}

	private static bool IsSnoozed(string defName)
	{
		if (State.snoozedNodes != null)
		{
			return State.snoozedNodes.Contains(defName);
		}

		return false;
	}

	public static void Sync(bool force = false)
	{
		if (!force && Time.realtimeSinceStartup - lastSyncTime < 0.4f)
		{
			return;
		}

		lastSyncTime = Time.realtimeSinceStartup;
		if (Current.ProgramState != ProgramState.Playing || Current.Game?.researchManager == null)
		{
			return;
		}

		List<string> defNames = ResearchQueue.DefNames;
		string text = Find.ResearchManager.currentProj?.defName;
		if (State.queueActive != null && State.queueActive != text)
		{
			State.queueActive = null;
		}

		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> item in GroupOf)
		{
			if ((!(item.Key == text) || !Roots.Contains(item.Value)) && (!Roots.Contains(item.Value) || !defNames.Contains(item.Key)))
			{
				list.Add(item.Key);
			}
		}

		foreach (string item2 in list)
		{
			GroupOf.Remove(item2);
		}

		for (int num = Roots.Count - 1; num >= 0; num--)
		{
			ResearchProjectDef namedSilentFail = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(Roots[num]);
			if (namedSilentFail == null)
			{
				Roots.RemoveAt(num);
			}
			else
			{
				List<ResearchProjectDef> list2 = Subtree(namedSilentFail);
				for (int i = -1; i < list2.Count; i++)
				{
					ResearchProjectDef researchProjectDef = ((i < 0) ? namedSilentFail : list2[i]);
					string defName = researchProjectDef.defName;
					string value;
					bool flag = GroupOf.TryGetValue(defName, out value) && value == Roots[num];
					string reason;
					if (IsSnoozed(defName))
					{
						if (flag)
						{
							GroupOf.Remove(defName);
							defNames.Remove(defName);
						}
					}
					else if (IsDiscovered(defName) && (i < 0 || researchProjectDef.CanStartNow) && !defNames.Contains(defName) && ResearchQueue.CanQueue(researchProjectDef, out reason))
					{
						defNames.Add(defName);
						GroupOf[defName] = Roots[num];
					}
				}
			}
		}

		Regroup();
	}

	private static void Regroup()
	{
		List<string> defNames = ResearchQueue.DefNames;
		List<string> list = new List<string>(defNames.Count);
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < defNames.Count; i++)
		{
			string text = defNames[i];
			if (!hashSet.Add(text))
			{
				continue;
			}

			if (!GroupOf.TryGetValue(text, out var value))
			{
				list.Add(text);
				continue;
			}

			for (int j = i; j < defNames.Count; j++)
			{
				string text2 = defNames[j];
				if (GroupOf.TryGetValue(text2, out var value2) && !(value2 != value) && (!(text2 != text) || hashSet.Add(text2)))
				{
					list.Add(text2);
				}
			}
		}

		defNames.Clear();
		defNames.AddRange(list);
	}
}
