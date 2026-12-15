using System;
using TMPro;
using UnityEngine;

public class KInputTextField : TMP_InputField
{
	private const float VALUE_CHANGE_REFRESH_DELAY = 0.2f;

	private bool waitingForValueChangeRefresh;

	private bool skipValueChangeRefreshDelay;

	private float timeOfLastEditCompletion = -1f;

	public System.Action OnValueChangesPaused;

	protected override void Awake()
	{
		base.Awake();
		base.onValueChanged.AddListener((string value) =>
		{
			if (value.IsNullOrWhiteSpace())
			{
				skipValueChangeRefreshDelay = true;
			}
			timeOfLastEditCompletion = Time.unscaledTime;
			waitingForValueChangeRefresh = true;
		});
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (waitingForValueChangeRefresh && (skipValueChangeRefreshDelay || Time.unscaledTime - timeOfLastEditCompletion >= 0.2f))
		{
			waitingForValueChangeRefresh = false;
			skipValueChangeRefreshDelay = false;
			OnValueChangesPaused?.Invoke();
		}
	}

	private KInputTextField()
	{
		onFocus = (System.Action)Delegate.Combine(onFocus, (System.Action)(() =>
		{
			if (SteamGamepadTextInput.IsActive())
			{
				SteamGamepadTextInput.ShowTextInputScreen("", base.text, OnGamepadInputDismissed);
			}
		}));
	}

	private void OnGamepadInputDismissed(SteamGamepadTextInputData data)
	{
		if (data.submitted)
		{
			base.text = data.input;
		}
		OnDeselect(null);
	}

	public void ForceChangeValueRefresh()
	{
		skipValueChangeRefreshDelay = true;
	}
}
