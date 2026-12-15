using UnityEngine;
using UnityEngine.UI;

public class ShowOptimizedKScreen : KScreen
{
	[SerializeField]
	private LayoutGroup enableLayoutOnShow;

	private CanvasGroup canvasGroup;

	private GraphicRaycaster graphicRaycaster;

	protected override void OnPrefabInit()
	{
		base.OnPrefabInit();
		canvasGroup = GetComponent<CanvasGroup>();
		graphicRaycaster = GetComponent<GraphicRaycaster>();
	}

	public override void Show(bool show = true)
	{
		mouseOver = false;
		canvasGroup.alpha = (show ? 1 : 0);
		canvasGroup.interactable = show;
		canvasGroup.blocksRaycasts = show;
		graphicRaycaster.enabled = show;
		OnShow(show);
		if (enableLayoutOnShow != null)
		{
			enableLayoutOnShow.enabled = show;
		}
	}

	public override bool IsScreenActive()
	{
		return canvasGroup.alpha > 0f;
	}
}
