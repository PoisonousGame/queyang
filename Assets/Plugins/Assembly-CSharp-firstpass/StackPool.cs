using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class StackPool<ObjectType, PoolIdentifier>
{
	[DebuggerDisplay("Count={Count}")]
	public class PooledStack : Stack<ObjectType>, IDisposable
	{
		public void Recycle()
		{
			StackPool<ObjectType, PoolIdentifier>.Free(this);
		}

		public void Dispose()
		{
			Recycle();
		}
	}

	private static ContainerPool<PooledStack, PoolIdentifier> pool = new ContainerPool<PooledStack, PoolIdentifier>();

	public static PooledStack Allocate()
	{
		return pool.Allocate();
	}

	private static void Free(PooledStack queue)
	{
		queue.Clear();
		pool.Free(queue);
	}

	public static ContainerPool GetPool()
	{
		return pool;
	}
}
