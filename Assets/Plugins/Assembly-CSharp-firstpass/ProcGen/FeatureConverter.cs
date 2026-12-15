using KSerialization.Converters;

namespace ProcGen
{
	public class FeatureConverter
	{
		public enum Shape
		{
			Circle = 0,
			Oval = 1,
			Blob = 2,
			Square = 3,
			Rectangle = 4,
			Line = 5
		}

		[StringEnumConverter]
		public Shape shape { get; private set; }

		public MinMax size { get; private set; }

		public MinMax density { get; private set; }

		public ChangeFloats mass { get; private set; }

		public ChangeFloats temperature { get; private set; }
	}
}
