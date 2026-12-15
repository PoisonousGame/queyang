using UnityEngine;
using UnityEngine.Pool;

public class KObject
{
	private static ObjectPool<EventSystem> eventSystemPool = new ObjectPool<EventSystem>(() => new EventSystem(), null, (EventSystem es) =>
	{
		es.OnCleanUp();
	}, null, collectionCheck: false, 32);

	private EventSystem eventSystem;

	public int id { get; private set; }

	public bool hasEventSystem => eventSystem != null;

	public KObject(GameObject go)
	{
		id = go.GetInstanceID();
	}

	~KObject()
	{
		OnCleanUp();
	}

	public void OnCleanUp()
	{
		if (eventSystem != null)
		{
			eventSystemPool.Release(eventSystem);
			eventSystem = null;
		}
	}

	public EventSystem GetOrCreateEventSystem()
	{
		if (eventSystem == null)
		{
			eventSystem = eventSystemPool.Get();
		}
		return eventSystem;
	}

	public bool GetEventSystem(out EventSystem evtSys)
	{
		evtSys = eventSystem;
		return hasEventSystem;
	}
}
