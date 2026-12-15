using System.Diagnostics;
using UnityEngine;

public class WorldGenProfiler : ProfilerBase
{
	private static WorldGenProfiler instance;

	public static WorldGenProfiler Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new WorldGenProfiler("worldgen_stats_");
				if (!Stopwatch.IsHighResolution)
				{
					long frequency = Stopwatch.Frequency;
					UnityEngine.Debug.LogWarning("Low resolution timer! [" + frequency + "] ticks per second");
				}
			}
			return instance;
		}
	}

	private WorldGenProfiler(string file_prefix)
		: base(file_prefix)
	{
	}

	private static void ProfilerSection(string region_name, string file = "unknown", uint line = 0u)
	{
		Instance.Push(region_name, file, line);
	}

	private static void EndProfilerSection()
	{
		Instance.Pop();
	}

	[Conditional("ENABLE_WORLDGEN_STATS")]
	public static void AddEvent(string event_name, string file = "unknown", uint line = 0u)
	{
		if (Instance.IsRecording() && Instance.proFile != null)
		{
			Instance.ManifestThreadInfo().WriteLine("GAME", event_name, Instance.sw, "I", "},");
		}
	}

	[Conditional("ENABLE_WORLDGEN_STATS")]
	public static void BeginSample(string region_name)
	{
		Instance.Push(region_name, "unknown", 0u);
	}

	[Conditional("ENABLE_WORLDGEN_STATS")]
	public static void EndSample()
	{
		Instance.Pop();
	}
}
