using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using Klei;
using Newtonsoft.Json;
using UnityEngine;

public class KleiItems : ThreadedHttps<KleiItems>
{
	public struct ItemData
	{
		public string Id;

		public ulong ItemId;

		public bool IsOpened;
	}

	public struct Result
	{
		public bool Success;
	}

	public delegate void ResponseCallback(Result r);

	public delegate void InventoryRefreshCallback();

	private struct Item
	{
		public string ItemType;

		public ulong ItemId;

		public bool IsOpened;
	}

	private struct Inventory
	{
		public List<Item> AllItems;

		public Dictionary<string, List<Item>> ItemsByType;

		public ulong Filament;

		public Dictionary<string, Pair<ulong, ulong>> BarterPrices;
	}

	private struct Request
	{
		public enum RequestType
		{
			GetAllItems = 0,
			SetItemOpened = 1,
			OpenMysteryBox = 2,
			Tick = 3,
			GetPricingInfo = 4,
			BarterLoseItem = 5,
			BarterGainItem = 6
		}

		public RequestType Type;

		public object Data;

		public ResponseCallback Cb;
	}

	private struct InventoryReply
	{
		public struct Item
		{
			public ulong ItemID;

			public string ItemType;

			public int Context;
		}

		public bool Error;

		public string ErrorCode;

		public Item[] Items;

		public Dictionary<string, ulong> CurrencyMap;
	}

	private struct SetItemOpenedReply
	{
		public bool Error;

		public string ErrorCode;
	}

	private struct OpenMysteryBoxReply
	{
		public struct Item
		{
			public ulong ItemID;

			public string ItemType;

			public int Context;
		}

		public bool Error;

		public string ErrorCode;

		public Item[] Items;
	}

	private struct TickReply
	{
		public bool Error;

		public string ErrorCode;

		public bool GiftReceived;
	}

	private struct GetPricingInfoReply
	{
		public struct BarterDef
		{
			public string Currency;

			public ulong Buy;

			public ulong Sell;
		}

		public bool Error;

		public string ErrorCode;

		public Dictionary<string, BarterDef> BarterDefs;
	}

	private struct BarterGainItemReply
	{
		public bool Error;

		public string ErrorCode;

		public ulong ItemID;

		public string ItemType;

		public ulong NewCurrency;

		public string CurrencyName;
	}

	private struct BarterLoseItemReply
	{
		public bool Error;

		public string ErrorCode;

		public ulong NewCurrency;

		public string CurrencyName;
	}

	private struct InventoryCache
	{
		public SortedDictionary<ulong, Item> items;

		public uint checksum;
	}

	private static class ItemLogger
	{
		[Conditional("UNITY_EDITOR")]
		public static void LogInfo(string header, string payload)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void LogRequest(Request.RequestType service, string payload)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void LogResponse(Request.RequestType service, string response)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void LogError(Request.RequestType service, string errorCode)
		{
		}
	}

	private static Inventory InventoryData;

	private List<Request> Requests = new List<Request>();

	private bool RequestStarted;

	private bool RequestCompleted;

	private Request ActiveRequest;

	private string Response;

	private bool WaitForReAuthentication;

	private const float SECONDS_PER_TICK = 360f;

	private float TimeToNextTick;

	private List<InventoryRefreshCallback> InventoryRefreshCbs = new List<InventoryRefreshCallback>();

	public static IEnumerable<ItemData> IterateInventory(Dictionary<string, string> item_to_permit, HashSet<string> boxes)
	{
		if (InventoryData.AllItems == null)
		{
			yield break;
		}
		int actual_item_count = 0;
		ItemData[] items = new ItemData[InventoryData.AllItems.Count];
		foreach (Item allItem in InventoryData.AllItems)
		{
			if (item_to_permit.TryGetValue(allItem.ItemType, out var value))
			{
				items[actual_item_count].Id = value;
				items[actual_item_count].ItemId = allItem.ItemId;
				items[actual_item_count].IsOpened = allItem.IsOpened;
				int num = actual_item_count + 1;
				actual_item_count = num;
			}
			else if (boxes.Contains(allItem.ItemType))
			{
				items[actual_item_count].Id = allItem.ItemType;
				items[actual_item_count].ItemId = allItem.ItemId;
				items[actual_item_count].IsOpened = allItem.IsOpened;
				int num = actual_item_count + 1;
				actual_item_count = num;
			}
		}
		int i = 0;
		while (i < actual_item_count)
		{
			yield return items[i];
			int num = i + 1;
			i = num;
		}
	}

	public static bool HasUnopenedItem(Dictionary<string, string> item_to_permit, HashSet<string> boxes)
	{
		if (InventoryData.AllItems != null)
		{
			foreach (Item allItem in InventoryData.AllItems)
			{
				if ((item_to_permit.ContainsKey(allItem.ItemType) || boxes.Contains(allItem.ItemType)) && !allItem.IsOpened)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasItem(string itemType)
	{
		if (InventoryData.ItemsByType == null)
		{
			return false;
		}
		if (InventoryData.ItemsByType.TryGetValue(itemType, out var value))
		{
			if (value != null)
			{
				return value.Count((Item x) => x.IsOpened) > 0;
			}
			return false;
		}
		return false;
	}

	public static ulong GetItemInstanceID(string itemType)
	{
		if (InventoryData.ItemsByType == null)
		{
			Debug.LogError("Tried to get item from null inventory");
			return 0uL;
		}
		if (InventoryData.ItemsByType.TryGetValue(itemType, out var value))
		{
			return value[0].ItemId;
		}
		Debug.LogError("No instance of requested itemType found in inventory: " + itemType);
		return 0uL;
	}

	public static int GetOwnedItemCount(string itemType)
	{
		if (InventoryData.ItemsByType == null)
		{
			return 0;
		}
		if (InventoryData.ItemsByType.TryGetValue(itemType, out var value))
		{
			return value?.Count((Item x) => x.IsOpened) ?? 0;
		}
		return 0;
	}

	public static ulong GetFilamentAmount()
	{
		return InventoryData.Filament;
	}

	public static bool TryGetBarterPrice(string itemType, out ulong buyPrice, out ulong sellPrice)
	{
		buyPrice = (sellPrice = 0uL);
		if (InventoryData.BarterPrices == null || InventoryData.BarterPrices.Count() == 0)
		{
			return false;
		}
		if (InventoryData.BarterPrices.TryGetValue(itemType, out var value))
		{
			buyPrice = value.first;
			sellPrice = value.second;
			return true;
		}
		return false;
	}

	public static float SecondsToNextTick()
	{
		return ThreadedHttps<KleiItems>.Instance.TimeToNextTick;
	}

	public static void AddRequestInventoryRefresh(ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.GetAllItems, null, cb);
	}

	public static void AddRequestItemOpened(ulong itemId, ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.SetItemOpened, itemId, cb);
	}

	public static void AddRequestMysteryBoxOpened(ulong itemId, ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.OpenMysteryBox, itemId, cb);
	}

	public static void AddRequestTick(ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.Tick, null, cb);
	}

	public static void AddInventoryRefreshCallback(InventoryRefreshCallback cb)
	{
		ThreadedHttps<KleiItems>.Instance.InventoryRefreshCbs.Add(cb);
	}

	public static void RemoveInventoryRefreshCallback(InventoryRefreshCallback cb)
	{
		ThreadedHttps<KleiItems>.Instance.InventoryRefreshCbs.Remove(cb);
	}

	public static void AddRequestGetPricingInfo(ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.GetPricingInfo, null, cb);
	}

	public static void AddRequestBarterGainItem(string itemType, ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.BarterGainItem, itemType, cb);
	}

	public static void AddRequestBarterLoseItem(ulong itemId, ResponseCallback cb = null)
	{
		ThreadedHttps<KleiItems>.Instance.AddRequest(Request.RequestType.BarterLoseItem, itemId, cb);
	}

	public void Update()
	{
		if (RequestCompleted)
		{
			Request activeRequest = ActiveRequest;
			if (!string.IsNullOrEmpty(Response))
			{
				if (activeRequest.Type == Request.RequestType.GetAllItems)
				{
					OnInventoryRecieved(Response);
				}
				else if (activeRequest.Type == Request.RequestType.SetItemOpened)
				{
					OnItemOpenedReply(Response);
				}
				else if (activeRequest.Type == Request.RequestType.OpenMysteryBox)
				{
					OnOpenMysteryBoxReply(Response);
				}
				else if (activeRequest.Type == Request.RequestType.Tick)
				{
					OnTickReply(Response);
				}
				else if (activeRequest.Type == Request.RequestType.GetPricingInfo)
				{
					OnGetPricingInfoReply(Response);
				}
				else if (activeRequest.Type == Request.RequestType.BarterGainItem)
				{
					OnBarterGainItemReply(Response);
				}
				else if (activeRequest.Type == Request.RequestType.BarterLoseItem)
				{
					OnBarterLoseItemReply(Response);
				}
			}
			else
			{
				HandleError(activeRequest, "NULL");
			}
			RequestStarted = false;
			RequestCompleted = false;
			ActiveRequest = default;
			Response = null;
		}
		if (WaitForReAuthentication)
		{
			return;
		}
		if (!RequestStarted && Requests.Count > 0)
		{
			Request activeRequest2 = Requests[0];
			Requests.RemoveAt(0);
			bool flag = false;
			if (activeRequest2.Type == Request.RequestType.GetAllItems)
			{
				flag = RetrieveInventory();
			}
			else if (activeRequest2.Type == Request.RequestType.SetItemOpened)
			{
				flag = RequestItemOpened((ulong)activeRequest2.Data, activeRequest2.Cb);
			}
			else if (activeRequest2.Type == Request.RequestType.OpenMysteryBox)
			{
				flag = RequestOpenMysteryBox((ulong)activeRequest2.Data);
			}
			else if (activeRequest2.Type == Request.RequestType.Tick)
			{
				flag = RequestTick();
			}
			else if (activeRequest2.Type == Request.RequestType.GetPricingInfo)
			{
				flag = RequestGetPricingInfo();
			}
			else if (activeRequest2.Type == Request.RequestType.BarterGainItem)
			{
				flag = RequestBarterGainItem((string)activeRequest2.Data);
			}
			else if (activeRequest2.Type == Request.RequestType.BarterLoseItem)
			{
				flag = RequestBarterLoseItem((ulong)activeRequest2.Data);
			}
			if (flag)
			{
				RequestStarted = true;
				ActiveRequest = activeRequest2;
			}
		}
		TimeToNextTick -= Time.unscaledDeltaTime;
		if (TimeToNextTick <= 0f)
		{
			AddRequestTick();
			TimeToNextTick += 360f;
		}
	}

	public KleiItems()
	{
		serviceName = "KleiItems";
		TimeToNextTick = 360f;
		InventoryData.AllItems = new List<Item>();
		InventoryData.ItemsByType = new Dictionary<string, List<Item>>();
		InventoryData.Filament = 0uL;
		InventoryData.BarterPrices = new Dictionary<string, Pair<ulong, ulong>>();
		RetryCount = 0;
	}

	private void AddRequest(Request.RequestType type, object data, ResponseCallback cb)
	{
		Request item = default;
		item.Type = type;
		item.Data = data;
		item.Cb = cb;
		Requests.Add(item);
	}

	private void StartHttpsRequest(string url)
	{
		LIVE_ENDPOINT = url;
		quitOnError = false;
		Start();
	}

	private void EndHttpsRequest()
	{
		End();
	}

	protected override void OnReplyRecieved(HttpResponseMessage response)
	{
		string response2 = "";
		if (response != null)
		{
			response2 = response.Content.ReadAsStringAsync().Result;
		}
		Response = response2;
		RequestCompleted = true;
		EndHttpsRequest();
	}

	private void HandleSuccess(Request req)
	{
		if (req.Cb != null)
		{
			Result r = default;
			r.Success = true;
			req.Cb(r);
		}
	}

	private void HandleError(Request req, string errorCode)
	{
		if (errorCode == "E_EXPIRED_TOKEN" || errorCode == "E_INVALID_TOKEN")
		{
			WaitForReAuthentication = true;
			AddRequest(req.Type, req.Data, req.Cb);
			ThreadedHttps<KleiAccount>.Instance.AuthenticateUser(OnAuthenticateComplete, force: true);
		}
		else if (req.Cb != null)
		{
			Result r = default;
			r.Success = false;
			req.Cb(r);
		}
	}

	private void OnAuthenticateComplete()
	{
		WaitForReAuthentication = false;
	}

	private bool RetrieveInventory()
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "clientitems/ONI/GetAllItems");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object> { { "ClientToken", kleiToken } });
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnInventoryRecieved(string response)
	{
		InventoryReply inventoryReply = JsonConvert.DeserializeObject<InventoryReply>(response);
		if (!inventoryReply.Error)
		{
			InventoryData.AllItems.Clear();
			InventoryData.ItemsByType.Clear();
			if (inventoryReply.Items != null)
			{
				Item item2 = default;
				for (int i = 0; i < inventoryReply.Items.Length; i++)
				{
					InventoryReply.Item item = inventoryReply.Items[i];
					item2.ItemId = item.ItemID;
					item2.ItemType = item.ItemType;
					item2.IsOpened = item.Context != 3 && item.Context != 4;
					InventoryData.AllItems.Add(item2);
					if (InventoryData.ItemsByType.TryGetValue(item2.ItemType, out var value))
					{
						value.Add(item2);
						continue;
					}
					InventoryData.ItemsByType[item2.ItemType] = new List<Item> { item2 };
				}
			}
			if (inventoryReply.CurrencyMap != null)
			{
				inventoryReply.CurrencyMap.TryGetValue("FILAMENT", out InventoryData.Filament);
			}
			SaveInventoryCache();
			foreach (InventoryRefreshCallback inventoryRefreshCb in InventoryRefreshCbs)
			{
				inventoryRefreshCb();
			}
			HandleSuccess(ActiveRequest);
		}
		else
		{
			HandleError(ActiveRequest, inventoryReply.ErrorCode);
		}
	}

	private bool RequestItemOpened(ulong itemId, ResponseCallback cb)
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "clientitems/ONI/SetItemOpened");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			{ "ClientToken", kleiToken },
			{ "ItemID", itemId }
		});
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnItemOpenedReply(string response)
	{
		SetItemOpenedReply setItemOpenedReply = JsonConvert.DeserializeObject<SetItemOpenedReply>(response);
		if (!setItemOpenedReply.Error)
		{
			AddRequestInventoryRefresh(ActiveRequest.Cb);
		}
		else
		{
			HandleError(ActiveRequest, setItemOpenedReply.ErrorCode);
		}
	}

	private bool RequestOpenMysteryBox(ulong itemId)
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "clientitems/ONI/OpenMysteryBox");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			{ "ClientToken", kleiToken },
			{ "ItemID", itemId }
		});
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnOpenMysteryBoxReply(string response)
	{
		OpenMysteryBoxReply openMysteryBoxReply = JsonConvert.DeserializeObject<OpenMysteryBoxReply>(response);
		if (!openMysteryBoxReply.Error)
		{
			AddRequestInventoryRefresh(ActiveRequest.Cb);
		}
		else
		{
			HandleError(ActiveRequest, openMysteryBoxReply.ErrorCode);
		}
	}

	private bool RequestTick()
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "clientitems/ONI/Tick");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object> { { "Token", kleiToken } });
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnTickReply(string response)
	{
		TickReply tickReply = JsonConvert.DeserializeObject<TickReply>(response);
		if (!tickReply.Error)
		{
			if (tickReply.GiftReceived)
			{
				AddRequestInventoryRefresh(ActiveRequest.Cb);
			}
			else
			{
				HandleSuccess(ActiveRequest);
			}
		}
		else
		{
			HandleError(ActiveRequest, tickReply.ErrorCode);
		}
	}

	private bool RequestGetPricingInfo()
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "iap/ONI/GetPricingInfo");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			{ "ClientToken", kleiToken },
			{ "PricingHash", 0 }
		});
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnGetPricingInfoReply(string response)
	{
		GetPricingInfoReply getPricingInfoReply = JsonConvert.DeserializeObject<GetPricingInfoReply>(response);
		if (!getPricingInfoReply.Error)
		{
			InventoryData.BarterPrices.Clear();
			{
				foreach (KeyValuePair<string, GetPricingInfoReply.BarterDef> barterDef in getPricingInfoReply.BarterDefs)
				{
					string key = barterDef.Key;
					GetPricingInfoReply.BarterDef value = barterDef.Value;
					if (value.Currency == "FILAMENT")
					{
						InventoryData.BarterPrices[key] = new Pair<ulong, ulong>(value.Buy, value.Sell);
					}
				}
				return;
			}
		}
		HandleError(ActiveRequest, getPricingInfoReply.ErrorCode);
	}

	private bool RequestBarterGainItem(string item_type)
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		ulong first = InventoryData.BarterPrices[item_type].first;
		if (first > InventoryData.Filament)
		{
			return false;
		}
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "iap/ONI/BarterGainItem");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			{ "ClientToken", kleiToken },
			{ "ItemType", item_type },
			{ "ExpectedPrice", first },
			{ "ExpectedBalance", InventoryData.Filament },
			{ "CurrencyName", "FILAMENT" },
			{
				"TransID",
				Random.Range(1, int.MaxValue).ToString()
			}
		});
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnBarterGainItemReply(string response)
	{
		BarterGainItemReply barterGainItemReply = JsonConvert.DeserializeObject<BarterGainItemReply>(response);
		if (!barterGainItemReply.Error)
		{
			if (ActiveRequest.Cb != null)
			{
				Result r = default;
				r.Success = true;
				ActiveRequest.Cb(r);
			}
			AddRequestInventoryRefresh();
		}
		else
		{
			HandleError(ActiveRequest, barterGainItemReply.ErrorCode);
		}
	}

	private bool RequestBarterLoseItem(ulong item_id)
	{
		string kleiToken = KleiAccount.KleiToken;
		if (string.IsNullOrEmpty(kleiToken))
		{
			return false;
		}
		string text = null;
		foreach (Item allItem in InventoryData.AllItems)
		{
			if (allItem.ItemId == item_id)
			{
				text = allItem.ItemType;
			}
		}
		if (text == null)
		{
			return false;
		}
		if (!InventoryData.BarterPrices.ContainsKey(text))
		{
			return false;
		}
		ulong second = InventoryData.BarterPrices[text].second;
		StartHttpsRequest(KleiItemsConfig.SERVER_URL + "iap/ONI/BarterLoseItem");
		string s = JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			{ "ClientToken", kleiToken },
			{ "ItemID", item_id },
			{ "ExpectedPrice", second },
			{ "ExpectedBalance", InventoryData.Filament },
			{ "CurrencyName", "FILAMENT" },
			{
				"TransID",
				Random.Range(1, int.MaxValue).ToString()
			}
		});
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		PutPacket(bytes);
		return true;
	}

	private void OnBarterLoseItemReply(string response)
	{
		BarterLoseItemReply barterLoseItemReply = JsonConvert.DeserializeObject<BarterLoseItemReply>(response);
		if (!barterLoseItemReply.Error)
		{
			if (ActiveRequest.Cb != null)
			{
				Result r = default;
				r.Success = true;
				ActiveRequest.Cb(r);
			}
			AddRequestInventoryRefresh();
		}
		else
		{
			HandleError(ActiveRequest, barterLoseItemReply.ErrorCode);
		}
	}

	private static uint hash(string s, uint seed = 0u)
	{
		uint num = seed;
		for (int i = 0; i < s.Length; i++)
		{
			num = s[i] + (num << 6) + (num << 16) - num;
		}
		return num;
	}

	private string GetCachePath(string userId)
	{
		if (!Directory.Exists(Util.RootFolder()))
		{
			Directory.CreateDirectory(Util.RootFolder());
		}
		string text = Path.Combine(Util.RootFolder(), Util.GetKleiItemUserDataFolderName());
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, userId + ".json");
	}

	private void SaveInventoryCache()
	{
		if (!DistributionPlatform.Initialized)
		{
			return;
		}
		string text = DistributionPlatform.Inst.LocalUser.Id.ToString();
		InventoryCache inventoryCache = default;
		inventoryCache.items = new SortedDictionary<ulong, Item>();
		foreach (Item allItem in InventoryData.AllItems)
		{
			if (allItem.IsOpened)
			{
				inventoryCache.items[allItem.ItemId] = allItem;
			}
		}
		inventoryCache.checksum = hash(text);
		foreach (KeyValuePair<ulong, Item> item in inventoryCache.items)
		{
			Item value = item.Value;
			inventoryCache.checksum = hash(value.ItemId.ToString(), inventoryCache.checksum);
			inventoryCache.checksum = hash(value.ItemType, inventoryCache.checksum);
			inventoryCache.checksum = hash(value.IsOpened.ToString(), inventoryCache.checksum);
		}
		string file_path = GetCachePath(text);
		string data = JsonConvert.SerializeObject(inventoryCache);
		FileUtil.DoIODialog(() =>
		{
			using FileStream fileStream = File.Open(file_path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
			byte[] bytes = new ASCIIEncoding().GetBytes(data);
			fileStream.Write(bytes, 0, bytes.Length);
		}, file_path);
	}

	public void LoadInventoryCache()
	{
		if (!DistributionPlatform.Inst.Initialized)
		{
			return;
		}
		string userId = DistributionPlatform.Inst.LocalUser.Id.ToString();
		string file_path = GetCachePath(userId);
		if (!File.Exists(file_path))
		{
			return;
		}
		FileUtil.DoIODialog(() =>
		{
			InventoryData.AllItems.Clear();
			InventoryData.ItemsByType.Clear();
			InventoryData.Filament = 0uL;
			string value = File.ReadAllText(file_path);
			InventoryCache inventoryCache;
			try
			{
				inventoryCache = JsonConvert.DeserializeObject<InventoryCache>(value);
			}
			catch (JsonSerializationException)
			{
				return;
			}
			uint num = hash(userId);
			foreach (KeyValuePair<ulong, Item> item in inventoryCache.items)
			{
				Item value2 = item.Value;
				num = hash(value2.ItemId.ToString(), num);
				num = hash(value2.ItemType, num);
				num = hash(value2.IsOpened.ToString(), num);
			}
			if (num != inventoryCache.checksum)
			{
				inventoryCache.items.Clear();
			}
			foreach (KeyValuePair<ulong, Item> item2 in inventoryCache.items)
			{
				Item value3 = item2.Value;
				InventoryData.AllItems.Add(value3);
				if (InventoryData.ItemsByType.TryGetValue(value3.ItemType, out var value4))
				{
					value4.Add(value3);
				}
				else
				{
					InventoryData.ItemsByType[value3.ItemType] = new List<Item> { value3 };
				}
			}
		}, file_path);
	}
}
