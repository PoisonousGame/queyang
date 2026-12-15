using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ProcGen
{
	[Serializable]
	[DebuggerDisplay("{world} ({x}, {y})")]
	public class WorldPlacement
	{
		public enum LocationType
		{
			Cluster = 0,
			Startworld = 1,
			InnerCluster = 2
		}

		[Serializable]
		public class WorldMixing
		{
			[NonSerialized]
			public bool mixingWasApplied;

			[NonSerialized]
			public string previousWorld;

			public List<string> requiredTags { get; set; }

			public List<string> forbiddenTags { get; set; }

			public List<World.TemplateSpawnRules> additionalWorldTemplateRules { get; set; }

			public List<World.AllowedCellsFilter> additionalUnknownCellFilters { get; private set; }

			public List<WeightedSubworldName> additionalSubworldFiles { get; private set; }

			public List<string> additionalSeasons { get; private set; }

			public WorldMixing()
			{
				requiredTags = new List<string>();
				forbiddenTags = new List<string>();
				additionalWorldTemplateRules = new List<World.TemplateSpawnRules>();
				additionalUnknownCellFilters = new List<World.AllowedCellsFilter>();
				additionalSubworldFiles = new List<WeightedSubworldName>();
				additionalSeasons = new List<string>();
			}
		}

		public string world { get; set; }

		public WorldMixing worldMixing { get; set; }

		public MinMaxI allowedRings { get; set; }

		public int buffer { get; set; }

		public LocationType locationType { get; set; }

		public int x { get; private set; }

		public int y { get; private set; }

		public int width { get; private set; }

		public int height { get; private set; }

		public bool startWorld { get; set; }

		public int hiddenY { get; private set; }

		public static int GetSortOrder(LocationType type)
		{
			return type switch
			{
				LocationType.Startworld => 1, 
				LocationType.InnerCluster => 2, 
				_ => 3, 
			};
		}

		public WorldPlacement()
		{
			allowedRings = new MinMaxI(0, 9999);
			buffer = 2;
			locationType = LocationType.Cluster;
			worldMixing = new WorldMixing();
		}

		public void SetPosition(Vector2I pos)
		{
			x = pos.X;
			y = pos.Y;
		}

		public void SetSize(Vector2I size)
		{
			width = size.X;
			height = size.Y;
		}

		public bool IsMixingPlacement()
		{
			if (worldMixing.requiredTags.Count == 0)
			{
				return worldMixing.forbiddenTags.Count != 0;
			}
			return true;
		}

		public void UndoWorldMixing()
		{
			if (worldMixing.mixingWasApplied)
			{
				world = worldMixing.previousWorld;
				worldMixing.mixingWasApplied = false;
			}
		}
	}
}
