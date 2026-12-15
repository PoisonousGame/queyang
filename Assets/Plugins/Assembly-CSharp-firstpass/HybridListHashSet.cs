using System.Collections.Generic;

public class HybridListHashSet<DataType>
{
	private Dictionary<DataType, int> dict;

	private List<DataType> list;

	public int Count => list.Count;

	public DataType this[int index] => list[index];

	public HybridListHashSet()
	{
		dict = new Dictionary<DataType, int>();
		list = new List<DataType>();
	}

	public HybridListHashSet(int capacity)
	{
		dict = new Dictionary<DataType, int>(capacity);
		list = new List<DataType>(capacity);
	}

	public bool Add(DataType data)
	{
		if (dict.ContainsKey(data))
		{
			return false;
		}
		dict[data] = list.Count;
		list.Add(data);
		return true;
	}

	public int Add(List<DataType> otherlist)
	{
		int num = 0;
		foreach (DataType item in otherlist)
		{
			if (Add(item))
			{
				num++;
			}
		}
		return num;
	}

	public int UnionWith(HybridListHashSet<DataType> other)
	{
		return Add(other.list);
	}

	public bool Remove(DataType data)
	{
		if (dict.TryGetValue(data, out var value))
		{
			dict.Remove(data);
			list.RemoveAtSwap(value);
			if (value < list.Count)
			{
				dict[list[value]] = value;
			}
			return true;
		}
		return false;
	}

	public int Remove(List<DataType> exclude)
	{
		int num = 0;
		foreach (DataType item in exclude)
		{
			if (Remove(item))
			{
				num++;
			}
		}
		return num;
	}

	public int Exclude(HybridListHashSet<DataType> other)
	{
		return Remove(other.list);
	}

	public bool Contains(DataType data)
	{
		return dict.ContainsKey(data);
	}

	public void Clear()
	{
		dict.Clear();
		list.Clear();
	}

	public void Swap(HybridListHashSet<DataType> other)
	{
		Util.Swap(ref dict, ref other.dict);
		Util.Swap(ref list, ref other.list);
	}
}
