using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("KMonoBehaviour/Plugins/KBasicToggle")]
public class KBasicToggle : KMonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	private const float DoubleClickTime = 0.15f;

	private bool _isOn;

	private bool didDoubleClick;

	private IEnumerator doubleClickCoroutine;

	public bool isOn
	{
		get
		{
			return _isOn;
		}
		set
		{
			_isOn = value;
			if (onValueChanged != null)
			{
				onValueChanged(value);
			}
		}
	}

	public event System.Action onClick;

	public event System.Action onDoubleClick;

	public event System.Action onPointerEnter;

	public event System.Action onPointerExit;

	public event Action<bool> onValueChanged;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (doubleClickCoroutine != null && onDoubleClick != null)
		{
			onDoubleClick();
			didDoubleClick = true;
		}
		else
		{
			doubleClickCoroutine = DoubleClickTimer(eventData);
			StartCoroutine(doubleClickCoroutine);
		}
	}

	private IEnumerator DoubleClickTimer(PointerEventData eventData)
	{
		float startTime = Time.unscaledTime;
		while (Time.unscaledTime - startTime < 0.15f && !didDoubleClick)
		{
			yield return null;
		}
		if (!didDoubleClick && onClick != null)
		{
			isOn = !isOn;
			onClick();
			onValueChanged(isOn);
		}
		doubleClickCoroutine = null;
		didDoubleClick = false;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (onPointerEnter != null)
		{
			onPointerEnter();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (onPointerExit != null)
		{
			onPointerExit();
		}
	}
}
