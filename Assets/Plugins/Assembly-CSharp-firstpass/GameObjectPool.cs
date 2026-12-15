using System;
using UnityEngine;
using UnityEngine.Pool;

public class GameObjectPool
{
	private ObjectPool<GameObject> impl;

	public GameObjectPool(Func<GameObject> instantiator, Action<GameObject> recycler, int initial_count = 0)
	{
		impl = new ObjectPool<GameObject>(instantiator, null, recycler, null, collectionCheck: false, initial_count);
	}

	public GameObject GetInstance()
	{
		return impl.Get();
	}

	public void ReleaseInstance(GameObject instance)
	{
		if (!object.Equals(instance, null))
		{
			impl.Release(instance);
		}
	}
}
