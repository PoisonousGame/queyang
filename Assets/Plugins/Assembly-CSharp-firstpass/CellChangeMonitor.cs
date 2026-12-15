using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Pool;

public class CellChangeMonitor : Singleton<CellChangeMonitor>
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private struct IDJoiner
	{
		[FieldOffset(0)]
		public int front;

		[FieldOffset(4)]
		public uint back;

		[FieldOffset(0)]
		public ulong full;
	}

	private class CellChangedEntry
	{
		private struct Handler
		{
			public Action<object> callback;

			public object context;

			public ulong handlerID;

			public string name => null;

			public void Invoke()
			{
				callback(context);
			}
		}

		public static ObjectPool<CellChangedEntry> Pool = new ObjectPool<CellChangedEntry>(() => new CellChangedEntry(), null, (CellChangedEntry entry) =>
		{
			entry.Reset();
		}, null, collectionCheck: false, 10, 256);

		private Transform transform;

		private List<Handler> handlers = new List<Handler>();

		private bool inUpdate;

		private List<ulong> pendingRemoval;

		private int lastCell = -1;

		public bool Empty => handlers.Count == 0;

		public bool Valid => transform != null;

		private void Reset()
		{
			handlers.Clear();
			lastCell = -1;
		}

		public void UpdateTransform(Transform transform)
		{
			this.transform = transform;
		}

		public bool SetCell()
		{
			return SetCell(Singleton<CellChangeMonitor>.Instance.PosToCell(transform.GetPosition()));
		}

		public bool SetCell(int cell)
		{
			if (lastCell == cell)
			{
				return false;
			}
			lastCell = cell;
			return true;
		}

		public void TriggerUpdate()
		{
			inUpdate = true;
			pendingRemoval = CollectionPool<List<ulong>, ulong>.Get();
			int count = handlers.Count;
			for (int i = 0; i < count; i++)
			{
				if (!pendingRemoval.Contains(handlers[i].handlerID))
				{
					handlers[i].Invoke();
				}
			}
			inUpdate = false;
			foreach (ulong item in pendingRemoval)
			{
				RemoveHandler(item);
			}
			CollectionPool<List<ulong>, ulong>.Release(pendingRemoval);
			pendingRemoval = null;
		}

		public void AddHandler(Action<object> cb, object context, ulong id, string name = null)
		{
			handlers.Add(new Handler
			{
				callback = cb,
				context = context,
				handlerID = id
			});
		}

		public void RemoveHandler(ulong id)
		{
			if (inUpdate)
			{
				pendingRemoval.Add(id);
				return;
			}
			for (int i = 0; i < handlers.Count; i++)
			{
				if (handlers[i].handlerID == id)
				{
					handlers.RemoveAtSwap(i);
					break;
				}
			}
		}
	}

	private class MovementStateChangedEntry
	{
		private struct Handler
		{
			public ulong handlerID;

			public Action<Transform, bool, object> handler;

			public object context;

			public void Invoke(Transform t, bool b)
			{
				handler(t, b, context);
			}
		}

		private Transform transform;

		private List<Handler> handlers = new List<Handler>();

		private bool inUpdate;

		private List<ulong> pendingRemovals;

		public static ObjectPool<MovementStateChangedEntry> Pool = new ObjectPool<MovementStateChangedEntry>(() => new MovementStateChangedEntry(), null, (MovementStateChangedEntry entry) =>
		{
			entry.Clear();
		}, null, collectionCheck: false, 10, 256);

		public bool Empty
		{
			get
			{
				if (handlers != null)
				{
					return handlers.Count == 0;
				}
				return true;
			}
		}

		public void Setup(Transform transform)
		{
			this.transform = transform;
		}

		public void Clear()
		{
			transform = null;
			handlers.Clear();
		}

		public void TriggerUpdate(bool value)
		{
			inUpdate = true;
			pendingRemovals = CollectionPool<List<ulong>, ulong>.Get();
			int count = handlers.Count;
			for (int i = 0; i < count; i++)
			{
				if (!pendingRemovals.Contains(handlers[i].handlerID))
				{
					handlers[i].Invoke(transform, value);
				}
			}
			inUpdate = false;
			foreach (ulong pendingRemoval in pendingRemovals)
			{
				RemoveHandler(pendingRemoval);
			}
			CollectionPool<List<ulong>, ulong>.Release(pendingRemovals);
			pendingRemovals = null;
		}

		public void AddHandler(Action<Transform, bool, object> cb, object context, ulong id)
		{
			handlers.Add(new Handler
			{
				handler = cb,
				context = context,
				handlerID = id
			});
		}

		public void RemoveHandler(ulong id)
		{
			if (inUpdate)
			{
				pendingRemovals.Add(id);
				return;
			}
			for (int i = 0; i < handlers.Count; i++)
			{
				if (handlers[i].handlerID == id)
				{
					handlers.RemoveAtSwap(i);
					break;
				}
			}
		}
	}

	private uint nextHandlerID = 1u;

	private Dictionary<int, CellChangedEntry> cellChangedHandlers = new Dictionary<int, CellChangedEntry>();

	private Dictionary<int, MovementStateChangedEntry> movementStateChangedHandlers = new Dictionary<int, MovementStateChangedEntry>();

	private HybridListHashSet<int> pendingDirtyTransforms = new HybridListHashSet<int>();

	private HybridListHashSet<int> dirtyTransforms = new HybridListHashSet<int>();

	private HybridListHashSet<int> movingTransforms = new HybridListHashSet<int>();

	private HybridListHashSet<int> previouslyMovingTransforms = new HybridListHashSet<int>();

	private int gridWidth;

	private static ulong Join(int front, uint back)
	{
		IDJoiner iDJoiner = new IDJoiner
		{
			front = front,
			back = back
		};
		return iDJoiner.full;
	}

	private static void Split(ulong id, out int front, out uint back)
	{
		IDJoiner iDJoiner = new IDJoiner
		{
			full = id
		};
		front = iDJoiner.front;
		back = iDJoiner.back;
	}

	public void MarkDirty(Transform transform)
	{
		if (gridWidth != 0)
		{
			pendingDirtyTransforms.Add(transform.GetInstanceID());
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				MarkDirty(transform.GetChild(i));
			}
		}
	}

	public bool IsMoving(Transform transform)
	{
		return movingTransforms.Contains(transform.GetInstanceID());
	}

	public ulong RegisterMovementStateChanged(Transform transform, Action<Transform, bool, object> handler, object context)
	{
		int instanceID = transform.GetInstanceID();
		if (!movementStateChangedHandlers.TryGetValue(instanceID, out var value))
		{
			value = MovementStateChangedEntry.Pool.Get();
			value.Setup(transform);
			movementStateChangedHandlers[instanceID] = value;
		}
		ulong num = Join(instanceID, nextHandlerID);
		nextHandlerID++;
		value.AddHandler(handler, context, num);
		return num;
	}

	public void UnregisterMovementStateChanged(ref ulong handlerid)
	{
		Split(handlerid, out var front, out var _);
		if (movementStateChangedHandlers.TryGetValue(front, out var value))
		{
			value.RemoveHandler(handlerid);
			handlerid = 0uL;
			if (value.Empty)
			{
				MovementStateChangedEntry.Pool.Release(value);
				movementStateChangedHandlers.Remove(front);
			}
		}
	}

	public ulong RegisterCellChangedHandler(Transform transform, Action<object> callback, object context = null, string debug_name = null)
	{
		int instanceID = transform.GetInstanceID();
		CellChangedEntry value = null;
		if (!cellChangedHandlers.TryGetValue(instanceID, out value))
		{
			value = CellChangedEntry.Pool.Get();
			cellChangedHandlers[instanceID] = value;
		}
		value.UpdateTransform(transform);
		ulong num = Join(instanceID, nextHandlerID);
		nextHandlerID++;
		value.AddHandler(callback, context, num, debug_name);
		return num;
	}

	public void UnregisterCellChangedHandler(ref ulong handlerID)
	{
		Split(handlerID, out var front, out var _);
		if (cellChangedHandlers.TryGetValue(front, out var value))
		{
			value.RemoveHandler(handlerID);
			if (value.Empty)
			{
				CellChangedEntry.Pool.Release(value);
				cellChangedHandlers.Remove(front);
			}
			handlerID = 0uL;
		}
	}

	public void ClearLastKnownCell(Transform transform)
	{
		int instanceID = transform.GetInstanceID();
		if (cellChangedHandlers.TryGetValue(instanceID, out var value))
		{
			value.SetCell(-1);
		}
	}

	public int PosToCell(Vector3 pos)
	{
		float x = pos.x;
		int num = (int)(pos.y + 0.05f);
		int num2 = (int)x;
		return num * gridWidth + num2;
	}

	public void SetGridSize(int grid_width, int grid_height)
	{
		gridWidth = grid_width;
	}

	public void RenderEveryTick()
	{
		pendingDirtyTransforms.Swap(dirtyTransforms);
		pendingDirtyTransforms.Clear();
		previouslyMovingTransforms.Clear();
		previouslyMovingTransforms.Swap(movingTransforms);
		for (int i = 0; i < dirtyTransforms.Count; i++)
		{
			int num = dirtyTransforms[i];
			if (cellChangedHandlers.TryGetValue(num, out var value))
			{
				if (!value.Valid)
				{
					continue;
				}
				if (value.SetCell())
				{
					value.TriggerUpdate();
				}
			}
			movingTransforms.Add(num);
			if (!previouslyMovingTransforms.Contains(num) && movementStateChangedHandlers.TryGetValue(num, out var value2))
			{
				value2.TriggerUpdate(value: true);
			}
		}
		for (int j = 0; j < previouslyMovingTransforms.Count; j++)
		{
			int num2 = previouslyMovingTransforms[j];
			if (!movingTransforms.Contains(num2) && movementStateChangedHandlers.TryGetValue(num2, out var value3))
			{
				value3.TriggerUpdate(value: false);
			}
		}
		dirtyTransforms.Clear();
	}

	private void Validate()
	{
	}
}
