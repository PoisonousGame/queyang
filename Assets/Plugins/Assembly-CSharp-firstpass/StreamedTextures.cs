using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class StreamedTextures
{
	private struct LoadedBundle
	{
		public string Name;

		public AssetBundle AssetBundle;
	}

	private struct LoadRequest
	{
		public string BundleName;

		public AssetBundleCreateRequest Request;
	}

	private static string[] VanillaBundles = new string[1] { "hires_base_bundle" };

	private static Dictionary<string, string[]> DlcHiResBundles = new Dictionary<string, string[]>
	{
		{
			"EXPANSION1_ID",
			new string[1] { "hires_expansion1_bundle" }
		},
		{
			"DLC2_ID",
			new string[1] { "hires_dlc2_bundle" }
		},
		{
			"DLC3_ID",
			new string[1] { "hires_dlc3_bundle" }
		},
		{
			"DLC4_ID",
			new string[1] { "hires_dlc4_bundle" }
		},
		{
			"COSMETIC1_ID",
			new string[1] { "hires_cosmetic1_bundle" }
		},
		{
			"DLC5_ID",
			new string[1] { "hires_dlc5_bundle" }
		}
	};

	private static bool ShouldBeLoaded = false;

	private static Dictionary<string, Texture2D> TexLookup = new Dictionary<string, Texture2D>();

	private static List<LoadedBundle> LoadedBundles = new List<LoadedBundle>();

	private static List<LoadRequest> ActiveRequests = new List<LoadRequest>();

	public static Texture2D GetTexture(string tex_name)
	{
		TexLookup.TryGetValue(tex_name, out var value);
		return value;
	}

	public static void SetBundlesLoaded(bool load)
	{
		ShouldBeLoaded = load;
	}

	public static bool AreBundlesLoaded()
	{
		return ShouldBeLoaded;
	}

	public static void UpdateRequests()
	{
		for (int i = 0; i < ActiveRequests.Count; i++)
		{
			LoadRequest loadRequest = ActiveRequests[i];
			AssetBundleCreateRequest request = loadRequest.Request;
			if (request.isDone)
			{
				string bundleName = loadRequest.BundleName;
				AssetBundle assetBundle = request.assetBundle;
				Debug.Assert(assetBundle != null, "Failed to load bundle: " + bundleName);
				TextureBundle component = assetBundle.LoadAsset<GameObject>(bundleName).GetComponent<TextureBundle>();
				Debug.Assert(component != null, "Bundle format mismatch");
				Texture2D[] hiResTextures = component.HiResTextures;
				foreach (Texture2D texture2D in hiResTextures)
				{
					string key = texture2D.name.Replace("_hires_", "_");
					DebugUtil.DevAssert(!TexLookup.ContainsKey(key), "Texture already loaded!");
					TexLookup[key] = texture2D;
				}
				LoadedBundle item = new LoadedBundle
				{
					Name = bundleName,
					AssetBundle = assetBundle
				};
				LoadedBundles.Add(item);
				ActiveRequests.RemoveAt(i);
				i--;
			}
		}
		if (ShouldBeLoaded && ActiveRequests.Count == 0 && LoadedBundles.Count == 0)
		{
			for (int k = 0; k < VanillaBundles.Length; k++)
			{
				string text = VanillaBundles[k];
				string path = Path.Combine(Application.streamingAssetsPath, text);
				LoadRequest item2 = new LoadRequest
				{
					BundleName = text,
					Request = AssetBundle.LoadFromFileAsync(path)
				};
				ActiveRequests.Add(item2);
			}
			foreach (KeyValuePair<string, string[]> dlcHiResBundle in DlcHiResBundles)
			{
				if (DlcManager.IsContentSubscribed(dlcHiResBundle.Key))
				{
					for (int l = 0; l < dlcHiResBundle.Value.Length; l++)
					{
						string text2 = dlcHiResBundle.Value[l];
						string path2 = Path.Combine(Application.streamingAssetsPath, text2);
						LoadRequest item3 = new LoadRequest
						{
							BundleName = text2,
							Request = AssetBundle.LoadFromFileAsync(path2)
						};
						ActiveRequests.Add(item3);
					}
				}
			}
		}
		if (!ShouldBeLoaded && LoadedBundles.Count > 0)
		{
			while (LoadedBundles.Count > 0)
			{
				LoadedBundles[0].AssetBundle.Unload(unloadAllLoadedObjects: true);
				LoadedBundles.RemoveAt(0);
			}
			TexLookup.Clear();
		}
	}
}
