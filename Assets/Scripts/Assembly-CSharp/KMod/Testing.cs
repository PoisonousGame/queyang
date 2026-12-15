using System;

namespace KMod
{
	public static class Testing
	{
		public enum DLLLoading
		{
			NoTesting = 0,
			Fail = 1,
			UseModLoaderDLLExclusively = 2
		}

		public enum SaveLoad
		{
			NoTesting = 0,
			FailSave = 1,
			FailLoad = 2
		}

		public enum Install
		{
			NoTesting = 0,
			ForceUninstall = 1,
			ForceReinstall = 2,
			ForceUpdate = 3
		}

		public enum Boot
		{
			NoTesting = 0,
			Crash = 1
		}

		[Flags]
		public enum DiskIo
		{
			NoTesting = 0,
			FailDeleteDirectory = 1,
			FailCreateDirectory = 2
		}

		public static DLLLoading dll_loading;

		public const SaveLoad SAVE_LOAD = SaveLoad.NoTesting;

		public const Install INSTALL = Install.NoTesting;

		public const Boot BOOT = Boot.NoTesting;

		public const DiskIo DISK_IO = DiskIo.NoTesting;
	}
}
