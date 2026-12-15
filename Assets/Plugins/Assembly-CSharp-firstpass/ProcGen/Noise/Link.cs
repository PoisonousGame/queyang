namespace ProcGen.Noise
{
	public class Link
	{
		public enum Type
		{
			None = 0,
			Primitive = 1,
			Filter = 2,
			Transformer = 3,
			Selector = 4,
			Modifier = 5,
			Combiner = 6,
			FloatPoints = 7,
			ControlPoints = 8,
			Terminator = 9
		}

		public Type type { get; set; }

		public string name { get; set; }

		public Link()
		{
		}

		public Link(Type type, string name)
		{
			this.type = type;
			this.name = name;
		}
	}
}
