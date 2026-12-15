using System;
using System.Collections;
using Klei;
using UnityEngine;
using UnityEngine.Scripting;

public class KProfilerBegin : MonoBehaviour
{
	public static int begin_counter;

	private WaitForEndOfFrame wait = new WaitForEndOfFrame();

	private bool scriptedProfileBegun;

	private int framesElapsed;

	public static System.Action OnStartCapture;

	public static System.Action OnStopCapture;

	private void Start()
	{
		StartCoroutine(FrameTicker());
	}

	private IEnumerator FrameTicker()
	{
		while (true)
		{
			yield return wait;
			TickScriptedProfile();
		}
	}

	private void TickScriptedProfile()
	{
		if (string.IsNullOrEmpty(GenericGameSettings.instance.scriptedProfile?.saveGame))
		{
			return;
		}
		if (!scriptedProfileBegun && Time.timeSinceLevelLoad >= GenericGameSettings.instance.scriptedProfile.startWaitTime)
		{
			if (GenericGameSettings.instance.scriptedProfile.disableGC)
			{
				GarbageCollector.GCMode = GarbageCollector.Mode.Disabled;
			}
			OnStartCapture?.Invoke();
			scriptedProfileBegun = true;
		}
		else if (scriptedProfileBegun)
		{
			framesElapsed++;
			if (framesElapsed >= GenericGameSettings.instance.scriptedProfile.frameCount)
			{
				OnStopCapture?.Invoke();
				App.Quit();
			}
		}
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnApplicationQuit()
	{
	}
}
