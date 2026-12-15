using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToolTipScreen : KScreen
{
	public GameObject ToolTipPrefab;

	public RectTransform anchorRoot;

	private GameObject toolTipWidget;

	private ToolTip prevTooltip;

	private ToolTip tooltipSetting;

	public GameObject labelPrefab;

	private GameObject multiTooltipContainer;

	public TextStyleSetting defaultTooltipHeaderStyle;

	public TextStyleSetting defaultTooltipBodyStyle;

	private bool toolTipIsBlank;

	private Vector2 ScreenEdgePadding = new Vector2(8f, 8f);

	private ToolTip dirtyHoverTooltip;

	private bool tooltipIncubating = true;

	private CanvasScaler scaler;

	public static ToolTipScreen Instance { get; private set; }

	protected override void OnActivate()
	{
		Instance = this;
		toolTipWidget = Util.KInstantiate(ToolTipPrefab, base.gameObject);
		toolTipWidget.transform.SetParent(base.gameObject.transform, worldPositionStays: false);
		Util.Reset(toolTipWidget.transform);
		toolTipWidget.SetActive(value: false);
	}

	protected override void OnForcedCleanUp()
	{
		Instance = null;
	}

	public void SetToolTip(ToolTip tool_tip)
	{
		tooltipSetting = tool_tip;
		multiTooltipContainer = toolTipWidget.transform.Find("MultitooltipContainer").gameObject;
		ConfigureTooltip();
	}

	private void ConfigureTooltip()
	{
		if (tooltipSetting == null)
		{
			prevTooltip = null;
		}
		if (tooltipSetting != null && dirtyHoverTooltip != null && tooltipSetting == dirtyHoverTooltip)
		{
			ClearToolTip(dirtyHoverTooltip);
		}
		if (tooltipSetting != null)
		{
			tooltipSetting.RebuildDynamicTooltip();
			if (tooltipSetting.multiStringCount == 0)
			{
				clearMultiStringTooltip();
			}
			else if (prevTooltip != tooltipSetting || !multiTooltipContainer.activeInHierarchy)
			{
				prepareMultiStringTooltip(tooltipSetting);
				prevTooltip = tooltipSetting;
			}
			bool flag = multiTooltipContainer.transform.childCount != 0;
			toolTipWidget.SetActive(flag);
			if (flag)
			{
				RectTransform rectTransform = ((!(tooltipSetting.overrideParentObject == null)) ? tooltipSetting.overrideParentObject : tooltipSetting.GetComponent<RectTransform>());
				RectTransform component = toolTipWidget.GetComponent<RectTransform>();
				component.transform.SetParent(anchorRoot.transform);
				float num = 1f;
				if (scaler == null)
				{
					scaler = base.transform.parent.GetComponent<CanvasScaler>();
					if (scaler == null)
					{
						scaler = base.transform.parent.parent.GetComponent<CanvasScaler>();
					}
				}
				if (scaler != null)
				{
					num = scaler.scaleFactor;
				}
				if (!tooltipSetting.worldSpace)
				{
					anchorRoot.anchoredPosition = rectTransform.transform.GetPosition();
				}
				else
				{
					anchorRoot.anchoredPosition = WorldToScreen(rectTransform.transform.GetPosition()) + new Vector3(Screen.width / 2, Screen.height / 2, 0f);
				}
				anchorRoot.anchoredPosition = new Vector2(anchorRoot.anchoredPosition.x / num, anchorRoot.anchoredPosition.y / num);
				anchorRoot.anchoredPosition -= Vector2.up * (rectTransform.rectTransform().pivot.y * rectTransform.rectTransform().sizeDelta.y);
				anchorRoot.anchoredPosition -= Vector2.right * (rectTransform.rectTransform().pivot.x * rectTransform.rectTransform().sizeDelta.x);
				anchorRoot.anchoredPosition += Vector2.right * (rectTransform.sizeDelta.x * tooltipSetting.parentPositionAnchor.x);
				anchorRoot.anchoredPosition += Vector2.up * (rectTransform.sizeDelta.y * tooltipSetting.parentPositionAnchor.y);
				component.pivot = tooltipSetting.tooltipPivot;
				Vector2 anchorMin = (component.anchorMax = new Vector2(0f, 0f));
				component.anchorMin = anchorMin;
				component.anchoredPosition = tooltipSetting.tooltipPositionOffset * num;
				if (!tooltipSetting.worldSpace)
				{
					Rect rect = ((RectTransform)base.transform).rect;
					Vector2 vector2 = new Vector2(base.transform.GetPosition().x, base.transform.GetPosition().y) + ScreenEdgePadding;
					Vector2 vector3 = new Vector2(base.transform.GetPosition().x, base.transform.GetPosition().y) + rect.width * Vector2.right + rect.height * Vector2.up - ScreenEdgePadding * Mathf.Max(1f, num);
					vector3.x *= num;
					vector3.y *= num;
					Vector2 vector4 = default;
					vector4.x = component.GetPosition().x - component.pivot.x * (component.sizeDelta.x * num);
					vector4.y = component.GetPosition().y - component.pivot.y * (component.sizeDelta.y * num);
					Vector2 vector5 = default;
					vector5.x = component.GetPosition().x + (1f - component.pivot.x) * (component.sizeDelta.x * num);
					vector5.y = component.GetPosition().y + (1f - component.pivot.y) * (component.sizeDelta.y * num);
					Vector2 zero = Vector2.zero;
					if (vector4.x < vector2.x)
					{
						zero.x = vector2.x - vector4.x;
					}
					if (vector5.x > vector3.x)
					{
						zero.x = vector3.x - vector5.x;
					}
					if (vector4.y < vector2.y)
					{
						zero.y = vector2.y - vector4.y;
					}
					if (vector5.y > vector3.y)
					{
						zero.y = vector3.y - vector5.y;
					}
					zero /= num;
					component.anchoredPosition += zero;
				}
			}
		}
		if (((RectTransform)base.transform).GetSiblingIndex() != base.transform.parent.childCount - 1)
		{
			((RectTransform)base.transform).SetAsLastSibling();
		}
	}

	private void prepareMultiStringTooltip(ToolTip setting)
	{
		int multiStringCount = tooltipSetting.multiStringCount;
		clearMultiStringTooltip();
		for (int i = 0; i < multiStringCount; i++)
		{
			Util.KInstantiateUI(labelPrefab, null, force_active: true).transform.SetParent(multiTooltipContainer.transform);
		}
		for (int j = 0; j < tooltipSetting.multiStringCount; j++)
		{
			Transform child = multiTooltipContainer.transform.GetChild(j);
			LayoutElement component = child.GetComponent<LayoutElement>();
			TextMeshProUGUI component2 = child.GetComponent<TextMeshProUGUI>();
			component2.text = tooltipSetting.GetMultiString(j);
			child.GetComponent<SetTextStyleSetting>().SetStyle(tooltipSetting.GetStyleSetting(j));
			if (setting.SizingSetting == ToolTip.ToolTipSizeSetting.MaxWidthWrapContent)
			{
				float minWidth = (component.preferredWidth = setting.WrapWidth);
				component.minWidth = minWidth;
				component.rectTransform().sizeDelta = new Vector2(setting.WrapWidth, 1000f);
				minWidth = (component.preferredHeight = component2.preferredHeight);
				component.minHeight = minWidth;
				minWidth = (component.preferredHeight = component2.preferredHeight);
				component.minHeight = minWidth;
				component.rectTransform().sizeDelta = new Vector2(setting.WrapWidth, component.minHeight);
				GetComponentInChildren<ContentSizeFitter>(includeInactive: true).horizontalFit = ContentSizeFitter.FitMode.MinSize;
				multiTooltipContainer.GetComponent<LayoutElement>().minWidth = setting.WrapWidth + 2f * ScreenEdgePadding.x;
			}
			else if (setting.SizingSetting == ToolTip.ToolTipSizeSetting.DynamicWidthNoWrap)
			{
				GetComponentInChildren<ContentSizeFitter>(includeInactive: true).horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
				Vector2 preferredValues = component2.GetPreferredValues();
				LayoutElement component3 = multiTooltipContainer.GetComponent<LayoutElement>();
				float num = (component.preferredWidth = preferredValues.x);
				float minWidth = (component.minWidth = num);
				component3.minWidth = minWidth;
				minWidth = (component.preferredHeight = preferredValues.y);
				component.minHeight = minWidth;
				GetComponentInChildren<ContentSizeFitter>(includeInactive: true).SetLayoutHorizontal();
				GetComponentInChildren<ContentSizeFitter>(includeInactive: true).SetLayoutVertical();
				multiTooltipContainer.rectTransform().sizeDelta = new Vector2(component.minWidth, component.minHeight);
				multiTooltipContainer.transform.parent.rectTransform().sizeDelta = multiTooltipContainer.rectTransform().sizeDelta;
			}
			component2.ForceMeshUpdate();
		}
		tooltipIncubating = true;
	}

	private void Update()
	{
		if (tooltipSetting != null)
		{
			tooltipSetting.UpdateWhileHovered();
		}
		if (multiTooltipContainer == null || anchorRoot == null)
		{
			return;
		}
		if (dirtyHoverTooltip != null)
		{
			ToolTip tt = dirtyHoverTooltip;
			MakeDirtyTooltipClean(tt);
			ClearToolTip(tt);
		}
		if (tooltipIncubating)
		{
			tooltipIncubating = false;
			if (anchorRoot.GetComponentInChildren<Image>() != null)
			{
				anchorRoot.GetComponentInChildren<Image>(includeInactive: true).enabled = false;
			}
			multiTooltipContainer.transform.localScale = Vector3.zero;
			toolTipIsBlank = true;
			for (int i = 0; i < multiTooltipContainer.transform.childCount; i++)
			{
				if (multiTooltipContainer.transform.GetChild(i).transform.localScale != Vector3.one)
				{
					multiTooltipContainer.transform.GetChild(i).transform.localScale = Vector3.one;
				}
				LayoutElement component = multiTooltipContainer.transform.GetChild(i).GetComponent<LayoutElement>();
				TextMeshProUGUI component2 = component.GetComponent<TextMeshProUGUI>();
				toolTipIsBlank = (component2.text == null || component2.text == "") && toolTipIsBlank;
				if (component.minHeight != component2.preferredHeight)
				{
					component.minHeight = component2.preferredHeight;
				}
			}
		}
		else if (multiTooltipContainer.transform.localScale != Vector3.one && !toolTipIsBlank)
		{
			if (anchorRoot.GetComponentInChildren<Image>() != null)
			{
				anchorRoot.GetComponentInChildren<Image>(includeInactive: true).enabled = true;
			}
			multiTooltipContainer.transform.localScale = Vector3.one;
		}
	}

	public void HotSwapTooltipString(string newString, int lineIndex)
	{
		if (multiTooltipContainer.transform.childCount > lineIndex)
		{
			multiTooltipContainer.transform.GetChild(lineIndex).GetComponent<TextMeshProUGUI>().text = newString;
		}
	}

	private void clearMultiStringTooltip()
	{
		for (int num = multiTooltipContainer.transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(multiTooltipContainer.transform.GetChild(num).gameObject);
		}
	}

	public void ClearToolTip(ToolTip tt)
	{
		if (tt == tooltipSetting)
		{
			tooltipSetting = null;
			if (toolTipWidget != null)
			{
				clearMultiStringTooltip();
				toolTipWidget.SetActive(value: false);
			}
		}
	}

	public void MarkTooltipDirty(ToolTip tt)
	{
		if (tt == tooltipSetting)
		{
			dirtyHoverTooltip = tt;
		}
	}

	public void MakeDirtyTooltipClean(ToolTip tt)
	{
		if (tt == dirtyHoverTooltip)
		{
			dirtyHoverTooltip = null;
		}
	}
}
