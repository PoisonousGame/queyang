using System;
using System.Collections.Generic;

namespace ProcGen
{
	[Serializable]
	public class DlcMixingSettings
	{
		public class SpaceDestinationMix
		{
			public int minTier { get; private set; }

			public int maxTier { get; private set; }

			public string type { get; private set; }

			public SpaceDestinationMix()
			{
				minTier = 0;
				maxTier = 99;
			}
		}

		public List<SpaceDestinationMix> spaceDesinations { get; private set; }

		public List<SpaceMapPOIPlacement> spacePois { get; private set; }

		public List<LoreCollectionOverride> globalLoreUnlocks { get; private set; }

		public DlcMixingSettings()
		{
			spaceDesinations = new List<SpaceDestinationMix>();
			spacePois = new List<SpaceMapPOIPlacement>();
			globalLoreUnlocks = new List<LoreCollectionOverride>();
		}
	}
}
