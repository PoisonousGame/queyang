using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class DlcManager
{
	public struct DlcInfo
	{
		public string id;

		public string bundleName;

		public string versionLetter;

		public string directory;

		public string storeUrl;

		public string smallLogo;

		public string largeLogo;

		public string banner;

		public Color bannerColor;

		public StringKey dlcTitle;

		public bool isCosmetic;

		public int mainMenuLogoWidth;

		public bool canWishlist;

		public bool canPurchase;

		public DlcInfo(string dlcName, string versionLetter, Color bannerColor, string steamUrl, string epicUrl, string railUrl, bool isCosmetic = false, string bannerOverride = null, int mainMenuLogoWidth = 144, bool isReleased = true, bool canWishlist = true, bool canPurchase = true)
		{
			string text = dlcName.Replace("_ID", "").ToLowerInvariant();
			id = dlcName;
			this.versionLetter = versionLetter;
			this.bannerColor = bannerColor;
			this.isCosmetic = isCosmetic;
			storeUrl = steamUrl;
			this.mainMenuLogoWidth = mainMenuLogoWidth;
			banner = bannerOverride ?? (text + "_banner");
			bundleName = text + "_bundle";
			directory = text;
			smallLogo = text + "_mini_logo";
			largeLogo = text + "_logo";
			dlcTitle = new StringKey("STRINGS.UI." + text.ToUpper() + ".NAME");
			this.canWishlist = canWishlist;
			this.canPurchase = canPurchase;
		}
	}

	[ThreadStatic]
	private static readonly bool IsMainThread = true;

	public const string VANILLA_ID = "";

	public const string EXPANSION1_ID = "EXPANSION1_ID";

	public const string DLC2_ID = "DLC2_ID";

	public const string DLC3_ID = "DLC3_ID";

	public const string DLC4_ID = "DLC4_ID";

	public const string DLC5_ID = "DLC5_ID";

	public const string COSMETIC1_ID = "COSMETIC1_ID";

	public static readonly string[] EXPANSION1 = new string[1] { "EXPANSION1_ID" };

	public static readonly string[] DLC2 = new string[1] { "DLC2_ID" };

	public static readonly string[] DLC3 = new string[1] { "DLC3_ID" };

	public static readonly string[] DLC4 = new string[1] { "DLC4_ID" };

	public static readonly string[] DLC5 = new string[1] { "DLC5_ID" };

	public const string EXPANSION1_VERIFICATION_FILE_NAME = "expansion1_bundle";

	public const string VANILLA_DIRECTORY = "";

	public const string EXPANSION1_DIRECTORY = "expansion1";

	public static readonly string[] COSMETIC1 = new string[1] { "COSMETIC1_ID" };

	public static List<string> CONTENT_ONLY_DLC_IDS = new List<string> { "COSMETIC1_ID" };

	public static List<string> RELEASE_ORDER = new List<string> { "", "EXPANSION1_ID" };

	public static DlcInfo EXPANSION1_INFO = new DlcInfo("EXPANSION1_ID", "S", new Color(1f, 203f / 255f, 1f / 255f), "https://store.steampowered.com/app/1452490/Oxygen_Not_Included__Spaced_Out/", "https://store.epicgames.com/en-US/p/oxygen-not-included--spaced-out", "https://www.wegame.com.cn/store/2001539/");

	public static Dictionary<string, DlcInfo> DLC_PACKS = new Dictionary<string, DlcInfo>
	{
		{
			"DLC2_ID",
			new DlcInfo("DLC2_ID", "C", new Color(1f / 255f, 11f / 15f, 1f), "https://store.steampowered.com/app/2952300/Oxygen_Not_Included_The_Frosty_Planet_Pack/", "https://store.epicgames.com/p/oxygen-not-included-oxygen-not-included-the-frosty-planet-pack-915ba1", "https://www.wegame.com.cn/store/2002196/")
		},
		{
			"DLC3_ID",
			new DlcInfo("DLC3_ID", "R", new Color(203f / 255f, 99f / 255f, 244f / 255f), "https://store.steampowered.com/app/3302470/Oxygen_Not_Included_The_Bionic_Booster_Pack/", "https://store.epicgames.com/p/oxygen-not-included-oxygen-not-included-the-bionic-booster-pack-3ba9e9", "https://www.wegame.com.cn/store/2002347")
		},
		{
			"DLC4_ID",
			new DlcInfo("DLC4_ID", "P", new Color(80f / 255f, 172f / 255f, 81f / 255f), "https://store.steampowered.com/app/3655420/Oxygen_Not_Included_The_Prehistoric_Planet_Pack/", "https://store.epicgames.com/p/oxygen-not-included-oxygen-not-included-the-prehistoric-planet-pack-c14f10", "https://www.wegame.com.cn/store/2002496", isCosmetic: false, null, 172)
		},
		{
			"DLC5_ID",
			new DlcInfo("DLC5_ID", "A", new Color(25f / 255f, 162f / 255f, 148f / 255f), "https://store.steampowered.com/app/4310080/Oxygen_Not_Included_The_Aquatic_Planet_Pack/", "https://store.epicgames.com/p/oxygen-not-included-oxygen-not-included-the-aquatic-planet-pack-cd3a3b", "https://www.wegame.com.cn/store/2002763", isCosmetic: false, null, 210)
		},
		{
			"COSMETIC1_ID",
			new DlcInfo("COSMETIC1_ID", "N", new Color(111f / 255f, 111f / 255f, 193f / 255f), "https://store.steampowered.com/app/4157740/Oxygen_Not_Included_Neutronium_Cosmetics_Pack/", "https://store.epicgames.com/en-US/p/oxygen-not-included-oxygen-not-included-neutronium-cosmetics-pack-d9e8af", "https://www.wegame.com.cn/store/2002628", isCosmetic: true, "cosmetics")
		}
	};

	private static List<string> released = null;

	private static Dictionary<string, bool> dlcPurchasedCache = new Dictionary<string, bool>();

	private static Dictionary<string, bool> dlcSubscribedCache = new Dictionary<string, bool>();

	private static Dictionary<string, bool> dlcAssetsCache = new Dictionary<string, bool>();

	private static Dictionary<string, string> dlcDotEnabled = new Dictionary<string, string>();

	[Obsolete("Use required forbidden instead of available")]
	public static readonly string[] AVAILABLE_VANILLA_ONLY = new string[1] { "" };

	[Obsolete("Use required forbidden instead of available")]
	public static readonly string[] AVAILABLE_EXPANSION1_ONLY = new string[1] { "EXPANSION1_ID" };

	[Obsolete("Use required forbidden instead of available")]
	public static readonly string[] AVAILABLE_DLC_2 = new string[1] { "DLC2_ID" };

	[Obsolete("Use required forbidden instead of available")]
	public static readonly string[] AVAILABLE_DLC_3 = new string[1] { "DLC3_ID" };

	[Obsolete("Use required forbidden instead of available")]
	public static readonly string[] AVAILABLE_ALL_VERSIONS = new string[2] { "", "EXPANSION1_ID" };

	public static List<string> RELEASED_VERSIONS
	{
		get
		{
			if (released == null)
			{
				released = new List<string>(RELEASE_ORDER);
				released.AddRange(DLC_PACKS.Keys);
			}
			return released;
		}
	}

	public static void ClearCachedValues()
	{
		dlcPurchasedCache = new Dictionary<string, bool>();
		dlcSubscribedCache = new Dictionary<string, bool>();
		dlcAssetsCache = new Dictionary<string, bool>();
	}

	public static bool IsVanillaId(string dlcId)
	{
		if (dlcId != null)
		{
			return dlcId == "";
		}
		return true;
	}

	public static bool IsDlcId(string dlcId)
	{
		if (IsVanillaId(dlcId))
		{
			return false;
		}
		if (dlcId == "EXPANSION1_ID")
		{
			return true;
		}
		return DLC_PACKS.ContainsKey(dlcId);
	}

	public static bool IsUnknownDlc(string dlcId)
	{
		if (!IsVanillaId(dlcId))
		{
			return !IsDlcId(dlcId);
		}
		return false;
	}

	public static string GetDlcTitle(string dlcId)
	{
		StringKey key = new StringKey(dlcId);
		if (dlcId == "EXPANSION1_ID")
		{
			key = EXPANSION1_INFO.dlcTitle;
		}
		if (DLC_PACKS.TryGetValue(dlcId, out var value))
		{
			key = value.dlcTitle;
		}
		else if (IsUnknownDlc(dlcId))
		{
			key = new StringKey("STRINGS.UI.UNKNOWN_DLC.NAME");
		}
		return string.Concat("<i><color=#", GetDlcBannerColor(dlcId).ToHexString(), ">", Strings.Get(key), "</color></i>");
	}

	public static string GetDlcTitleNoFormatting(string dlcId)
	{
		StringKey key = new StringKey(dlcId);
		if (dlcId == "EXPANSION1_ID")
		{
			key = EXPANSION1_INFO.dlcTitle;
		}
		if (DLC_PACKS.TryGetValue(dlcId, out var value))
		{
			key = value.dlcTitle;
		}
		return Strings.Get(key);
	}

	public static string GetDlcSmallLogo(string dlcId)
	{
		if (dlcId == "EXPANSION1_ID")
		{
			return EXPANSION1_INFO.smallLogo;
		}
		if (IsUnknownDlc(dlcId))
		{
			return "mode_segue";
		}
		if (!DLC_PACKS.TryGetValue(dlcId, out var value))
		{
			return "";
		}
		return value.smallLogo;
	}

	public static string GetDlcBanner(string dlcId)
	{
		if (dlcId == "EXPANSION1_ID")
		{
			return EXPANSION1_INFO.banner;
		}
		if (DLC_PACKS.TryGetValue(dlcId, out var value))
		{
			return value.banner;
		}
		DebugUtil.DevLogError("No banner exists for " + dlcId);
		return "unknown";
	}

	public static string GetDlcLargeLogo(string dlcId)
	{
		if (dlcId == "EXPANSION1_ID")
		{
			return EXPANSION1_INFO.largeLogo;
		}
		if (!DLC_PACKS.TryGetValue(dlcId, out var value))
		{
			return "";
		}
		return value.largeLogo;
	}

	public static string GetDlcBannerSprite(string dlcId)
	{
		if (dlcId == null || dlcId == "" || dlcId == "")
		{
			return "research_dlc_banner";
		}
		if (dlcId.Contains("COSMETIC"))
		{
			return "cosmetics_banner";
		}
		return "research_dlc_banner";
	}

	public static bool CanPurchase(string DLCID)
	{
		if (DLC_PACKS.TryGetValue(DLCID, out var value))
		{
			return value.canPurchase;
		}
		return false;
	}

	public static bool CanWishlist(string DLCID)
	{
		if (DLC_PACKS.TryGetValue(DLCID, out var value))
		{
			return value.canWishlist;
		}
		return false;
	}

	public static Color GetDlcBannerColor(string dlcId)
	{
		if (dlcId == "EXPANSION1_ID")
		{
			return EXPANSION1_INFO.bannerColor;
		}
		if (!DLC_PACKS.TryGetValue(dlcId, out var value))
		{
			return Color.magenta;
		}
		return value.bannerColor;
	}

	public static string GetMostSignificantDlc(string[] requiredDlcIds)
	{
		if (requiredDlcIds == null || requiredDlcIds.Length == 0)
		{
			return null;
		}
		return requiredDlcIds[^1];
	}

	public static bool DlcListContains(string[] list, string dlcId)
	{
		return list?.Contains(dlcId) ?? false;
	}

	public static string GetMostSignificantDlc(IHasDlcRestrictions restrictions)
	{
		return GetMostSignificantDlc(restrictions.GetRequiredDlcIds());
	}

	public static string GetContentDirectoryName(string dlcId)
	{
		if (dlcId == null || dlcId.Length != 0)
		{
			if (dlcId == "EXPANSION1_ID")
			{
				return "expansion1";
			}
			if (DLC_PACKS.TryGetValue(dlcId, out var value))
			{
				return value.directory;
			}
			Debug.LogError("No content directory name exists for " + dlcId);
			return null;
		}
		return "";
	}

	public static string GetDlcIdFromContentDirectory(string contentDirectory)
	{
		if (contentDirectory == null || contentDirectory.Length != 0)
		{
			if (contentDirectory == "expansion1")
			{
				return "EXPANSION1_ID";
			}
			foreach (KeyValuePair<string, DlcInfo> dLC_PACK in DLC_PACKS)
			{
				if (dLC_PACK.Value.directory == contentDirectory)
				{
					return dLC_PACK.Key;
				}
			}
			Debug.LogError("No dlcId matches content directory '" + contentDirectory + "'");
			return null;
		}
		return "";
	}

	public static void ToggleDLC(string id)
	{
		DebugUtil.Assert(id == "" || id == "EXPANSION1_ID", "Toggling DLC is only valid for vanilla or expansion1");
		SetContentSettingEnabled(id, !IsContentSettingEnabled(id));
	}

	public static bool ShouldLoadDLCAssets(string dlcId)
	{
		return CheckPlatformSubscription(dlcId);
	}

	public static bool IsContentSubscribed(string dlcId)
	{
		if (CheckPlatformSubscription(dlcId))
		{
			return IsContentSettingEnabled(dlcId);
		}
		return false;
	}

	public static bool IsAllContentSubscribed(List<string> dlcIds)
	{
		if (dlcIds == null)
		{
			return true;
		}
		foreach (string dlcId in dlcIds)
		{
			if (!IsContentSubscribed(dlcId))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsAllContentSubscribed(string[] dlcIds)
	{
		if (dlcIds == null)
		{
			return true;
		}
		for (int i = 0; i < dlcIds.Length; i++)
		{
			if (!IsContentSubscribed(dlcIds[i]))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsAnyContentSubscribed(string[] dlcIds)
	{
		if (dlcIds == null)
		{
			return false;
		}
		for (int i = 0; i < dlcIds.Length; i++)
		{
			if (IsContentSubscribed(dlcIds[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsCorrectDlcSubscribed(string[] required, string[] forbidden)
	{
		if (IsAllContentSubscribed(required))
		{
			return !IsAnyContentSubscribed(forbidden);
		}
		return false;
	}

	public static bool IsCorrectDlcSubscribed(IHasDlcRestrictions restrictions)
	{
		if ((restrictions.GetAnyRequiredDlcIds() == null || IsAnyContentSubscribed(restrictions.GetAnyRequiredDlcIds())) && IsAllContentSubscribed(restrictions.GetRequiredDlcIds()))
		{
			return !IsAnyContentSubscribed(restrictions.GetForbiddenDlcIds());
		}
		return false;
	}

	public static void ConvertAvailableToRequireAndForbidden(string[] dlcIds, out string[] requiredDlcIds, out string[] forbiddenDlcIds)
	{
		requiredDlcIds = null;
		forbiddenDlcIds = null;
		if (dlcIds != null)
		{
			if (dlcIds.SequenceEqual(AVAILABLE_DLC_3))
			{
				requiredDlcIds = DLC3;
			}
			else if (dlcIds.SequenceEqual(AVAILABLE_EXPANSION1_ONLY))
			{
				requiredDlcIds = EXPANSION1;
			}
			else if (dlcIds.SequenceEqual(AVAILABLE_VANILLA_ONLY))
			{
				forbiddenDlcIds = EXPANSION1;
			}
			else if (dlcIds.SequenceEqual(AVAILABLE_DLC_2))
			{
				requiredDlcIds = DLC2;
			}
			else if (dlcIds.SequenceEqual(AVAILABLE_ALL_VERSIONS))
			{
				requiredDlcIds = null;
				forbiddenDlcIds = null;
			}
			else
			{
				DebugUtil.DevLogError(string.Concat("ConvertAvailableToRequireAndForbidden received a list it did not recognize. dlcIds='", string.Concat(',', dlcIds), "'"));
			}
		}
	}

	private static bool CheckPlatformSubscription(string dlcId)
	{
		if (IsVanillaId(dlcId))
		{
			return true;
		}
		if (Application.isEditor && (!IsMainThread || !Application.isPlaying))
		{
			return true;
		}
		if (!dlcSubscribedCache.TryGetValue(dlcId, out var value))
		{
			value = DistributionPlatform.Inst.IsDLCSubscribed(dlcId);
			dlcSubscribedCache[dlcId] = value;
		}
		return value && CheckForDLCFileInstallation(dlcId);
	}

	private static bool CheckForExpansionFileExistence()
	{
		string path = Path.Combine(Application.streamingAssetsPath, "expansion1_bundle");
		bool result = false;
		try
		{
			result = File.Exists(path);
		}
		catch (Exception ex)
		{
			Debug.Log("[DlcManager] Error at reading file. CheckPlatformSubscription() - " + ex.Message);
		}
		return result;
	}

	private static bool CheckForDLCFileInstallation(string dlcId)
	{
		bool value = false;
		if (dlcAssetsCache.TryGetValue(dlcId, out value))
		{
			return value;
		}
		if (IsVanillaId(dlcId))
		{
			value = true;
		}
		else if (dlcId == "EXPANSION1_ID")
		{
			value = CheckForExpansionFileExistence();
		}
		if (DLC_PACKS.TryGetValue(dlcId, out var value2))
		{
			string path = Path.Combine(Application.streamingAssetsPath, value2.bundleName);
			try
			{
				value = File.Exists(path);
			}
			catch (Exception ex)
			{
				Debug.Log("[DlcManager] Error at reading file. CheckPlatformSubscription() - " + ex.Message);
			}
		}
		dlcAssetsCache.Add(dlcId, value);
		return value;
	}

	private static bool IsContentSettingEnabled(string dlcId)
	{
		if (IsVanillaId(dlcId))
		{
			return true;
		}
		if (!CheckPlatformSubscription(dlcId))
		{
			return false;
		}
		if (!dlcDotEnabled.ContainsKey(dlcId))
		{
			dlcDotEnabled[dlcId] = dlcId + ".ENABLED";
		}
		return KPlayerPrefs.GetInt(dlcDotEnabled[dlcId], 1) == 1;
	}

	public static bool IsContentOwned(string dlcId)
	{
		if (IsVanillaId(dlcId))
		{
			return true;
		}
		if (!dlcPurchasedCache.TryGetValue(dlcId, out var value))
		{
			value = DistributionPlatform.Inst.IsDLCPurchased(dlcId);
			dlcPurchasedCache[dlcId] = value;
		}
		return value;
	}

	public static List<string> GetOwnedDLCIds()
	{
		List<string> list = new List<string>();
		for (int num = RELEASED_VERSIONS.Count - 1; num >= 0; num--)
		{
			string text = RELEASED_VERSIONS[num];
			if (!IsVanillaId(text) && IsContentOwned(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static List<string> GetActiveDLCIds()
	{
		List<string> list = new List<string>();
		for (int num = RELEASED_VERSIONS.Count - 1; num >= 0; num--)
		{
			string text = RELEASED_VERSIONS[num];
			if (!IsVanillaId(text) && IsContentSubscribed(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static string GetContentLetter(string dlcId)
	{
		if (dlcId == null || dlcId.Length != 0)
		{
			if (dlcId == "EXPANSION1_ID")
			{
				return "S";
			}
			if (DLC_PACKS.TryGetValue(dlcId, out var value))
			{
				return value.versionLetter;
			}
			Debug.LogError("No content letter exists for " + dlcId);
			return null;
		}
		return "V";
	}

	public static string GetActiveContentLetters()
	{
		string text = "";
		text = ((!IsExpansion1Active()) ? (text + GetContentLetter("")) : (text + GetContentLetter("EXPANSION1_ID")));
		foreach (KeyValuePair<string, DlcInfo> dLC_PACK in DLC_PACKS)
		{
			string id = dLC_PACK.Value.id;
			if (IsContentSubscribed(id))
			{
				text += GetContentLetter(id);
			}
		}
		return text;
	}

	public static string GetSubscribedContentLetters()
	{
		string text = "";
		text = ((!IsExpansion1Active()) ? (text + GetContentLetter("")) : (text + GetContentLetter("EXPANSION1_ID")));
		foreach (KeyValuePair<string, DlcInfo> dLC_PACK in DLC_PACKS)
		{
			string id = dLC_PACK.Value.id;
			if (IsContentSettingEnabled(id))
			{
				text += GetContentLetter(id);
			}
		}
		return text;
	}

	private static void SetContentSettingEnabled(string dlcId, bool enabled)
	{
		Debug.Assert(dlcId != "", "There is no KPlayerPrefs value for vanilla - it is always enabled");
		bool flag = Application.isEditor || DistributionPlatform.Inst.IsDLCPurchased(dlcId);
		if (!enabled || flag)
		{
			dlcPurchasedCache.Clear();
			dlcSubscribedCache.Clear();
			KPlayerPrefs.SetInt(dlcId + ".ENABLED", enabled ? 1 : 0);
			if (enabled && !CheckPlatformSubscription(dlcId))
			{
				Debug.Log("ToggleDLCSubscription");
				DistributionPlatform.Inst.ToggleDLCSubscription(dlcId);
			}
			else if ((bool)App.instance)
			{
				Debug.Log("Restart");
				App.instance.Restart();
			}
		}
	}

	private static bool AreDlcListsIdentical(string[] list1, string[] list2)
	{
		bool flag = list1 == null || list1.Length == 0;
		bool flag2 = list2 == null || list2.Length == 0;
		if (flag & flag2)
		{
			return true;
		}
		if (flag | flag2)
		{
			return false;
		}
		return list1.SequenceEqual(list2);
	}

	public static bool AreRestrictionsIdentical(IHasDlcRestrictions a, IHasDlcRestrictions b)
	{
		if (a.IsNullOrDestroyed() || b.IsNullOrDestroyed())
		{
			DebugUtil.LogErrorArgs("Trying to compare restrictions on null objects");
		}
		if (AreDlcListsIdentical(a.GetRequiredDlcIds(), b.GetRequiredDlcIds()))
		{
			return AreDlcListsIdentical(a.GetForbiddenDlcIds(), b.GetForbiddenDlcIds());
		}
		return false;
	}

	public static string GetContentBundleName(string dlcId)
	{
		if (dlcId == "EXPANSION1_ID")
		{
			return "expansion1_bundle";
		}
		if (DLC_PACKS.ContainsKey(dlcId))
		{
			return DLC_PACKS[dlcId].bundleName;
		}
		DebugUtil.DevLogError("No bundle exists for " + dlcId);
		return dlcId;
	}

	public static bool IsPureVanilla()
	{
		return !IsExpansion1Active();
	}

	public static bool IsExpansion1Active()
	{
		return IsContentSubscribed("EXPANSION1_ID");
	}

	public static bool FeatureRadiationEnabled()
	{
		return IsExpansion1Active();
	}

	public static bool FeaturePlantMutationsEnabled()
	{
		return IsExpansion1Active();
	}

	public static bool FeatureClusterSpaceEnabled()
	{
		return IsExpansion1Active();
	}

	[Obsolete("Use IsCorrectDlcSubscribed instead")]
	public static bool IsDlcListValidForCurrentContent(string[] dlcIds)
	{
		if (dlcIds == null || dlcIds.Length == 0)
		{
			return true;
		}
		if (GetHighestActiveDlcId() == "" && dlcIds.Contains(""))
		{
			return true;
		}
		foreach (string text in dlcIds)
		{
			if (!(text == "") && IsContentSubscribed(text))
			{
				return true;
			}
		}
		return false;
	}

	[Obsolete("Use DlcManager.IsContentSubscribed to check if content is loaded or SaveLoader.Instance.IsDLCActiveForCurrentSave to check if the content is available in a save. This method will be removed in the future.")]
	public static bool IsContentActive(string dlcId)
	{
		DebugUtil.LogWarningArgs("A mod is calling IsContentActive which is obsolete and needs to be fixed.");
		if (dlcId == "" || dlcId == "EXPANSION1_ID")
		{
			return IsContentSubscribed(dlcId);
		}
		DebugUtil.LogErrorArgs("IsContentActive was called with a newer DLC which is not allowed.");
		return false;
	}

	[Obsolete]
	public static bool IsExpansion1Installed()
	{
		return CheckPlatformSubscription("EXPANSION1_ID");
	}

	[Obsolete]
	public static bool IsVanillaId(string[] dlcIds)
	{
		if (dlcIds != null)
		{
			if (dlcIds.Length == 1)
			{
				return dlcIds[0] == "";
			}
			return false;
		}
		return true;
	}

	[Obsolete]
	public static bool IsValidForVanilla(string[] dlcIds)
	{
		if (dlcIds != null)
		{
			return Array.IndexOf(dlcIds, "") != -1;
		}
		return true;
	}

	[Obsolete]
	public static bool IsExpansion1Id(string dlcId)
	{
		return dlcId == "EXPANSION1_ID";
	}

	[Obsolete]
	private static string GetInstalledDlcId()
	{
		if (CheckPlatformSubscription("EXPANSION1_ID"))
		{
			return "EXPANSION1_ID";
		}
		return "";
	}

	[Obsolete("Use IsAllContentSubscribed")]
	public static bool HasAllContentSubscribed(List<string> dlcIds)
	{
		return IsAllContentSubscribed(dlcIds);
	}

	[Obsolete("Use IsAllContentSubscribed")]
	public static bool HasAllContentSubscribed(string[] dlcIds)
	{
		return IsAllContentSubscribed(dlcIds);
	}

	[Obsolete("Use IsAnyContentSubscribed")]
	public static bool HasAnyContentSubscribed(string[] dlcIds)
	{
		return IsAnyContentSubscribed(dlcIds);
	}

	[Obsolete("This should no longer be used.")]
	public static string GetHighestActiveDlcId()
	{
		for (int num = RELEASE_ORDER.Count - 1; num >= 0; num--)
		{
			string text = RELEASE_ORDER[num];
			if (CheckPlatformSubscription(text) && IsContentSettingEnabled(text))
			{
				return text;
			}
		}
		return "";
	}
}
