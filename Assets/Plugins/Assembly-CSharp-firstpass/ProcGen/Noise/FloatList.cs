using System;
using System.Collections.Generic;

namespace ProcGen.Noise
{
	[Serializable]
	public class FloatList : NoiseBase
	{
		public List<float> points { get; set; }

		public override Type GetObjectType()
		{
			return typeof(FloatList);
		}

		public FloatList()
		{
			points = new List<float>();
			points.Add(0f);
			points.Add(1f);
		}
	}
}
