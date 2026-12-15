using System;
using KSerialization;
using UnityEngine;

[SerializationConfig(MemberSerialization.OptIn)]
public class KMonoBehaviour : MonoBehaviour, IStateMachineTarget, ISaveLoadable, IUniformGridObject
{
	public static GameObject lastGameObject;

	public static KObject lastObj;

	public static bool isPoolPreInit;

	public static bool isLoadingScene;

	private KObject obj;

	private bool isInitialized;

	protected bool autoRegisterSimRender = true;

	protected bool simRenderLoadBalance;

	public bool isSpawned { get; private set; }

	public new Transform transform => base.transform;

	public bool isNull => this == null;

	GameObject IStateMachineTarget.gameObject => base.gameObject;

	string IStateMachineTarget.name => base.name;

	public void Awake()
	{
		if (!App.IsExiting)
		{
			InitializeComponent();
		}
	}

	public void InitializeComponent()
	{
		if (isInitialized)
		{
			return;
		}
		if (!isPoolPreInit && Application.isPlaying && lastGameObject != base.gameObject)
		{
			lastGameObject = base.gameObject;
			lastObj = KObjectManager.Instance.GetOrCreateObject(base.gameObject);
		}
		obj = lastObj;
		isInitialized = true;
		MyAttributes.OnAwake(this);
		if (isPoolPreInit)
		{
			return;
		}
		try
		{
			OnPrefabInit();
		}
		catch (Exception ex)
		{
			string msg = "Error in " + base.name + "." + GetType().Name + ".OnPrefabInit at " + transform.position;
			DebugUtil.LogExceptionCallstack(this, msg, ex.ToString(), ex);
		}
	}

	private void OnEnable()
	{
		if (!App.IsExiting)
		{
			OnCmpEnable();
		}
	}

	protected virtual void OnDisable()
	{
		if (!App.IsExiting && !isLoadingScene)
		{
			OnCmpDisable();
		}
	}

	public bool IsInitialized()
	{
		return isInitialized;
	}

	public void OnDestroy()
	{
		OnForcedCleanUp();
		if (App.IsExiting)
		{
			return;
		}
		if (isLoadingScene)
		{
			OnLoadLevel();
			return;
		}
		if (KObjectManager.Instance != null && !base.gameObject.activeSelf)
		{
			KObjectManager.Instance.QueueDestroy(obj);
		}
		OnCleanUp();
		SimAndRenderScheduler.instance.Remove(this);
	}

	public void Start()
	{
		if (!App.IsExiting)
		{
			Spawn();
		}
	}

	public void Spawn()
	{
		if (isSpawned)
		{
			return;
		}
		if (!isInitialized)
		{
			Debug.LogError(base.name + "." + GetType().Name + " is not initialized.");
			return;
		}
		isSpawned = true;
		if (autoRegisterSimRender)
		{
			SimAndRenderScheduler.instance.Add(this, simRenderLoadBalance);
		}
		MyAttributes.OnStart(this);
		try
		{
			OnSpawn();
		}
		catch (Exception ex)
		{
			string msg = "Error in " + base.name + "." + GetType().Name + ".OnSpawn at " + transform.position;
			DebugUtil.LogExceptionCallstack(this, msg, ex.ToString(), ex);
		}
	}

	protected virtual void OnPrefabInit()
	{
	}

	protected virtual void OnSpawn()
	{
	}

	protected virtual void OnCmpEnable()
	{
	}

	protected virtual void OnCmpDisable()
	{
	}

	protected virtual void OnCleanUp()
	{
	}

	protected virtual void OnForcedCleanUp()
	{
	}

	protected virtual void OnLoadLevel()
	{
	}

	public T FindOrAdd<T>() where T : KMonoBehaviour
	{
		return this.FindOrAddComponent<T>();
	}

	public void FindOrAdd<T>(ref T c) where T : KMonoBehaviour
	{
		c = FindOrAdd<T>();
	}

	public T Require<T>() where T : Component
	{
		return this.RequireComponent<T>();
	}

	public int Subscribe(int hash, Action<object> handler)
	{
		return obj.GetOrCreateEventSystem().Subscribe(hash, handler);
	}

	public int Subscribe(int hash, Action<object, object> handler, object handlerData)
	{
		return obj.GetOrCreateEventSystem().Subscribe(hash, handler, handlerData);
	}

	public int Subscribe(GameObject target, int hash, Action<object> handler)
	{
		return obj.GetOrCreateEventSystem().Subscribe(target, hash, handler);
	}

	public int Subscribe(GameObject target, int hash, Action<object, object> handler, object handlerData)
	{
		return obj.GetOrCreateEventSystem().Subscribe(target, hash, handler, handlerData);
	}

	public int Subscribe<ComponentType>(int hash, EventSystem.IntraObjectHandler<ComponentType> handler) where ComponentType : Component
	{
		return obj.GetOrCreateEventSystem().Subscribe(hash, handler);
	}

	public void Unsubscribe(int hash, Action<object> handler)
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Unsubscribe(hash, handler);
		}
	}

	public void Unsubscribe(int id)
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Unsubscribe(id);
		}
	}

	public void Unsubscribe(ref int id)
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Unsubscribe(id);
		}
		id = -1;
	}

	public void Unsubscribe(GameObject target, int hash, Action<object> handler)
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Unsubscribe(target, hash, handler);
		}
	}

	public void Unsubscribe(GameObject target, int id)
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Unsubscribe(target, id);
		}
	}

	public void Unsubscribe(GameObject target, ref int id)
	{
		Unsubscribe(target, id);
		id = -1;
	}

	public void Unsubscribe<ComponentType>(int hash, EventSystem.IntraObjectHandler<ComponentType> handler, bool suppressWarnings = false) where ComponentType : Component
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Unsubscribe(hash, handler, suppressWarnings);
		}
	}

	public void Trigger(int hash, object data = null)
	{
		if (obj != null && obj.GetEventSystem(out var evtSys))
		{
			evtSys.Trigger(base.gameObject, hash, data);
		}
	}

	[Obsolete("Use BoxingTrigger to avoid sended boxing object to garbage collection, be careful to unbox parameter in any handlers")]
	public void Trigger<T>(int hash, T data) where T : struct
	{
		Trigger(hash, (object)data);
	}

	public void BoxingTrigger(int hash, bool data)
	{
		Trigger(hash, (object)BoxedBools.Box(data));
	}

	public void BoxingTrigger<T>(int hash, T data) where T : struct
	{
		Boxed<T> boxed = Boxed<T>.Get(data);
		Trigger(hash, (object)boxed);
		boxed.Release();
	}

	public static void PlaySound(string sound)
	{
		if (sound == null)
		{
			return;
		}
		try
		{
			if (SoundListenerController.Instance == null)
			{
				KFMOD.PlayUISound(sound);
			}
			else
			{
				KFMOD.PlayOneShot(sound, SoundListenerController.Instance.transform.GetPosition());
			}
		}
		catch
		{
			DebugUtil.LogWarningArgs("AUDIOERROR: Missing [" + sound + "]");
		}
	}

	public static void PlaySound3DAtLocation(string sound, Vector3 location)
	{
		if (SoundListenerController.Instance != null)
		{
			try
			{
				KFMOD.PlayOneShot(sound, location);
			}
			catch
			{
				DebugUtil.LogWarningArgs("AUDIOERROR: Missing [" + sound + "]");
			}
		}
	}

	public void PlaySound3D(string asset)
	{
		try
		{
			KFMOD.PlayOneShot(asset, transform.GetPosition());
		}
		catch
		{
			DebugUtil.LogWarningArgs("AUDIOERROR: Missing [" + asset + "]");
		}
	}

	public virtual Vector2 PosMin()
	{
		return transform.GetPosition();
	}

	public virtual Vector2 PosMax()
	{
		return transform.GetPosition();
	}

	ComponentType IStateMachineTarget.GetComponent<ComponentType>()
	{
		return GetComponent<ComponentType>();
	}
}
