using System;
using KSerialization.Converters;

namespace ProcGen
{
	[Serializable]
	public class Mob : SampleDescriber
	{
		public enum Location
		{
			Floor = 0,
			Ceiling = 1,
			Air = 2,
			BackWall = 3,
			NearWater = 4,
			NearLiquid = 5,
			Solid = 6,
			Water = 7,
			ShallowLiquid = 8,
			Surface = 9,
			LiquidFloor = 10,
			AnyFloor = 11,
			LiquidCeiling = 12,
			Liquid = 13,
			EntombedFloorPeek = 14,
			AnchoredToBackWall = 15,
			LiquidFloorCavityNoRequired = 16
		}

		public string prefabName { get; private set; }

		public int width { get; private set; }

		public int height { get; private set; }

		public int paddingX { get; private set; }

		[StringEnumConverter]
		public Location location { get; private set; }

		public Mob()
		{
		}

		public Mob(Location location)
		{
			this.location = location;
		}
	}
}
