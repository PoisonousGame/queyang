using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public static class SuperluminalPerf
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct EventMarker : IDisposable
	{
		public void Dispose()
		{
			EndEvent();
		}
	}

	public readonly struct ProfilerColor : IEquatable<ProfilerColor>
	{
		public static readonly ProfilerColor Default = new ProfilerColor(uint.MaxValue);

		public readonly uint Value;

		public ProfilerColor(byte r, byte g, byte b)
		{
			Value = (uint)((r << 24) | (g << 16) | (b << 8) | 0xFF);
		}

		public ProfilerColor(uint value)
		{
			Value = value;
		}

		public bool Equals(ProfilerColor other)
		{
			return Value == other.Value;
		}

		public override bool Equals(object obj)
		{
			if (obj is ProfilerColor other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)Value;
		}

		public static bool operator ==(ProfilerColor left, ProfilerColor right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(ProfilerColor left, ProfilerColor right)
		{
			return !left.Equals(right);
		}

		public override string ToString()
		{
			return $"#{Value:X8}";
		}
	}

	private struct PerformanceAPI_SuppressTailCallOptimization
	{
		public long Value1;

		public long Value2;

		public long Value3;
	}

	private struct PerformanceAPI_Functions
	{
		public unsafe void* SetCurrentThreadName;

		public unsafe void* SetCurrentThreadNameN;

		public unsafe void* BeginEvent;

		public unsafe void* BeginEventN;

		public unsafe void* BeginEventWide;

		public unsafe void* BeginEventWideN;

		public unsafe void* EndEvent;

		public unsafe void* RegisterFiber;

		public unsafe void* UnregisterFiber;

		public unsafe void* BeginFiberSwitch;

		public unsafe void* EndFiberSwitch;
	}

	private static class NativeLibrary
	{
		public static bool TryLoad(string path, out IntPtr handle)
		{
			handle = LoadLibrary(path);
			return handle != IntPtr.Zero;
		}

		public static bool TryGetExport(IntPtr handle, string name, out IntPtr entryPtr)
		{
			entryPtr = GetProcAddress(handle, name);
			return entryPtr != IntPtr.Zero;
		}

		[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr LoadLibrary(string libraryName);

		[DllImport("kernel32", CharSet = CharSet.Ansi, SetLastError = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);
	}

	private unsafe static delegate* unmanaged[Cdecl]<byte*, ushort, void> _nativeSetCurrentThreadName;

	private unsafe static delegate* unmanaged[Cdecl]<byte*, ushort, byte*, ushort, uint, void> _nativeBeginEvent;

	private unsafe static delegate* unmanaged[Cdecl]<char*, ushort, char*, ushort, uint, void> _nativeBeginEventWide;

	private unsafe static delegate* unmanaged[Cdecl]<PerformanceAPI_SuppressTailCallOptimization> _nativeEndEvent;

	private static bool _initialized;

	public const uint Version = 196608u;

	public static bool Enabled { get; set; } = true;

	public unsafe static void Initialize(string pathToPerformanceAPIDLL = null)
	{
		if (!_initialized)
		{
			_initialized = true;
			string text = ((IntPtr.Size == 8) ? "x64" : "x86");
			string path = pathToPerformanceAPIDLL ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Superluminal", "Performance", "API", "dll", text, "PerformanceAPI.dll");
			PerformanceAPI_Functions performanceAPI_Functions = default;
			if (File.Exists(path) && NativeLibrary.TryLoad(path, out var handle) && NativeLibrary.TryGetExport(handle, "PerformanceAPI_GetAPI", out var entryPtr) && ((delegate* unmanaged[Cdecl]<uint, PerformanceAPI_Functions*, uint>)(void*)entryPtr)(196608u, &performanceAPI_Functions) == 1)
			{
				_nativeSetCurrentThreadName = (delegate* unmanaged[Cdecl]<byte*, ushort, void>)performanceAPI_Functions.SetCurrentThreadNameN;
				_nativeBeginEvent = (delegate* unmanaged[Cdecl]<byte*, ushort, byte*, ushort, uint, void>)performanceAPI_Functions.BeginEventN;
				_nativeBeginEventWide = (delegate* unmanaged[Cdecl]<char*, ushort, char*, ushort, uint, void>)performanceAPI_Functions.BeginEventWideN;
				_nativeEndEvent = (delegate* unmanaged[Cdecl]<PerformanceAPI_SuppressTailCallOptimization>)performanceAPI_Functions.EndEvent;
			}
		}
	}

	public unsafe static void SetCurrentThreadName(string name)
	{
		if (Enabled && _nativeSetCurrentThreadName != (delegate* unmanaged[Cdecl]<byte*, ushort, void>)null)
		{
			fixed (byte* bytes = Encoding.UTF8.GetBytes(name))
			{
				_nativeSetCurrentThreadName(bytes, (ushort)name.Length);
			}
		}
	}

	public static EventMarker BeginEvent(string eventId, string data = null)
	{
		return BeginEvent(eventId, data, ProfilerColor.Default);
	}

	public unsafe static EventMarker BeginEvent(string eventId, string data, ProfilerColor color)
	{
		if (Enabled && _nativeBeginEventWide != (delegate* unmanaged[Cdecl]<char*, ushort, char*, ushort, uint, void>)null)
		{
			fixed (char* ptr = eventId)
			{
				fixed (char* ptr2 = data)
				{
					_nativeBeginEventWide(ptr, (ushort)eventId.Length, ptr2, (ushort)((data != null) ? ((ushort)data.Length) : 0), color.Value);
				}
			}
		}
		return default;
	}

	public unsafe static void EndEvent()
	{
		if (Enabled && _nativeEndEvent != (delegate* unmanaged[Cdecl]<PerformanceAPI_SuppressTailCallOptimization>)null)
		{
			_nativeEndEvent();
		}
	}
}
