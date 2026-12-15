using System.Collections.Generic;
using System.Runtime.Serialization;
using KSerialization;
using UnityEngine;

[SerializationConfig(MemberSerialization.OptIn)]
[AddComponentMenu("KMonoBehaviour/Plugins/KPrefabID")]
public class KPrefabID : KMonoBehaviour, ISaveLoadable, IHasDlcRestrictions
{
	public delegate void PrefabFn(GameObject go);

	public const int InvalidInstanceID = -1;

	private static int nextUniqueID = 0;

	[ReadOnly]
	public Tag SaveLoadTag;

	public Tag PrefabTag;

	private int TagsHash;

	private bool initialized;

	private bool dirtyTagsHash = true;

	[Serialize]
	public int InstanceID;

	public int defaultLayer;

	public List<Descriptor> AdditionalRequirements;

	public List<Descriptor> AdditionalEffects;

	[Serialize]
	private HashSet<Tag> serializedTags = new HashSet<Tag>();

	[HideInInspector]
	public string[] requiredDlcIds;

	[HideInInspector]
	public string[] forbiddenDlcIds;

	private HashSet<Tag> tags = new HashSet<Tag>();

	private static Tag IgnoredHashTag = TagManager.Create("Preserved");

	private static readonly EventSystem.IntraObjectHandler<KPrefabID> OnObjectDestroyedDelegate = new EventSystem.IntraObjectHandler<KPrefabID>((KPrefabID component, object data) =>
	{
		component.OnObjectDestroyed(data);
	});

	public static int NextUniqueID
	{
		get
		{
			return nextUniqueID;
		}
		set
		{
			nextUniqueID = value;
		}
	}

	public bool pendingDestruction { get; private set; }

	public bool conflicted { get; private set; }

	public HashSet<Tag> Tags
	{
		get
		{
			DebugUtil.DevAssert(initialized, "This object is has not been initialized, Tags is not valid. Is it an inactive prefab?");
			return tags;
		}
	}

	public event PrefabFn instantiateFn;

	public event PrefabFn prefabInitFn;

	public event PrefabFn prefabSpawnFn;

	public string[] GetRequiredDlcIds()
	{
		return requiredDlcIds;
	}

	public string[] GetForbiddenDlcIds()
	{
		return forbiddenDlcIds;
	}

	public void SetDlcRestrictions(IHasDlcRestrictions restrictions)
	{
		requiredDlcIds = restrictions.GetRequiredDlcIds();
		forbiddenDlcIds = restrictions.GetForbiddenDlcIds();
	}

	public Tag PrefabID()
	{
		return PrefabTag;
	}

	public bool IsPrefabID(Tag prefab_id)
	{
		return PrefabTag == prefab_id;
	}

	public bool IsAnyPrefabID(Tag[] ids)
	{
		for (int i = 0; i < ids.Length; i++)
		{
			if (PrefabTag == ids[i])
			{
				return true;
			}
		}
		return false;
	}

	public void CopyTags(KPrefabID other)
	{
		foreach (Tag tag in other.tags)
		{
			tags.Add(tag);
		}
	}

	public void CopyInitFunctions(KPrefabID other)
	{
		instantiateFn = other.instantiateFn;
		prefabInitFn = other.prefabInitFn;
		prefabSpawnFn = other.prefabSpawnFn;
	}

	public void RunInstantiateFn()
	{
		if (instantiateFn != null)
		{
			instantiateFn(base.gameObject);
			instantiateFn = null;
		}
	}

	private void ValidateTags()
	{
		DebugUtil.Assert(PrefabTag.IsValid);
		foreach (Tag serializedTag in serializedTags)
		{
			Debug.Assert(tags.Contains(serializedTag), $"serialized tag {serializedTag} is not contained in tags");
		}
	}

	public void InitializeTags(bool force_initialize = false)
	{
		if (initialized && !force_initialize)
		{
			return;
		}
		foreach (Tag serializedTag in serializedTags)
		{
			if (tags.Add(serializedTag))
			{
				dirtyTagsHash = true;
			}
		}
		initialized = true;
	}

	public void UpdateSaveLoadTag()
	{
		SaveLoadTag = new Tag(PrefabTag.Name);
	}

	public Tag GetSaveLoadTag()
	{
		return SaveLoadTag;
	}

	public int GetTagsHash()
	{
		UpdateTagsHash();
		return TagsHash;
	}

	public void UpdateTagsHash()
	{
		InitializeTags();
		if (!dirtyTagsHash)
		{
			return;
		}
		int num = 0;
		foreach (Tag tag in tags)
		{
			if (tag != IgnoredHashTag)
			{
				num ^= tag.GetHash();
			}
		}
		TagsHash = num;
		dirtyTagsHash = false;
	}

	protected override void OnPrefabInit()
	{
		base.OnPrefabInit();
		Subscribe(1969584890, OnObjectDestroyedDelegate);
		InitializeTags(force_initialize: true);
		if (prefabInitFn != null)
		{
			prefabInitFn(base.gameObject);
			prefabInitFn = null;
		}
		GetComponent<IStateMachineControllerHack>()?.CreateSMIS();
	}

	protected override void OnSpawn()
	{
		InitializeTags(force_initialize: true);
		GetComponent<IStateMachineControllerHack>()?.StartSMIS();
		if (prefabSpawnFn != null)
		{
			prefabSpawnFn(base.gameObject);
			prefabSpawnFn = null;
		}
	}

	protected override void OnCmpEnable()
	{
		InitializeTags(force_initialize: true);
	}

	public void AddTag(Tag tag, bool serialize = false)
	{
		DebugUtil.Assert(tag.IsValid);
		if (tags.Add(tag))
		{
			dirtyTagsHash = true;
			BoxingTrigger(-1582839653, new TagChangedEventData(tag, added: true));
		}
		if (serialize)
		{
			serializedTags.Add(tag);
		}
	}

	public void RemoveTag(Tag tag)
	{
		if (tags.Remove(tag))
		{
			dirtyTagsHash = true;
			BoxingTrigger(-1582839653, new TagChangedEventData(tag, added: false));
		}
		serializedTags.Remove(tag);
	}

	public void SetTag(Tag tag, bool set)
	{
		if (set)
		{
			AddTag(tag);
		}
		else
		{
			RemoveTag(tag);
		}
	}

	public bool HasTag(Tag tag)
	{
		if (!(PrefabTag == tag))
		{
			return tags.Contains(tag);
		}
		return true;
	}

	public bool HasAnyTags(List<Tag> search_tags)
	{
		for (int i = 0; i < search_tags.Count; i++)
		{
			Tag tag = search_tags[i];
			if (PrefabTag == tag || tags.Contains(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyTags(Tag[] search_tags)
	{
		foreach (Tag tag in search_tags)
		{
			if (PrefabTag == tag || tags.Contains(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllTags(Tag[] search_tags)
	{
		foreach (Tag tag in search_tags)
		{
			if (PrefabTag != tag && !tags.Contains(tag))
			{
				return false;
			}
		}
		return true;
	}

	public override bool Equals(object o)
	{
		KPrefabID kPrefabID = o as KPrefabID;
		if (kPrefabID != null)
		{
			return PrefabTag == kPrefabID.PrefabTag;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return PrefabTag.GetHashCode();
	}

	public static int GetUniqueID()
	{
		return NextUniqueID++;
	}

	public string GetDebugName()
	{
		return base.name + "(" + InstanceID + ")";
	}

	protected override void OnCleanUp()
	{
		pendingDestruction = true;
		if (InstanceID != -1)
		{
			KPrefabIDTracker.Get().Unregister(this);
		}
		Trigger(1969584890);
	}

	[OnDeserialized]
	internal void OnDeserializedMethod()
	{
		InitializeTags(force_initialize: true);
		KPrefabIDTracker kPrefabIDTracker = KPrefabIDTracker.Get();
		if ((bool)kPrefabIDTracker.GetInstance(InstanceID))
		{
			conflicted = true;
		}
		kPrefabIDTracker.Register(this);
	}

	private void OnObjectDestroyed(object data)
	{
		pendingDestruction = true;
	}

	public void SetUnityEditorConfigOverride(string filename)
	{
	}
}
