namespace ProcGen
{
	public class Temperature
	{
		public enum Range
		{
			ExtremelyCold = 0,
			VeryVeryCold = 1,
			VeryCold = 2,
			Cold = 3,
			Chilly = 4,
			Cool = 5,
			Mild = 6,
			Room = 7,
			HumanWarm = 8,
			HumanHot = 9,
			SomewhatHot = 10,
			Hot = 11,
			VeryHot = 12,
			ExtremelyHot = 13
		}

		public float min { get; private set; }

		public float max { get; private set; }

		public Temperature()
		{
			min = 0f;
			max = 0f;
		}
	}
}
