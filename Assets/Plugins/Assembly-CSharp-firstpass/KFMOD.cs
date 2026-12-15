using System;
using System.Collections.Generic;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using Klei;
using UnityEngine;

public class KFMOD
{
	private struct SoundCountEntry
	{
		public int count;

		public float minObjects;

		public float maxObjects;
	}

	public struct AudioDevice
	{
		public int fmod_id;

		public string name;

		public Guid guid;

		public int systemRate;

		public SPEAKERMODE speakerMode;

		public int speakerModeChannels;

		public bool selected;
	}

	private static Dictionary<HashedString, SoundDescription> soundDescriptions = new Dictionary<HashedString, SoundDescription>();

	public static bool didFmodInitializeSuccessfully = true;

	private static Dictionary<HashedString, OneShotSoundParameterUpdater> parameterUpdaters = new Dictionary<HashedString, OneShotSoundParameterUpdater>();

	public const float kFallbackMaxDistance = 60f;

	public static AudioDevice currentDevice;

	public static SoundDescription GetSoundEventDescription(HashedString path)
	{
		if (!soundDescriptions.ContainsKey(path))
		{
			return default;
		}
		return soundDescriptions[path];
	}

	public static string GetEventReferencePath(EventReference event_ref)
	{
		EventDescription eventDescription = RuntimeManager.GetEventDescription(event_ref.Guid);
		string path = "";
		if (eventDescription.isValid())
		{
			eventDescription.getPath(out path);
		}
		return path;
	}

	public static void Initialize()
	{
		try
		{
			Settings instance = Settings.Instance;
			if (GenericGameSettings.instance.enableAudioLogging)
			{
				Settings.Instance.LoggingLevel = DEBUG_FLAGS.LOG;
			}
			if (!DlcManager.IsExpansion1Active())
			{
				instance.Banks.RemoveAll((string b) => b.StartsWith("expansion1_"));
			}
			foreach (KeyValuePair<string, DlcManager.DlcInfo> dlcInfo in DlcManager.DLC_PACKS)
			{
				if (!DlcManager.IsContentSubscribed(dlcInfo.Value.id))
				{
					instance.Banks.RemoveAll((string b) => b.IndexOf(dlcInfo.Value.directory, StringComparison.OrdinalIgnoreCase) >= 0);
				}
			}
			if (UnityEngine.Object.FindObjectsByType<RuntimeManager>(FindObjectsSortMode.None).Length != 0)
			{
				Debug.LogError("FMOD got initialized before we tried to initialize it! This will cause bad things to happen!");
			}
			_ = RuntimeManager.StudioSystem;
			didFmodInitializeSuccessfully = RuntimeManager.IsInitialized;
		}
		catch (Exception ex)
		{
			didFmodInitializeSuccessfully = false;
			if (!(ex.GetType() == typeof(SystemNotInitializedException)))
			{
				throw ex;
			}
			Debug.LogWarning(ex);
		}
		CollectParameterUpdaters();
		CollectSoundDescriptions();
	}

	public static void PlayOneShot(string sound, Vector3 position, float volume = 1f)
	{
		EndOneShot(BeginOneShot(sound, position, volume));
	}

	public static void PlayUISound(EventReference event_ref)
	{
		PlayUISound(GetEventReferencePath(event_ref));
	}

	public static void PlayUISound(string sound)
	{
		PlayOneShot(sound, Vector3.zero);
	}

	public static void PlayOneShotWithParameter(string sound, Vector3 position, string parameter, float parameterValue, float volume = 1f)
	{
		EventInstance instance = BeginOneShot(sound, position, volume);
		instance.setParameterByName(parameter, parameterValue);
		EndOneShot(instance);
	}

	public static void PlayUISoundWithParameter(string sound, string parameter, float parameterValue)
	{
		PlayOneShotWithParameter(sound, Vector3.zero, parameter, parameterValue);
	}

	public static void PlayOneShotWithLabeledParameter(string sound, Vector3 position, string parameter, string parameterValue, float volume = 1f)
	{
		EventInstance instance = BeginOneShot(sound, position, volume);
		instance.setParameterByNameWithLabel(parameter, parameterValue);
		EndOneShot(instance);
	}

	public static void PlayUISoundWithLabeledParameter(string sound, string parameter, string parameterValue)
	{
		PlayOneShotWithLabeledParameter(sound, Vector3.zero, parameter, parameterValue);
	}

	public static EventInstance BeginOneShot(EventReference event_ref, Vector3 position, float volume = 1f)
	{
		if (event_ref.IsNull || App.IsExiting || !RuntimeManager.IsInitialized)
		{
			return default;
		}
		EventInstance result = CreateInstance(event_ref);
		if (!result.isValid())
		{
			if (KFMODDebugger.instance != null)
			{
				RuntimeManager.GetEventDescription(event_ref.Guid).getPath(out var _);
			}
			return result;
		}
		Vector3 pos = new Vector3(position.x, position.y, position.z);
		if (KFMODDebugger.instance != null)
		{
			RuntimeManager.GetEventDescription(event_ref.Guid).getPath(out var _);
		}
		ATTRIBUTES_3D attributes = pos.To3DAttributes();
		result.set3DAttributes(attributes);
		result.setVolume(volume);
		return result;
	}

	public static EventInstance BeginOneShot(string sound, Vector3 position, float volume = 1f)
	{
		if (sound.IsNullOrWhiteSpace())
		{
			return default;
		}
		return BeginOneShot(RuntimeManager.PathToEventReference(sound), position, volume);
	}

	public static bool EndOneShot(EventInstance instance)
	{
		if (!instance.isValid())
		{
			return false;
		}
		instance.start();
		instance.release();
		return true;
	}

	public static EventInstance CreateInstance(EventReference event_ref)
	{
		if (!RuntimeManager.IsInitialized)
		{
			return default;
		}
		EventInstance eventInstance;
		try
		{
			eventInstance = RuntimeManager.CreateInstance(event_ref);
		}
		catch (EventNotFoundException obj)
		{
			Debug.LogWarning(obj);
			return default;
		}
		eventInstance.getDescription(out var description);
		description.getPath(out var path);
		HashedString path2 = path;
		SoundDescription soundEventDescription = GetSoundEventDescription(path2);
		OneShotSoundParameterUpdater.Sound sound = new OneShotSoundParameterUpdater.Sound
		{
			ev = eventInstance,
			path = path2,
			description = soundEventDescription
		};
		OneShotSoundParameterUpdater[] oneShotParameterUpdaters = soundEventDescription.oneShotParameterUpdaters;
		for (int i = 0; i < oneShotParameterUpdaters.Length; i++)
		{
			oneShotParameterUpdaters[i].Play(sound);
		}
		return eventInstance;
	}

	public static EventInstance CreateInstance(string path)
	{
		return CreateInstance(RuntimeManager.PathToEventReference(path));
	}

	private static void CollectSoundDescriptions()
	{
		Bank[] array = null;
		RuntimeManager.StudioSystem.getBankList(out array);
		Bank[] array2 = array;
		foreach (Bank bank in array2)
		{
			bank.getEventList(out var array3);
			for (int j = 0; j < array3.Length; j++)
			{
				EventDescription eventDescription = array3[j];
				eventDescription.getPath(out var path);
				HashedString key = path;
				SoundDescription value = new SoundDescription
				{
					path = path
				};
				float min = 0f;
				float max = 0f;
				eventDescription.getMinMaxDistance(out min, out max);
				if (max == 0f)
				{
					max = 60f;
				}
				value.falloffDistanceSq = max * max;
				List<OneShotSoundParameterUpdater> list = new List<OneShotSoundParameterUpdater>();
				int count = 0;
				eventDescription.getParameterDescriptionCount(out count);
				SoundDescription.Parameter[] array4 = new SoundDescription.Parameter[count];
				for (int k = 0; k < count; k++)
				{
					eventDescription.getParameterDescriptionByIndex(k, out var parameter);
					string text = parameter.name;
					array4[k] = new SoundDescription.Parameter
					{
						name = new HashedString(text),
						id = parameter.id
					};
					OneShotSoundParameterUpdater value2 = null;
					if (parameterUpdaters.TryGetValue(text, out value2))
					{
						list.Add(value2);
					}
				}
				value.parameters = array4;
				value.oneShotParameterUpdaters = list.ToArray();
				soundDescriptions[key] = value;
			}
		}
	}

	private static void CollectParameterUpdaters()
	{
		foreach (Type currentDomainType in App.GetCurrentDomainTypes())
		{
			if (currentDomainType.IsAbstract)
			{
				continue;
			}
			bool flag = false;
			Type baseType = currentDomainType.BaseType;
			while (baseType != null)
			{
				if (baseType == typeof(OneShotSoundParameterUpdater))
				{
					flag = true;
					break;
				}
				baseType = baseType.BaseType;
			}
			if (flag)
			{
				OneShotSoundParameterUpdater oneShotSoundParameterUpdater = (OneShotSoundParameterUpdater)Activator.CreateInstance(currentDomainType);
				DebugUtil.Assert(!parameterUpdaters.ContainsKey(oneShotSoundParameterUpdater.parameter));
				parameterUpdaters[oneShotSoundParameterUpdater.parameter] = oneShotSoundParameterUpdater;
			}
		}
	}

	public static void RenderEveryTick(float dt)
	{
		foreach (KeyValuePair<HashedString, OneShotSoundParameterUpdater> parameterUpdater in parameterUpdaters)
		{
			parameterUpdater.Value.Update(dt);
		}
	}
}
