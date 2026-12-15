using System.Collections.Generic;

public class RingList<T>
{
	private List<T> data;

	public int Count => data.Count;

	public T this[int offset]
	{
		get
		{
			int index = (offset % data.Count + data.Count) % data.Count;
			return data[index];
		}
		set
		{
			int index = (offset % data.Count + data.Count) % data.Count;
			data[index] = value;
		}
	}

	public RingList(int size)
		: this(size, default(T))
	{
	}

	public RingList(int size, T initial)
	{
		data = new List<T>(size);
		for (int i = 0; i < size; i++)
		{
			data.Add(initial);
		}
	}
}
