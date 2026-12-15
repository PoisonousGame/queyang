using System.Diagnostics;
using KSerialization;
using UnityEngine;
using YamlDotNet.Serialization;

[DebuggerDisplay("{x}, {y}")]
public struct Vector2f
{
	[Serialize]
	public float x;

	[Serialize]
	public float y;

	public float X
	{
		get
		{
			return x;
		}
		set
		{
			x = value;
		}
	}

	public float Y
	{
		get
		{
			return y;
		}
		set
		{
			y = value;
		}
	}

	[YamlIgnore]
	public float sqrMagnitude => Mathf.Pow(x, 2f) + Mathf.Pow(y, 2f);

	[YamlIgnore]
	public float magnitude => Mathf.Sqrt(sqrMagnitude);

	[YamlIgnore]
	public Vector2f normalized => this / magnitude;

	public Vector2f(int a, int b)
	{
		x = a;
		y = b;
	}

	public Vector2f(float a, float b)
	{
		x = a;
		y = b;
	}

	public Vector2f(Vector2 src)
	{
		x = src.x;
		y = src.y;
	}

	public static Vector2 operator +(Vector2f u, Vector2 v)
	{
		return new Vector2(u.x + v.x, u.y + v.y);
	}

	public static Vector2 operator +(Vector2 u, Vector2f v)
	{
		return new Vector2(u.x + v.x, u.y + v.y);
	}

	public static Vector2f operator +(Vector2f u, Vector2f v)
	{
		return new Vector2f(u.x + v.x, u.y + v.y);
	}

	public static Vector2f operator -(Vector2f u, Vector2f v)
	{
		return new Vector2f(u.x - v.x, u.y - v.y);
	}

	public static Vector2f operator *(Vector2f u, Vector2f v)
	{
		return new Vector2f(u.x * v.x, u.y * v.y);
	}

	public static Vector2f operator /(Vector2f u, Vector2f v)
	{
		return new Vector2f(u.x / v.x, u.y / v.y);
	}

	public static Vector2f operator *(Vector2f v, float s)
	{
		return new Vector2f(v.x * s, v.y * s);
	}

	public static Vector2f operator /(Vector2f v, float s)
	{
		return new Vector2f(v.x / s, v.y / s);
	}

	public static Vector2f operator +(Vector2f u, float scalar)
	{
		return new Vector2f(u.x + scalar, u.y + scalar);
	}

	public static Vector2f operator -(Vector2f u, float scalar)
	{
		return new Vector2f(u.x - scalar, u.y - scalar);
	}

	public static bool operator ==(Vector2f u, Vector2f v)
	{
		if (u.x == v.x)
		{
			return u.y == v.y;
		}
		return false;
	}

	public static bool operator !=(Vector2f u, Vector2f v)
	{
		if (u.x == v.x)
		{
			return u.y != v.y;
		}
		return true;
	}

	public static implicit operator Vector2(Vector2f v)
	{
		return new Vector2(v.x, v.y);
	}

	public static implicit operator Vector2f(Vector2 v)
	{
		return new Vector2f(v.x, v.y);
	}

	public bool Equals(Vector2 v)
	{
		if (v.x == x)
		{
			return v.y == y;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		try
		{
			Vector2f vector2f = (Vector2f)obj;
			return vector2f.x == x && vector2f.y == y;
		}
		catch
		{
			return false;
		}
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ y.GetHashCode();
	}

	public override string ToString()
	{
		return $"{x}, {y}";
	}
}
