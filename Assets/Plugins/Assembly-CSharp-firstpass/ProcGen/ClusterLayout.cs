using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Klei;
using UnityEngine;

namespace ProcGen
{
	[Serializable]
	[DebuggerDisplay("{name}")]
	public class ClusterLayout : IHasDlcRestrictions
	{
		[Serializable]
		public class ClusterAudioSettings
		{
			public string musicWelcome { get; set; }

			public string musicFirst { get; set; }

			public List<string> musicPlaylist { get; set; }

			public string stingerDay { get; set; }

			public string stingerNight { get; set; }

			public ClusterAudioSettings()
			{
				musicWelcome = "Music_WattsonMessage";
				musicFirst = null;
				musicPlaylist = null;
				stingerDay = "Stinger_Day";
				stingerNight = "Stinger_Loop_Night";
			}
		}

		public enum Skip
		{
			Never = 0,
			Always = 99,
			EditorOnly = 100
		}

		public enum ClusterCategory
		{
			Vanilla = 0,
			SpacedOutVanillaStyle = 1,
			SpacedOutStyle = 2,
			Special = 3
		}

		public const string directory = "clusters";

		public string filePath;

		public List<WorldPlacement> worldPlacements { get; set; }

		public List<SpaceMapPOIPlacement> poiPlacements { get; set; }

		public string name { get; set; }

		public string description { get; set; }

		public string welcomeMessage { get; set; }

		public ClusterAudioSettings clusterAudio { get; set; }

		public List<LoreCollectionOverride> clusterUnlocks { get; set; }

		[Obsolete("Use requiredDlcIds")]
		public string requiredDlcId { get; set; }

		[Obsolete("Use forbiddenDlcIds")]
		public string forbiddenDlcId { get; set; }

		public string dlcIdFrom { get; set; }

		public string[] requiredDlcIds { get; set; }

		public string[] forbiddenDlcIds { get; set; }

		public int difficulty { get; set; }

		public bool disableStoryTraits { get; set; }

		public int fixedCoordinate { get; private set; }

		public Skip skip { get; private set; }

		public ClusterCategory clusterCategory { get; set; }

		public int startWorldIndex { get; set; }

		public int width { get; set; }

		public int height { get; set; }

		public int numRings { get; set; }

		public int menuOrder { get; set; }

		public string coordinatePrefix { get; private set; }

		public List<string> clusterTags { get; private set; }

		public string[] startingMinions { get; private set; }

		public ClusterLayout()
		{
			numRings = 12;
			fixedCoordinate = -1;
			welcomeMessage = null;
			clusterAudio = new ClusterAudioSettings();
			clusterTags = new List<string>();
			clusterUnlocks = new List<LoreCollectionOverride>();
			startingMinions = null;
		}

		public static string GetName(string path, string addPrefix)
		{
			return FileSystem.Normalize(System.IO.Path.Combine(addPrefix + "clusters", System.IO.Path.GetFileNameWithoutExtension(path)));
		}

		public string GetStartWorld()
		{
			return worldPlacements[startWorldIndex].world;
		}

		public string GetCoordinatePrefix()
		{
			if (string.IsNullOrEmpty(coordinatePrefix))
			{
				string text = "";
				string[] array = Strings.Get(name).String.Split(' ');
				int a = 5 - array.Length;
				bool flag = true;
				string[] array2 = array;
				foreach (string input in array2)
				{
					if (!flag)
					{
						text += "-";
					}
					string text2 = Regex.Replace(input, "(a|e|i|o|u)", "");
					text += text2.Substring(0, Mathf.Min(a, text2.Length)).ToUpper();
					flag = false;
				}
				coordinatePrefix = text;
			}
			return coordinatePrefix;
		}

		public bool HasAnyTags(List<string> tags)
		{
			foreach (string tag in tags)
			{
				if (clusterTags.Contains(tag))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasAllTags(List<string> tags)
		{
			foreach (string tag in tags)
			{
				if (!clusterTags.Contains(tag))
				{
					return false;
				}
			}
			return true;
		}

		public string[] GetRequiredDlcIds()
		{
			return requiredDlcIds;
		}

		public string[] GetForbiddenDlcIds()
		{
			return forbiddenDlcIds;
		}
	}
}
