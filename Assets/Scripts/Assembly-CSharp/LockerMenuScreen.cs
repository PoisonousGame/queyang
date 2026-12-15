using System;
using STRINGS;
using UnityEngine;
using UnityEngine.UI;

public class LockerMenuScreen : KModalScreen
{
	public static LockerMenuScreen Instance;

	[SerializeField]
	private MultiToggle buttonInventory;

	[SerializeField]
	private MultiToggle buttonDuplicants;

	[SerializeField]
	private MultiToggle buttonOutfitBroswer;

	[SerializeField]
	private MultiToggle buttonClaimItems;

	[SerializeField]
	private LocText descriptionArea;

	[SerializeField]
	private KButton closeButton;

	[SerializeField]
	private GameObject dropsAvailableNotification;

	[SerializeField]
	private GameObject noConnectionIcon;

	private const string LOCKER_MENU_MUSIC = "Music_SupplyCloset";

	private const string MUSIC_PARAMETER = "SupplyClosetView";

	[SerializeField]
	private Material desatUIMaterial;

	private bool refreshRequested;

	[SerializeField]
	private GameObject DLCLogoContainer;

	[SerializeField]
	private GameObject DLCLogoPrefab;

	protected override void OnActivate()
	{
		Instance = this;
		Show(show: false);
	}

	public override float GetSortKey()
	{
		return 40f;
	}

	public void ShowInventoryScreen()
	{
		if (!base.isActiveAndEnabled)
		{
			Show();
		}
		LockerNavigator.Instance.PushScreen(LockerNavigator.Instance.kleiInventoryScreen);
		MusicManager.instance.SetSongParameter("Music_SupplyCloset", "SupplyClosetView", "inventory");
	}

	protected override void OnPrefabInit()
	{
		base.OnPrefabInit();
		MultiToggle multiToggle = buttonInventory;
		multiToggle.onClick = (System.Action)Delegate.Combine(multiToggle.onClick, (System.Action)(() =>
		{
			ShowInventoryScreen();
		}));
		MultiToggle multiToggle2 = buttonDuplicants;
		multiToggle2.onClick = (System.Action)Delegate.Combine(multiToggle2.onClick, (System.Action)(() =>
		{
			MinionBrowserScreenConfig.Personalities().ApplyAndOpenScreen();
			MusicManager.instance.SetSongParameter("Music_SupplyCloset", "SupplyClosetView", "dupe");
		}));
		MultiToggle multiToggle3 = buttonOutfitBroswer;
		multiToggle3.onClick = (System.Action)Delegate.Combine(multiToggle3.onClick, (System.Action)(() =>
		{
			OutfitBrowserScreenConfig.Mannequin().ApplyAndOpenScreen();
			MusicManager.instance.SetSongParameter("Music_SupplyCloset", "SupplyClosetView", "wardrobe");
		}));
		closeButton.onClick += () =>
		{
			Show(show: false);
		};
		ConfigureHoverForButton(buttonInventory, UI.LOCKER_MENU.BUTTON_INVENTORY_DESCRIPTION);
		ConfigureHoverForButton(buttonDuplicants, UI.LOCKER_MENU.BUTTON_DUPLICANTS_DESCRIPTION);
		ConfigureHoverForButton(buttonOutfitBroswer, UI.LOCKER_MENU.BUTTON_OUTFITS_DESCRIPTION);
		descriptionArea.text = UI.LOCKER_MENU.DEFAULT_DESCRIPTION;
		CreateDLCLogos();
	}

	private void ConfigureHoverForButton(MultiToggle toggle, string desc, bool useHoverColor = true)
	{
		Color defaultColor = new Color(79f / 255f, 87f / 255f, 98f / 255f, 1f);
		Color hoverColor = new Color(179f / 255f, 93f / 255f, 8f / 15f, 1f);
		toggle.onEnter = null;
		toggle.onExit = null;
		toggle.onEnter = (System.Action)Delegate.Combine(toggle.onEnter, OnHoverEnterFn(toggle, desc));
		toggle.onExit = (System.Action)Delegate.Combine(toggle.onExit, OnHoverExitFn(toggle));
		System.Action OnHoverEnterFn(MultiToggle multiToggle, string text)
		{
			Image headerBackground = multiToggle.GetComponent<HierarchyReferences>().GetReference<RectTransform>("HeaderBackground").GetComponent<Image>();
			return () =>
			{
				KMonoBehaviour.PlaySound(GlobalAssets.GetSound("HUD_Mouseover"));
				if (useHoverColor)
				{
					headerBackground.color = hoverColor;
				}
				descriptionArea.text = text;
			};
		}
		System.Action OnHoverExitFn(MultiToggle multiToggle)
		{
			Image headerBackground = multiToggle.GetComponent<HierarchyReferences>().GetReference<RectTransform>("HeaderBackground").GetComponent<Image>();
			return () =>
			{
				KMonoBehaviour.PlaySound(GlobalAssets.GetSound("HUD_Mouseover"));
				if (useHoverColor)
				{
					headerBackground.color = defaultColor;
				}
				descriptionArea.text = UI.LOCKER_MENU.DEFAULT_DESCRIPTION;
			};
		}
	}

	public override void Show(bool show = true)
	{
		base.Show(show);
		if (show)
		{
			AudioMixer.instance.Start(AudioMixerSnapshots.Get().FrontEndSupplyClosetSnapshot);
			MusicManager.instance.OnSupplyClosetMenu(paused: true, 0.5f);
			MusicManager.instance.PlaySong("Music_SupplyCloset");
			ThreadedHttps<KleiAccount>.Instance.AuthenticateUser(TriggerShouldRefreshClaimItems);
		}
		else
		{
			AudioMixer.instance.Stop(AudioMixerSnapshots.Get().FrontEndSupplyClosetSnapshot);
			MusicManager.instance.OnSupplyClosetMenu(paused: false, 1f);
			if (MusicManager.instance.SongIsPlaying("Music_SupplyCloset"))
			{
				MusicManager.instance.StopSong("Music_SupplyCloset");
			}
		}
		RefreshClaimItemsButton();
	}

	private void TriggerShouldRefreshClaimItems()
	{
		refreshRequested = true;
	}

	protected override void OnSpawn()
	{
		base.OnSpawn();
		if (KPrivacyPrefs.instance.disableDataCollection)
		{
			noConnectionIcon.GetComponent<ToolTip>().SetSimpleTooltip(UI.LOCKER_MENU.OFFLINE_ICON_TOOLTIP_DATA_COLLECTIONS);
		}
	}

	protected override void OnForcedCleanUp()
	{
		base.OnForcedCleanUp();
	}

	private void RefreshClaimItemsButton()
	{
		noConnectionIcon.SetActive(!ThreadedHttps<KleiAccount>.Instance.HasValidTicket());
		refreshRequested = false;
		bool hasClaimable = PermitItems.HasUnopenedItem();
		dropsAvailableNotification.SetActive(hasClaimable);
		buttonClaimItems.ChangeState((!hasClaimable) ? 1 : 0);
		buttonClaimItems.GetComponent<HierarchyReferences>().GetReference<Image>("FGIcon").material = (hasClaimable ? null : desatUIMaterial);
		buttonClaimItems.onClick = null;
		MultiToggle multiToggle = buttonClaimItems;
		multiToggle.onClick = (System.Action)Delegate.Combine(multiToggle.onClick, (System.Action)(() =>
		{
			if (hasClaimable)
			{
				UnityEngine.Object.FindFirstObjectByType<KleiItemDropScreen>(FindObjectsInactive.Include).Show();
				Show(show: false);
			}
		}));
		ConfigureHoverForButton(buttonClaimItems, hasClaimable ? UI.LOCKER_MENU.BUTTON_CLAIM_DESCRIPTION : UI.LOCKER_MENU.BUTTON_CLAIM_NONE_DESCRIPTION, hasClaimable);
	}

	public override void OnKeyDown(KButtonEvent e)
	{
		if (e.TryConsume(Action.Escape) || e.TryConsume(Action.MouseRight))
		{
			Show(show: false);
			AudioMixer.instance.Stop(AudioMixerSnapshots.Get().FrontEndSupplyClosetSnapshot);
			MusicManager.instance.OnSupplyClosetMenu(paused: false, 1f);
			if (MusicManager.instance.SongIsPlaying("Music_SupplyCloset"))
			{
				MusicManager.instance.StopSong("Music_SupplyCloset");
			}
		}
		base.OnKeyDown(e);
	}

	private void Update()
	{
		if (refreshRequested)
		{
			RefreshClaimItemsButton();
		}
	}

	private void CreateDLCLogos()
	{
		foreach (DlcManager.DlcInfo dlcInfo in DlcManager.DLC_PACKS.Values)
		{
			if (!dlcInfo.isCosmetic)
			{
				continue;
			}
			GameObject gameObject = Util.KInstantiateUI(DLCLogoPrefab, DLCLogoContainer, force_active: true);
			Image component = gameObject.GetComponent<Image>();
			component.sprite = Assets.GetSprite(DlcManager.GetDlcLargeLogo(dlcInfo.id));
			component.material = (DlcManager.IsContentSubscribed(dlcInfo.id) ? GlobalResources.Instance().AnimUIMaterial : GlobalResources.Instance().AnimMaterialUIDesaturated);
			gameObject.GetComponent<MultiToggle>().states[0].sprite = Assets.GetSprite(DlcManager.GetDlcSmallLogo(dlcInfo.id));
			string text = DlcManager.GetDlcTitle(dlcInfo.id);
			if (!DlcManager.IsContentSubscribed(dlcInfo.id))
			{
				if (DlcManager.CanPurchase(dlcInfo.id))
				{
					text = text + "\n\n" + UI.FRONTEND.MAINMENU.DLC.CONTENT_NOTOWNED_PURCHASE_TOOLTIP;
				}
				else if (DlcManager.CanWishlist(dlcInfo.id))
				{
					text = text + "\n\n" + UI.FRONTEND.MAINMENU.DLC.CONTENT_NOTOWNED_WISHLIST_TOOLTIP;
				}
			}
			else
			{
				text = string.Concat(text, "\n\n", UI.FRONTEND.MAINMENU.DLC.CONTENT_INSTALLED_LABEL, "\n\n", UI.FRONTEND.MAINMENU.DLC.COSMETIC_CONTENT_ACTIVE_TOOLTIP, "\n\n", UI.FRONTEND.MAINMENU.DLC.CONTENT_NOTOWNED_WISHLIST_TOOLTIP);
			}
			gameObject.GetComponent<ToolTip>().SetSimpleTooltip(text);
			MultiToggle component2 = gameObject.GetComponent<MultiToggle>();
			component2.onClick = (System.Action)Delegate.Combine(component2.onClick, (System.Action)(() =>
			{
				if (!dlcInfo.storeUrl.IsNullOrWhiteSpace())
				{
					App.OpenWebURL(dlcInfo.storeUrl);
				}
			}));
			gameObject.gameObject.SetActive(value: true);
		}
	}
}
