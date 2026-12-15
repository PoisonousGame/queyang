using System;
using UnityEngine.EventSystems;

public class KButtonDrag : KButton, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public event System.Action onBeginDrag;

	public event System.Action onDrag;

	public event System.Action onEndDrag;

	public void ClearOnDragEvents()
	{
		onBeginDrag = null;
		onDrag = null;
		onEndDrag = null;
	}

	public void OnBeginDrag(PointerEventData data)
	{
		onBeginDrag.Signal();
	}

	public void OnDrag(PointerEventData data)
	{
		onDrag.Signal();
	}

	public void OnEndDrag(PointerEventData data)
	{
		onEndDrag.Signal();
	}
}
