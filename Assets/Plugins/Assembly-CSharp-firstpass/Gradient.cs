using System;

[Serializable]
public class Gradient<T>
{
	public T content { get; set; }

	public float bandSize { get; set; }

	public float maxValue { get; set; }

	public Gradient(T content, float bandSize)
	{
		this.bandSize = bandSize;
		this.content = content;
	}
}
