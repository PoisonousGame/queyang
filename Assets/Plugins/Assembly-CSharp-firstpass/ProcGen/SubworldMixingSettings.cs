using System;
using System.Collections.Generic;

namespace ProcGen
{
	[Serializable]
	public class SubworldMixingSettings
	{
		public const string directory = "subworldMixing";

		[NonSerialized]
		public bool isModded;

		public string name { get; private set; }

		public string description { get; private set; }

		public string icon { get; private set; }

		public List<string> forbiddenClusterTags { get; private set; }

		public WeightedSubworldName subworld { get; private set; }

		public List<string> mixingTags { get; private set; }

		public List<World.TemplateSpawnRules> additionalWorldTemplateRules { get; private set; }

		public SubworldMixingSettings()
		{
			mixingTags = new List<string>();
			additionalWorldTemplateRules = new List<World.TemplateSpawnRules>();
			forbiddenClusterTags = new List<string>();
		}
	}
}
