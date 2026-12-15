using System;
using System.Collections.Generic;
using System.Diagnostics;

public static class QueuePool<ObjectType, PoolIdentifier>
{
	[DebuggerDisplay("Count={Count}")]
	public class PooledQueue : Queue<ObjectType>, IDisposable
	{
		public void Recycle()
		{
			QueuePool<ObjectType, PoolIdentifier>.Free(this);
		}

		public void Dispose()
		{
			Recycle();
		}
	}

	private static ContainerPool<PooledQueue, PoolIdentifier> pool = new ContainerPool<PooledQueue, PoolIdentifier>();

	public static PooledQueue Allocate()
	{
		return pool.Allocate();
	}

	private static void Free(PooledQueue queue)
	{
		queue.Clear();
		pool.Free(queue);
	}

	public static ContainerPool GetPool()
	{
		return pool;
	}
}
