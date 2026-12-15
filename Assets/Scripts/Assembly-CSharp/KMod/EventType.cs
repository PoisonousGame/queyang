namespace KMod
{
	public enum EventType
	{
		LoadError = 0,
		NotFound = 1,
		InstallInfoInaccessible = 2,
		OutOfOrder = 3,
		ExpectedActive = 4,
		ExpectedInactive = 5,
		ActiveDuringCrash = 6,
		InstallFailed = 7,
		Installed = 8,
		Uninstalled = 9,
		CannotInstall = 10,
		VersionUpdate = 11,
		AvailableContentChanged = 12,
		RestartRequested = 13,
		BadWorldGen = 14,
		Deactivated = 15,
		DisabledEarlyAccess = 16,
		DownloadFailed = 17
	}
}
