using KSerialization.Converters;

namespace ProcGen
{
	public struct ChangeFloats
	{
		public enum ChangeType
		{
			NoChange = 0,
			OverrideRange = 1,
			OverrideSet = 2,
			TakeNoiseVal = 3
		}

		[StringEnumConverter]
		public ChangeType change { get; private set; }

		public MinMax value { get; private set; }
	}
}
