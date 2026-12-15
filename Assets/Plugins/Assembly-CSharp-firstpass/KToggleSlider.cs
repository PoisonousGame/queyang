using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class KToggleSlider : Toggle
{
	[SerializeField]
	public Color color_Dot_ON;

	[SerializeField]
	public Color color_Fill_ON;

	[SerializeField]
	public Color color_Glow_ON;

	[SerializeField]
	public Color color_Dot_OFF;

	[SerializeField]
	public Color color_Fill_OFF;

	[SerializeField]
	public Color color_Glow_OFF;

	[SerializeField]
	public Image fill;

	[SerializeField]
	public Image dot;

	[SerializeField]
	public Image glow;

	public float onEffectDuration = 0.3f;

	public float offEffectDuration = 0.3f;

	private Coroutine animationCoroutine;

	private bool hasSpawned;

	private float timer;

	protected override void Start()
	{
		base.Start();
		hasSpawned = true;
		if (base.enabled)
		{
			timer = (base.isOn ? offEffectDuration : 0f);
			InitializeAnimationCoroutine();
		}
	}

	private IEnumerator Animations()
	{
		float previousTime = -1f;
		Vector2 dotPosition = dot.rectTransform.anchoredPosition;
		while (true)
		{
			timer += Time.unscaledDeltaTime * (float)(base.isOn ? 1 : (-1));
			timer = Mathf.Clamp(timer, 0f, Mathf.Max(onEffectDuration, offEffectDuration));
			if (previousTime != timer)
			{
				float num = Mathf.Clamp(timer / (base.isOn ? onEffectDuration : offEffectDuration), 0f, 1f);
				fill.fillAmount = num;
				fill.color = Color.Lerp(color_Fill_OFF, color_Fill_ON, num);
				dot.color = Color.Lerp(color_Dot_OFF, color_Dot_ON, num);
				glow.color = Color.Lerp(color_Glow_OFF, color_Glow_ON, Mathf.Sin(num * MathF.PI));
				dotPosition.x = Mathf.Lerp(0f, dot.transform.parent.rectTransform().rect.width - dot.rectTransform.rect.width, num);
				dot.rectTransform.anchoredPosition = dotPosition;
			}
			previousTime = timer;
			yield return null;
		}
	}

	private void AbortAnimationCoroutine()
	{
		if (animationCoroutine != null)
		{
			StopCoroutine(animationCoroutine);
		}
		animationCoroutine = null;
	}

	private void InitializeAnimationCoroutine()
	{
		if (Application.isPlaying)
		{
			AbortAnimationCoroutine();
			animationCoroutine = StartCoroutine(Animations());
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (hasSpawned)
		{
			InitializeAnimationCoroutine();
		}
	}

	protected override void OnDisable()
	{
		AbortAnimationCoroutine();
		base.OnDisable();
	}
}
