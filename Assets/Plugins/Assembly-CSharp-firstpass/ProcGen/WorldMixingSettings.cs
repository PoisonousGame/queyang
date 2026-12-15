using System;
using System.Collections.Generic;

namespace ProcGen
{
	[Serializable]
	public class WorldMixingSettings
	{
		public const string directory = "worldMixing";

		[NonSerialized]
		public bool isModded;

		public string name { get; private set; }

		public string description { get; private set; }

		public string icon { get; private set; }

		public List<string> forbiddenClusterTags { get; private set; }

		public string world { get; private set; }

		public WorldMixingSettings()
		{
			forbiddenClusterTags = new List<string>();
		}
	}
}
