using System;
using System.Collections.Generic;

public class LevelLayer : List<LayerGradient>, IMerge<LevelLayer>
{
	public LevelLayer()
	{
	}

	public LevelLayer(int size)
		: base(size)
	{
	}

	public LevelLayer(IEnumerable<LayerGradient> collection)
		: base(collection)
	{
	}

	public void ConvertBandSizeToMaxSize()
	{
		Sort((LayerGradient a, LayerGradient b) => Math.Sign(a.bandSize - b.bandSize));
		float num = 0f;
		for (int num2 = 0; num2 < base.Count; num2++)
		{
			LayerGradient layerGradient = base[num2];
			num += layerGradient.bandSize;
		}
		float num3 = 0f;
		for (int num4 = 0; num4 < base.Count; num4++)
		{
			LayerGradient layerGradient2 = base[num4];
			layerGradient2.maxValue = num3 + layerGradient2.bandSize / num;
			num3 = layerGradient2.maxValue;
		}
	}

	public LevelLayer Merge(LevelLayer other)
	{
		AddRange(other);
		return this;
	}
}
