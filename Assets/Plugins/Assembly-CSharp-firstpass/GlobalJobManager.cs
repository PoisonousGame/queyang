public static class GlobalJobManager
{
	private static JobManager jobManager;

	public const int MainThreadIndex = 0;

	public static int ThreadCount => jobManager.ThreadCount;

	static GlobalJobManager()
	{
		jobManager = new JobManager();
	}

	public static void Run(IWorkItemCollection work_items)
	{
		jobManager.Run(work_items);
	}

	public static void DebugRunSingleThreaded(IWorkItemCollection work_items)
	{
		jobManager.DebugRunSingleThreaded(work_items);
	}

	public static void Cleanup()
	{
		if (jobManager != null)
		{
			jobManager.Cleanup();
		}
		jobManager = null;
	}
}
