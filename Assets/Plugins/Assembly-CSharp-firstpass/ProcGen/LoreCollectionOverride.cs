using System;

namespace ProcGen
{
	[Serializable]
	public class LoreCollectionOverride
	{
		public enum OrderRule
		{
			Prepend = 0,
			Append = 1,
			Replace = 2,
			Invalid = 3
		}

		public string id { get; set; }

		public string collection { get; set; }

		public OrderRule orderRule { get; private set; }

		public LoreCollectionOverride()
		{
			orderRule = OrderRule.Prepend;
		}
	}
}
