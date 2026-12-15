using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EventSystem
{
	private struct Entry
	{
		public Action<object> handler;

		public Action<object, object> extHandler;

		public object context;

		public int hash;

		public int id;

		public bool extended;

		public Entry(int hash, Action<object> handler, int id)
		{
			this.handler = handler;
			this.hash = hash;
			this.id = id;
			extended = false;
			extHandler = null;
			context = null;
		}

		public Entry(int hash, Action<object, object> handler, object data, int id)
		{
			extended = true;
			this.handler = null;
			extHandler = handler;
			context = data;
			this.id = id;
			this.hash = hash;
		}

		public void Invoke(object data)
		{
			if (extended)
			{
				if (extHandler != null)
				{
					extHandler(context, data);
				}
			}
			else if (handler != null)
			{
				handler(data);
			}
		}
	}

	private struct SubscribedEntry
	{
		public GameObject go;

		public int id;

		public SubscribedEntry(GameObject go, int id)
		{
			this.go = go;
			this.id = id;
		}
	}

	private struct IntraObjectRoute
	{
		public int eventHash;

		public int handlerIndex;

		public IntraObjectRoute(int eventHash, int handlerIndex)
		{
			this.eventHash = eventHash;
			this.handlerIndex = handlerIndex;
		}

		public bool IsValid()
		{
			return eventHash != 0;
		}
	}

	private struct RemovalEntry
	{
		public int hash;

		public int id;

		public RemovalEntry(int hash, int id)
		{
			this.hash = hash;
			this.id = id;
		}
	}

	private struct IdInfo
	{
		public int hash;

		public int index;

		public IdInfo(int hash, int index)
		{
			this.hash = hash;
			this.index = index;
		}
	}

	public abstract class IntraObjectHandlerBase
	{
		public abstract void Trigger(GameObject gameObject, object eventData);
	}

	public class IntraObjectHandler<ComponentType> : IntraObjectHandlerBase where ComponentType : Component
	{
		private Action<ComponentType, object> handler;

		public static bool IsStatic(Delegate del)
		{
			if (del.Target != null)
			{
				return del.Target.GetType().GetCustomAttributes(inherit: false).OfType<CompilerGeneratedAttribute>()
					.Any();
			}
			return true;
		}

		public IntraObjectHandler(Action<ComponentType, object> handler)
		{
			Debug.Assert(IsStatic(handler), "IntraObjectHandler method must be static to avoid allocations");
			this.handler = handler;
		}

		public static implicit operator IntraObjectHandler<ComponentType>(Action<ComponentType, object> handler)
		{
			return new IntraObjectHandler<ComponentType>(handler);
		}

		public override void Trigger(GameObject gameObject, object eventData)
		{
			ListPool<ComponentType, IntraObjectHandler<ComponentType>>.PooledList pooledList = ListPool<ComponentType, IntraObjectHandler<ComponentType>>.Allocate();
			gameObject.GetComponents(pooledList);
			foreach (ComponentType item in pooledList)
			{
				handler(item, eventData);
			}
			pooledList.Recycle();
		}

		public override string ToString()
		{
			return ((handler.Target != null) ? handler.Target.GetType().ToString() : "STATIC") + "." + handler.Method.ToString();
		}
	}

	public const int InvalidHandle = -1;

	private int nextId;

	private int currentlyTriggering;

	private bool dirty;

	private ArrayRef<SubscribedEntry> subscribedEvents;

	private Dictionary<int, List<Entry>> entryMap = new Dictionary<int, List<Entry>>();

	private Dictionary<int, IdInfo> idToIndex = new Dictionary<int, IdInfo>();

	private ArrayRef<IntraObjectRoute> intraObjectRoutes;

	private ArrayRef<RemovalEntry> pendingRemovals;

	private static Dictionary<int, List<IntraObjectHandlerBase>> intraObjectDispatcher = new Dictionary<int, List<IntraObjectHandlerBase>>();

	private LoggerFIO log;

	public EventSystem()
	{
		log = new LoggerFIO("Events");
	}

	public void Trigger(GameObject go, int hash, object data = null)
	{
		if (App.IsExiting)
		{
			return;
		}
		currentlyTriggering++;
		if (intraObjectDispatcher.TryGetValue(hash, out var value))
		{
			for (int i = 0; i != intraObjectRoutes.size; i++)
			{
				if (intraObjectRoutes[i].eventHash == hash)
				{
					value[intraObjectRoutes[i].handlerIndex].Trigger(go, data);
				}
			}
		}
		if (entryMap.TryGetValue(hash, out var value2))
		{
			int count = value2.Count;
			for (int j = 0; j < count; j++)
			{
				value2[j].Invoke(data);
			}
		}
		currentlyTriggering--;
		if (!dirty || currentlyTriggering != 0)
		{
			return;
		}
		dirty = false;
		List<Entry> value3 = null;
		int num = 0;
		for (int k = 0; k < pendingRemovals.Count; k++)
		{
			RemovalEntry removalEntry = pendingRemovals[k];
			if (removalEntry.hash != num)
			{
				if (!entryMap.TryGetValue(removalEntry.hash, out value3))
				{
					continue;
				}
				num = removalEntry.hash;
			}
			if (idToIndex.TryGetValue(removalEntry.id, out var value4))
			{
				RemoveEntry(value4.hash, value3, value4.index);
			}
		}
		pendingRemovals.Clear();
		intraObjectRoutes.RemoveAllSwap((IntraObjectRoute route) => !route.IsValid());
	}

	public void OnCleanUp()
	{
		for (int num = subscribedEvents.size - 1; num >= 0; num--)
		{
			SubscribedEntry subscribedEntry = subscribedEvents[num];
			if (subscribedEntry.go != null)
			{
				subscribedEntry.go.Unsubscribe(subscribedEntry.id);
			}
		}
		foreach (KeyValuePair<int, List<Entry>> item in entryMap)
		{
			List<Entry> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				Entry value2 = value[i];
				value2.handler = null;
				value2.extHandler = null;
				value[i] = value2;
			}
			value.Clear();
		}
		entryMap.Clear();
		subscribedEvents.Clear();
		intraObjectRoutes.Clear();
		idToIndex.Clear();
	}

	public void UnregisterEvent(GameObject target, int id)
	{
		for (int i = 0; i < subscribedEvents.size; i++)
		{
			if (subscribedEvents[i].id == id && subscribedEvents[i].go == target)
			{
				subscribedEvents.RemoveAtSwap(i);
				break;
			}
		}
	}

	public void RegisterEvent(GameObject target, int id)
	{
		subscribedEvents.Add(new SubscribedEntry(target, id));
	}

	private void RemoveEntry(int hash, List<Entry> map_entries, int index)
	{
		if (currentlyTriggering == 0)
		{
			int id = map_entries[index].id;
			map_entries.RemoveAtSwap(index);
			if (index < map_entries.Count)
			{
				int id2 = map_entries[index].id;
				IdInfo value = idToIndex[id2];
				value.index = index;
				idToIndex[id2] = value;
			}
			idToIndex.Remove(id);
		}
		else
		{
			dirty = true;
			Entry value2 = map_entries[index];
			value2.handler = null;
			value2.extHandler = null;
			map_entries[index] = value2;
			pendingRemovals.Add(new RemovalEntry(hash, value2.id));
		}
	}

	public int Subscribe(int hash, Action<object> handler)
	{
		nextId = Mathf.Max(nextId + 1, 0);
		Entry item = new Entry(hash, handler, nextId);
		if (!entryMap.TryGetValue(hash, out var value))
		{
			value = new List<Entry>();
			entryMap.Add(hash, value);
		}
		value.Add(item);
		idToIndex[item.id] = new IdInfo(hash, value.Count - 1);
		return item.id;
	}

	public int Subscribe(int hash, Action<object, object> handler, object handlerData)
	{
		nextId = Mathf.Max(nextId + 1, 0);
		Entry item = new Entry(hash, handler, handlerData, nextId);
		if (!entryMap.TryGetValue(hash, out var value))
		{
			value = new List<Entry>();
			entryMap.Add(hash, value);
		}
		value.Add(item);
		idToIndex[item.id] = new IdInfo(hash, value.Count - 1);
		return item.id;
	}

	public void Unsubscribe(int hash, Action<object> handler)
	{
		if (!entryMap.TryGetValue(hash, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].handler == handler)
			{
				RemoveEntry(hash, value, i);
				break;
			}
		}
	}

	public void Unsubscribe(int id)
	{
		if (idToIndex.TryGetValue(id, out var value) && entryMap.TryGetValue(value.hash, out var value2))
		{
			RemoveEntry(value.hash, value2, value.index);
		}
	}

	public void Unsubscribe(ref int id)
	{
		Unsubscribe(id);
		id = -1;
	}

	public int Subscribe(GameObject target, int eventName, Action<object> handler)
	{
		int num = KObjectManager.Instance.GetOrCreateObject(target).GetOrCreateEventSystem().Subscribe(eventName, handler);
		RegisterEvent(target, num);
		return num;
	}

	public int Subscribe(GameObject target, int eventName, Action<object, object> handler, object handlerData)
	{
		int num = KObjectManager.Instance.GetOrCreateObject(target).GetOrCreateEventSystem().Subscribe(eventName, handler, handlerData);
		RegisterEvent(target, num);
		return num;
	}

	public int Subscribe<ComponentType>(int eventName, IntraObjectHandler<ComponentType> handler) where ComponentType : Component
	{
		if (!intraObjectDispatcher.TryGetValue(eventName, out var value))
		{
			value = new List<IntraObjectHandlerBase>();
			intraObjectDispatcher.Add(eventName, value);
		}
		int num = value.IndexOf(handler);
		if (num == -1)
		{
			value.Add(handler);
			num = value.Count - 1;
		}
		intraObjectRoutes.Add(new IntraObjectRoute(eventName, num));
		return num;
	}

	public void Unsubscribe(GameObject target, int eventName, Action<object> handler)
	{
		if (target == null)
		{
			return;
		}
		KObject kObject = KObjectManager.Instance.Get(target);
		if (kObject == null || !kObject.GetEventSystem(out var evtSys))
		{
			return;
		}
		if (evtSys.entryMap.TryGetValue(eventName, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].handler == handler)
				{
					UnregisterEvent(target, value[i].id);
					break;
				}
			}
		}
		evtSys.Unsubscribe(eventName, handler);
	}

	public void Unsubscribe(GameObject target, int id)
	{
		UnregisterEvent(target, id);
		if (target != null)
		{
			KObject kObject = KObjectManager.Instance.Get(target);
			if (kObject != null && kObject.GetEventSystem(out var evtSys))
			{
				evtSys.Unsubscribe(id);
			}
		}
	}

	public void Unsubscribe(GameObject target, ref int id)
	{
		UnregisterEvent(target, id);
		if (target != null)
		{
			KObject kObject = KObjectManager.Instance.Get(target);
			if (kObject == null || !kObject.GetEventSystem(out var evtSys))
			{
				return;
			}
			evtSys.Unsubscribe(id);
		}
		id = -1;
	}

	public void Unsubscribe(int eventName, int subscribeHandle, bool suppressWarnings = false)
	{
		int num = -1;
		for (int i = 0; i < intraObjectRoutes.Count; i++)
		{
			IntraObjectRoute intraObjectRoute = intraObjectRoutes[i];
			if (intraObjectRoute.eventHash == eventName && intraObjectRoute.handlerIndex == subscribeHandle)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			if (!suppressWarnings)
			{
				Debug.LogWarning("Failed to Unsubscribe event handler: " + intraObjectDispatcher[eventName][subscribeHandle].ToString() + "\nNot subscribed to event");
			}
		}
		else if (currentlyTriggering == 0)
		{
			intraObjectRoutes.RemoveAtSwap(num);
		}
		else
		{
			dirty = true;
			intraObjectRoutes[num] = default;
		}
	}

	public void Unsubscribe<ComponentType>(int eventName, IntraObjectHandler<ComponentType> handler, bool suppressWarnings) where ComponentType : Component
	{
		if (!intraObjectDispatcher.TryGetValue(eventName, out var value))
		{
			if (!suppressWarnings)
			{
				Debug.LogWarning($"Failed to Unsubscribe event handler: {handler.ToString()}\nNo subscriptions have been made to event {eventName}");
			}
			return;
		}
		int num = value.IndexOf(handler);
		if (num == -1)
		{
			if (!suppressWarnings)
			{
				Debug.LogWarning($"Failed to Unsubscribe event handler: {handler.ToString()}\nNot subscribed to event {eventName}");
			}
		}
		else
		{
			Unsubscribe(eventName, num, suppressWarnings);
		}
	}

	[Obsolete]
	public void Unsubscribe(string[] eventNames, Action<object> handler)
	{
		for (int i = 0; i < eventNames.Length; i++)
		{
			int hash = Hash.SDBMLower(eventNames[i]);
			Unsubscribe(hash, handler);
		}
	}
}
