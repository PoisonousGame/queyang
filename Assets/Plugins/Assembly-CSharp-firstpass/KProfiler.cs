using System.Collections.Concurrent;
using System.Diagnostics;
using Klei;
using Unity.Profiling;

public static class KProfiler
{
	private static ProfilerRecorder gcAllocRecorder;

	private static ConcurrentDictionary<string, ulong> known_strings = new ConcurrentDictionary<string, ulong>();

	private static ulong identify_string(string str)
	{
		if (known_strings.TryGetValue(str, out var value))
		{
			return value;
		}
		ulong num = KProfilerPlugin.kprofile_record_string(str);
		known_strings[str] = num;
		return num;
	}

	public static void InitProfileRecorders()
	{
	}

	private static long getGCAllocCount()
	{
		return -1L;
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void StartProfiling()
	{
		KProfilerPlugin.kprofiler_start_profiling();
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void StopProfiling()
	{
		KProfilerPlugin.kprofiler_stop_profiling(1);
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void BeginSection(string name, string group = "")
	{
		if (KProfilerPlugin.Initialized)
		{
			identify_string(name);
			identify_string(group);
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void BeginSection(ulong u_name, ulong u_group)
	{
		if (KProfilerPlugin.Initialized)
		{
			KProfilerPlugin.kprofiler_begin_section(u_name, u_group, getGCAllocCount());
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void BeginSection(ulong u_name, string group)
	{
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void BeginSection(string name, ulong u_group)
	{
	}

	[Conditional("KPROFILER_DETAILED")]
	public static void BeginDetailedSection(ulong name, ulong group)
	{
	}

	[Conditional("KPROFILER_DETAILED")]
	public static void BeginDetailedSection(string name, ulong group)
	{
	}

	[Conditional("KPROFILER_DETAILED")]
	public static void BeginDetailedSection(ulong name, string group)
	{
	}

	[Conditional("KPROFILER_DETAILED")]
	public static void BeginDetailedSection(string name, string group)
	{
	}

	[Conditional("KPROFILER_DETAILED")]
	public static void BeginDetailedSection(string name)
	{
	}

	[Conditional("KPROFILER_DETAILED")]
	public static void EndDetailedSection()
	{
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void BeginFrameSection()
	{
		if (KProfilerPlugin.Initialized)
		{
			ulong name = identify_string("Frame");
			ulong category = identify_string("");
			long gcAllocCount = -1L;
			KProfilerPlugin.kprofiler_begin_section(name, category, gcAllocCount);
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void BeginSection(string name, int v)
	{
		_ = KProfilerPlugin.Initialized;
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void EndSection()
	{
		if (KProfilerPlugin.Initialized)
		{
			KProfilerPlugin.kprofiler_end_section(getGCAllocCount());
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void EndFrameSection()
	{
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void EndSection(string name, int v = 0)
	{
		_ = KProfilerPlugin.Initialized;
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void Ping(string name, string group, double value)
	{
		if (KProfilerPlugin.Initialized)
		{
			ulong name2 = identify_string(name);
			ulong category = identify_string(group);
			KProfilerPlugin.kprofiler_ping(name2, category, value);
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void Counter(string name, double value)
	{
		if (KProfilerPlugin.Initialized)
		{
			KProfilerPlugin.kprofiler_counter(identify_string(name), value);
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void FlushData()
	{
		if (KProfilerPlugin.Initialized)
		{
			KProfilerPlugin.kprofiler_flush_data_sender();
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void Shutdown()
	{
		if (KProfilerPlugin.Initialized)
		{
			KProfilerPlugin.kprofiler_unload_plugin();
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void StreamToFile(string path)
	{
		if (KProfilerPlugin.Initialized)
		{
			KProfilerPlugin.kprofiler_start_file_data_sender(path);
		}
	}

	[Conditional("ENABLE_KPROFILER")]
	public static void IdentifyThread(string name, string group)
	{
		if (KProfilerPlugin.Initialized)
		{
			ulong thread_id = KProfilerPlugin.kprofiler_get_thread_uid();
			ulong name2 = identify_string(name);
			ulong category = identify_string(group);
			KProfilerPlugin.kprofiler_set_thread_info(thread_id, name2, category);
		}
	}
}
