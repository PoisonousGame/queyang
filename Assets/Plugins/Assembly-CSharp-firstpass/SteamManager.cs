using System;
using System.Collections.Generic;
using System.Text;
using Steamworks;
using UnityEngine;

[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
	public const uint STEAM_APPLICATION_ID = 457140u;

	public const uint STEAM_EXPANSION1_APPLICATION_ID = 1452490u;

	public const uint STEAM_DLC2_APPLICATION_ID = 2952300u;

	public const uint STEAM_DLC3_APPLICATION_ID = 3302470u;

	public const uint STEAM_DLC4_APPLICATION_ID = 3655420u;

	public const uint STEAM_COSMETIC1_ID_APPLICATION_ID = 4157740u;

	public const uint STEAM_DLC5_APPLICATION_ID = 4310080u;

	public static List<AppId_t> ONI_STEAM_APP_IDS = new List<AppId_t>
	{
		new AppId_t(457140u),
		new AppId_t(1452490u),
		new AppId_t(2952300u),
		new AppId_t(3302470u),
		new AppId_t(3655420u),
		new AppId_t(4310080u),
		new AppId_t(4157740u)
	};

	private static SteamManager s_instance;

	private bool m_bInitialized;

	private SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;

	private static SteamManager Instance
	{
		get
		{
			if (s_instance == null)
			{
				Debug.LogFormat("Creating SteamManager.");
				return new GameObject("SteamManager").AddComponent<SteamManager>();
			}
			return s_instance;
		}
	}

	public static bool Initialized => Instance.m_bInitialized;

	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
		Debug.LogWarning(pchDebugText);
	}

	private void Awake()
	{
		if (s_instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		s_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}
		if (!DllCheck.Test())
		{
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(new AppId_t(457140u)))
			{
				App.Quit();
				return;
			}
		}
		catch (DllNotFoundException ex)
		{
			Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + ex, this);
			App.QuitCode(2);
			return;
		}
		m_bInitialized = SteamAPI.Init();
		if (!m_bInitialized)
		{
			Debug.LogWarning("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			App.QuitCode(2);
		}
	}

	private void OnEnable()
	{
		if (s_instance == null)
		{
			s_instance = this;
		}
		if (m_bInitialized)
		{
			if (m_SteamAPIWarningMessageHook == null)
			{
				m_SteamAPIWarningMessageHook = SteamAPIDebugTextHook;
				SteamClient.SetWarningMessageHook(m_SteamAPIWarningMessageHook);
			}
			if (SteamUtils.IsSteamChinaLauncher())
			{
				SteamUtils.InitFilterText();
			}
		}
	}

	private void OnDestroy()
	{
		if (!(s_instance != this))
		{
			s_instance = null;
			if (m_bInitialized)
			{
				SteamAPI.Shutdown();
			}
		}
	}

	private void Update()
	{
		if (m_bInitialized)
		{
			SteamAPI.RunCallbacks();
		}
	}
}
