using System.Collections.Generic;
using System.IO;
using Klei;
using UnityEngine;

namespace ProcGen
{
	public class Worlds
	{
		public const string directory = "worlds";

		public Dictionary<string, World> worldCache = new Dictionary<string, World>();

		public static string GetName(string path, string addPrefix)
		{
			return FileSystem.Normalize(System.IO.Path.Combine(addPrefix + "worlds", System.IO.Path.GetFileNameWithoutExtension(path)));
		}

		public bool HasWorld(string name)
		{
			if (name == null)
			{
				return false;
			}
			return worldCache.ContainsKey(name);
		}

		public World GetWorldData(string name)
		{
			if (!name.IsNullOrWhiteSpace() && worldCache.TryGetValue(name, out var value))
			{
				return value;
			}
			return null;
		}

		public World GetWorldData(WorldPlacement placement, int seed)
		{
			return GetWorldData(placement.world);
		}

		public List<string> GetNames()
		{
			return new List<string>(worldCache.Keys);
		}

		public string GetWorldKey(World world)
		{
			foreach (KeyValuePair<string, World> item in worldCache)
			{
				if (item.Value == world)
				{
					return item.Key;
				}
			}
			return null;
		}

		public static string GetWorldName(string path, string prefix)
		{
			return prefix + "worlds/" + System.IO.Path.GetFileNameWithoutExtension(path);
		}

		public string GetIconFilename(string iconName)
		{
			if (!DlcManager.FeatureClusterSpaceEnabled())
			{
				return "Asteroid_sandstone";
			}
			return "asteroid_sandstone_start_kanim";
		}

		public void LoadReferencedWorlds(ISet<string> referencedWorlds, List<YamlIO.Error> errors)
		{
			UpdateWorldCache(referencedWorlds, errors);
		}

		private void UpdateWorldCache(ISet<string> referencedWorlds, List<YamlIO.Error> errors)
		{
			foreach (string referencedWorld in referencedWorlds)
			{
				if (!worldCache.ContainsKey(referencedWorld))
				{
					string text = SettingsCache.RewriteWorldgenPathYaml(referencedWorld);
					World world = YamlIO.LoadFile<World>(text, (YamlIO.Error error, bool force_log_as_warning) =>
					{
						errors.Add(error);
					});
					if (world == null)
					{
						DebugUtil.LogWarningArgs("Failed to load world: ", text);
					}
					else if (world.skip != World.Skip.Always && (world.skip != World.Skip.EditorOnly || Application.isEditor))
					{
						world.filePath = referencedWorld;
						worldCache[world.filePath] = world;
					}
				}
			}
		}

		public void LoadFiles(string rootDirectory, string prefix, List<YamlIO.Error> errors)
		{
			ListPool<FileHandle, Worlds>.PooledList pooledList = ListPool<FileHandle, Worlds>.Allocate();
			FileSystem.GetFiles(FileSystem.Normalize(System.IO.Path.Combine(rootDirectory, "worlds")), "*.yaml", pooledList);
			foreach (FileHandle world_file in pooledList)
			{
				World world = YamlIO.LoadFile<World>(world_file.full_path, (YamlIO.Error error, bool force_log_as_warning) =>
				{
					error.file = world_file;
					errors.Add(error);
				});
				if (world == null)
				{
					DebugUtil.LogWarningArgs("Failed to load world: ", world_file.full_path);
				}
				else if (world.skip != World.Skip.Always && (world.skip != World.Skip.EditorOnly || Application.isEditor) && DlcManager.IsCorrectDlcSubscribed(world))
				{
					string key = (world.filePath = GetName(world_file.full_path, prefix));
					world.isModded = world_file.source.IsModded();
					worldCache[key] = world;
				}
			}
			pooledList.Recycle();
		}

		public void Validate()
		{
			foreach (KeyValuePair<string, World> item in worldCache)
			{
				item.Value.Validate();
			}
		}
	}
}
