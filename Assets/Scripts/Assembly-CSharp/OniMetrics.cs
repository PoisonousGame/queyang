using System.Collections.Generic;
using UnityEngine;

public class OniMetrics : MonoBehaviour
{
	public enum Event : short
	{
		NewSave = 0,
		EndOfCycle = 1,
		NumEvents = 2
	}

	private static List<Dictionary<string, object>> Metrics;

	private static void EnsureMetrics()
	{
		if (Metrics == null)
		{
			Metrics = new List<Dictionary<string, object>>(2);
			for (int i = 0; i < 2; i++)
			{
				Metrics.Add(null);
			}
		}
	}

	public static void LogEvent(Event eventType, string key, object data)
	{
		EnsureMetrics();
		if (Metrics[(int)eventType] == null)
		{
			Metrics[(int)eventType] = new Dictionary<string, object>();
		}
		Metrics[(int)eventType][key] = data;
	}

	public static void SendEvent(Event eventType, string eventName)
	{
		if (Metrics[(int)eventType] != null && Metrics[(int)eventType].Count != 0)
		{
			ThreadedHttps<KleiMetrics>.Instance.SendEvent(Metrics[(int)eventType], eventName);
			Metrics[(int)eventType].Clear();
		}
	}

	public static void SendEventImmediate(string eventName, Dictionary<string, object> data = null)
	{
		if (ThreadedHttps<KleiMetrics>.Instance != null && ThreadedHttps<KleiMetrics>.Instance.enabled)
		{
			ThreadedHttps<KleiMetrics>.Instance.SendEvent(data, eventName);
		}
	}
}
