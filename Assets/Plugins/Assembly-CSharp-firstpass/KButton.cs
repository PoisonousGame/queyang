using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[AddComponentMenu("KMonoBehaviour/Plugins/KButton")]
public class KButton : KMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	[SerializeField]
	public ButtonSoundPlayer soundPlayer;

	public KImage bgImage;

	public Image fgImage;

	public KImage[] additionalKImages;

	private bool interactable = true;

	private bool mouseOver;

	public bool isInteractable
	{
		get
		{
			return interactable;
		}
		set
		{
			interactable = value;
			UpdateColor(interactable, mouseOver, press: false);
		}
	}

	public bool GetMouseOver => mouseOver;

	public event System.Action onClick;

	public event System.Action onDoubleClick;

	public event Action<KKeyCode> onBtnClick;

	public event System.Action onPointerEnter;

	public event System.Action onPointerExit;

	public event System.Action onPointerDown;

	public event System.Action onPointerUp;

	protected override void OnSpawn()
	{
		base.OnSpawn();
		UpdateColor(interactable, hover: false, press: false);
	}

	public void ClearOnClick()
	{
		onClick = null;
		onBtnClick = null;
		onDoubleClick = null;
	}

	public void ClearOnPointerEvents()
	{
		onPointerEnter = null;
		onPointerExit = null;
		onPointerDown = null;
		onPointerUp = null;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (KInputManager.isFocused)
		{
			KInputManager.SetUserActive();
			UpdateColor(interactable, hover: false, press: false);
			onPointerUp.Signal();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (KInputManager.isFocused)
		{
			KInputManager.SetUserActive();
			UpdateColor(interactable, hover: true, press: true);
			PlayPointerDownSound();
			onPointerDown.Signal();
		}
	}

	public void SignalClick(KKeyCode btn)
	{
		if (interactable)
		{
			if (onClick != null && btn != KKeyCode.Mouse1)
			{
				onClick();
			}
			if (onBtnClick != null)
			{
				onBtnClick(btn);
			}
		}
	}

	public void SignalDoubleClick(KKeyCode btn)
	{
		if (interactable && onDoubleClick != null)
		{
			onDoubleClick();
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!KInputManager.isFocused)
		{
			return;
		}
		KInputManager.SetUserActive();
		if (interactable)
		{
			KKeyCode btn = KKeyCode.None;
			switch (eventData.button)
			{
			case PointerEventData.InputButton.Left:
				btn = KKeyCode.Mouse0;
				break;
			case PointerEventData.InputButton.Right:
				btn = KKeyCode.Mouse1;
				break;
			case PointerEventData.InputButton.Middle:
				btn = KKeyCode.Mouse2;
				break;
			}
			if ((eventData.clickCount == 1 || onDoubleClick == null) && (onClick != null || onBtnClick != null))
			{
				SignalClick(btn);
			}
			else if (eventData.clickCount == 2 && onDoubleClick != null)
			{
				SignalDoubleClick(btn);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!KInputManager.isFocused)
		{
			return;
		}
		KInputManager.SetUserActive();
		ImageToggleState[] components = GetComponents<ImageToggleState>();
		if (components != null && components.Length != 0)
		{
			ImageToggleState[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnHoverIn();
			}
		}
		UpdateColor(interactable, hover: true, press: false);
		soundPlayer.Play(1);
		mouseOver = true;
		onPointerEnter.Signal();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!KInputManager.isFocused)
		{
			return;
		}
		KInputManager.SetUserActive();
		ImageToggleState[] components = GetComponents<ImageToggleState>();
		if (components != null && components.Length != 0)
		{
			ImageToggleState[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnHoverOut();
			}
		}
		UpdateColor(interactable, hover: false, press: false);
		mouseOver = false;
		onPointerExit.Signal();
	}

	private void UpdateColor(bool interactable, bool hover, bool press)
	{
		if (bgImage == null)
		{
			bgImage = GetComponent<KImage>();
			string arg = "";
			Transform parent = base.transform;
			for (int i = 0; i < 5; i++)
			{
				if (!(parent.parent != null))
				{
					break;
				}
				parent = parent.parent;
				string arg2 = parent.name;
				arg = $"{arg2}/{arg}";
			}
			if (bgImage == null)
			{
				return;
			}
		}
		UpdateKImageColor(bgImage, interactable, hover, press);
		for (int j = 0; j < additionalKImages.Length; j++)
		{
			UpdateKImageColor(additionalKImages[j], interactable, hover, press);
		}
	}

	private void UpdateKImageColor(KImage image, bool interactable, bool hover, bool press)
	{
		if (!(image != null))
		{
			return;
		}
		if (interactable)
		{
			if (press)
			{
				image.ColorState = KImage.ColorSelector.Active;
			}
			else
			{
				image.ColorState = ((!hover) ? KImage.ColorSelector.Inactive : KImage.ColorSelector.Hover);
			}
		}
		else
		{
			image.ColorState = (hover ? KImage.ColorSelector.Disabled : KImage.ColorSelector.Disabled);
		}
	}

	public void PlayPointerDownSound()
	{
		if (!interactable || (soundPlayer.AcceptClickCondition != null && !soundPlayer.AcceptClickCondition()))
		{
			soundPlayer.Play(2);
		}
		else
		{
			soundPlayer.Play(0);
		}
	}
}
