using STRINGS;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackScreen : KModalScreen
{
	public LocText title;

	public KButton dismissButton;

	public KButton closeButton;

	public KButton bugForumsButton;

	public KButton suggestionForumsButton;

	public KButton logsDirectoryButton;

	public KButton saveFilesDirectoryButton;

	protected override void OnSpawn()
	{
		base.OnSpawn();
		title.SetText(UI.FRONTEND.FEEDBACK_SCREEN.TITLE);
		dismissButton.onClick += () =>
		{
			Deactivate();
		};
		closeButton.onClick += () =>
		{
			Deactivate();
		};
		bugForumsButton.onClick += () =>
		{
			App.OpenWebURL("https://forums.kleientertainment.com/klei-bug-tracker/oni/");
		};
		suggestionForumsButton.onClick += () =>
		{
			App.OpenWebURL("https://forums.kleientertainment.com/forums/forum/133-oxygen-not-included-suggestions-and-feedback/");
		};
		logsDirectoryButton.onClick += () =>
		{
			App.OpenWebURL(Util.LogsFolder());
		};
		saveFilesDirectoryButton.onClick += () =>
		{
			App.OpenWebURL(SaveLoader.GetSavePrefix());
		};
		if (SteamUtils.IsSteamRunningOnSteamDeck())
		{
			logsDirectoryButton.GetComponentInParent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
			saveFilesDirectoryButton.gameObject.SetActive(value: false);
			logsDirectoryButton.gameObject.SetActive(value: false);
		}
	}
}
