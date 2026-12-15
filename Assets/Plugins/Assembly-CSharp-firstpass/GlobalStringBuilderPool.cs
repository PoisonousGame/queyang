using System.Text;
using UnityEngine.Pool;

public static class GlobalStringBuilderPool
{
	private static ObjectPool<StringBuilder> pool = new ObjectPool<StringBuilder>(() => new StringBuilder(4096), null, null, null, collectionCheck: false, 4, 16);

	public static StringBuilder Alloc()
	{
		return pool.Get();
	}

	public static void Free(StringBuilder sb)
	{
		sb?.Clear();
		pool.Release(sb);
	}

	public static string ReturnAndFree(StringBuilder sb)
	{
		string result = sb.ToString();
		Free(sb);
		return result;
	}
}
