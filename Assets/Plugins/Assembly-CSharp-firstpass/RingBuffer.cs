public class RingBuffer<T>
{
	private RingList<T> data;

	private int index;

	public int Count => data.Count;

	public T this[int offset] => data[offset + index];

	public RingBuffer(int capacity)
		: this(capacity, default(T))
	{
	}

	public RingBuffer(int capacity, T initial)
	{
		data = new RingList<T>(capacity, initial);
		index = -1;
	}

	public void Add(T value)
	{
		index = (index + 1) % data.Count;
		data[index] = value;
	}
}
