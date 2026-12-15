using System;
using UnityEngine.EventSystems;

public class KPointerImage : KImage, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	public event System.Action onPointerEnter;

	public event System.Action onPointerExit;

	public event System.Action onPointerDown;

	public event System.Action onPointerUp;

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

	public void OnPointerDown(PointerEventData eventData)
	{
		if (onPointerDown != null)
		{
			onPointerDown();
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (onPointerUp != null)
		{
			onPointerUp();
		}
	}

	public void ClearPointerEvents()
	{
		onPointerEnter = null;
		onPointerExit = null;
		onPointerDown = null;
		onPointerUp = null;
	}
}
