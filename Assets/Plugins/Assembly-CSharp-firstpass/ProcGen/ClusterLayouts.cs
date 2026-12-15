using System.Collections.Generic;
using System.IO;
using Klei;
using UnityEngine;

namespace ProcGen
{
	public class ClusterLayouts
	{
		public Dictionary<string, ClusterLayout> clusterCache = new Dictionary<string, ClusterLayout>();

		public ClusterLayout GetClusterData(string name)
		{
			if (clusterCache.TryGetValue(name, out var value))
			{
				return value;
			}
			return null;
		}

		public Dictionary<string, string> GetStartingBaseNames()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, ClusterLayout> item in clusterCache)
			{
				dictionary.Add(item.Key, item.Value.worldPlacements[item.Value.startWorldIndex].world);
			}
			return dictionary;
		}

		public List<string> GetNames()
		{
			return new List<string>(clusterCache.Keys);
		}

		public void LoadFiles(string path, string addPrefix, List<YamlIO.Error> errors)
		{
			UpdateClusterCache(path, addPrefix, errors);
		}

		private void UpdateClusterCache(string path, string addPrefix, List<YamlIO.Error> errors)
		{
			ListPool<FileHandle, Worlds>.PooledList pooledList = ListPool<FileHandle, Worlds>.Allocate();
			FileSystem.GetFiles(FileSystem.Normalize(System.IO.Path.Combine(path, "clusters")), "*.yaml", pooledList);
			foreach (FileHandle cluster_file in pooledList)
			{
				ClusterLayout clusterLayout = YamlIO.LoadFile<ClusterLayout>(cluster_file.full_path, (YamlIO.Error error, bool force_log_as_warning) =>
				{
					error.file = cluster_file;
					errors.Add(error);
				});
				if (clusterLayout == null)
				{
					DebugUtil.LogWarningArgs("Failed to load cluster: ", cluster_file.full_path);
					continue;
				}
				if (!clusterLayout.requiredDlcId.IsNullOrWhiteSpace())
				{
					clusterLayout.requiredDlcIds = new string[1] { clusterLayout.requiredDlcId };
				}
				else if (clusterLayout.requiredDlcIds == null)
				{
					clusterLayout.requiredDlcIds = new string[1] { DlcManager.IsExpansion1Active() ? "EXPANSION1_ID" : "" };
				}
				if (!clusterLayout.forbiddenDlcId.IsNullOrWhiteSpace())
				{
					clusterLayout.forbiddenDlcIds = new string[1] { clusterLayout.forbiddenDlcId };
				}
				if (clusterLayout.requiredDlcIds != null)
				{
					for (int num = 0; num < clusterLayout.requiredDlcIds.Length; num++)
					{
						if (clusterLayout.requiredDlcIds[num] == "VANILLA_ID")
						{
							clusterLayout.requiredDlcIds[num] = "";
						}
					}
				}
				if (clusterLayout.skip != ClusterLayout.Skip.Always && (clusterLayout.skip != ClusterLayout.Skip.EditorOnly || Application.isEditor) && DlcManager.IsCorrectDlcSubscribed(clusterLayout))
				{
					string key = (clusterLayout.filePath = ClusterLayout.GetName(cluster_file.full_path, addPrefix));
					clusterCache[key] = clusterLayout;
				}
			}
			pooledList.Recycle();
		}

		public World GetWorldData(string clusterID, int worldID)
		{
			WorldPlacement worldPlacement = GetClusterData(clusterID).worldPlacements[worldID];
			return SettingsCache.worlds.GetWorldData(worldPlacement.world);
		}
	}
}
