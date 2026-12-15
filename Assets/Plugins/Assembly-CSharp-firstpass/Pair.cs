using System;

[Serializable]
public struct Pair<T, U> : IEquatable<Pair<T, U>>
{
	public T first;

	public U second;

	public Pair(T a, U b)
	{
		first = a;
		second = b;
	}

	public bool Equals(Pair<T, U> other)
	{
		ref T reference = ref first;
		object obj = other.first;
		if (reference.Equals(obj))
		{
			ref U reference2 = ref second;
			object obj2 = other.second;
			return reference2.Equals(obj2);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return first.GetHashCode() ^ second.GetHashCode();
	}
}
