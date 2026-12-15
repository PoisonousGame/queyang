using System;

public class CustomGameSettingWidget : KMonoBehaviour
{
	public event Action<CustomGameSettingWidget> onSettingChanged;

	public event System.Action onRefresh;

	public event System.Action onDestroy;

	public virtual void Refresh()
	{
		if (onRefresh != null)
		{
			onRefresh();
		}
	}

	public void Notify()
	{
		if (onSettingChanged != null)
		{
			onSettingChanged(this);
		}
	}

	protected override void OnForcedCleanUp()
	{
		base.OnForcedCleanUp();
		if (onDestroy != null)
		{
			onDestroy();
		}
	}
}
