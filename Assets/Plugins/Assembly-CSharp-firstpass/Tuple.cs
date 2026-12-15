using System;
using System.Collections.Generic;

public class Tuple<T, U> : IEquatable<Tuple<T, U>>
{
	public T first;

	public U second;

	public Tuple(T a, U b)
	{
		first = a;
		second = b;
	}

	public override bool Equals(object obj)
	{
		if (obj is Tuple<T, U> tuple && EqualityComparer<T>.Default.Equals(first, tuple.first))
		{
			return EqualityComparer<U>.Default.Equals(second, tuple.second);
		}
		return false;
	}

	public bool Equals(Tuple<T, U> other)
	{
		if (EqualityComparer<T>.Default.Equals(first, other.first))
		{
			return EqualityComparer<U>.Default.Equals(second, other.second);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (unchecked(405212230 * -1521134295) + EqualityComparer<T>.Default.GetHashCode(first)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(second);
	}
}
public class Tuple<T, U, V> : IEquatable<Tuple<T, U, V>>
{
	public T first;

	public U second;

	public V third;

	public Tuple(T a, U b, V c)
	{
		first = a;
		second = b;
		third = c;
	}

	public override bool Equals(object obj)
	{
		if (obj is Tuple<T, U, V> tuple && EqualityComparer<T>.Default.Equals(first, tuple.first) && EqualityComparer<U>.Default.Equals(second, tuple.second))
		{
			return EqualityComparer<V>.Default.Equals(third, tuple.third);
		}
		return false;
	}

	public bool Equals(Tuple<T, U, V> other)
	{
		if (EqualityComparer<T>.Default.Equals(first, other.first) && EqualityComparer<U>.Default.Equals(second, other.second))
		{
			return EqualityComparer<V>.Default.Equals(third, other.third);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((unchecked(1888190068 * -1521134295) + EqualityComparer<T>.Default.GetHashCode(first)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(second)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(third);
	}
}
