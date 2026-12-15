using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

public class JobManager
{
	private class WorkerThread
	{
		private Thread thread;

		private Semaphore semaphore;

		private JobManager jobManager;

		private List<Exception> exceptions;

		private int threadIndex;

		public WorkerThread(Semaphore semaphore, JobManager job_manager, string name, int threadIndex)
		{
			this.semaphore = semaphore;
			thread = new Thread(ThreadMain, 131072);
			Util.ApplyInvariantCultureToThread(thread);
			thread.Priority = ThreadPriority.AboveNormal;
			thread.Name = name;
			jobManager = job_manager;
			exceptions = new List<Exception>();
			this.threadIndex = threadIndex;
			thread.Start(this);
		}

		public void Run()
		{
			while (true)
			{
				semaphore.WaitOne();
				if (jobManager.isShuttingDown)
				{
					break;
				}
				try
				{
					bool flag = true;
					while (flag)
					{
						flag = jobManager.DoNextWorkItem(threadIndex);
					}
				}
				catch (Exception item)
				{
					exceptions.Add(item);
					errorOccured = true;
					Debugger.Break();
				}
				jobManager.DecrementActiveWorkerThreadCount();
			}
		}

		public void PrintExceptions()
		{
			foreach (Exception exception in exceptions)
			{
				Debug.LogError(exception);
			}
		}

		public void Cleanup()
		{
		}

		public static void ThreadMain(object data)
		{
			((WorkerThread)data).Run();
		}
	}

	public static bool errorOccured;

	private List<WorkerThread> threads = new List<WorkerThread>();

	private Semaphore semaphore;

	private IWorkItemCollection workItems;

	private int nextWorkIndex = -1;

	private int workerThreadCount;

	private ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false);

	private static bool runSingleThreaded;

	public int ThreadCount => threads.Count + 1;

	public bool isShuttingDown { get; private set; }

	public JobManager()
	{
		if (!runSingleThreaded)
		{
			Initialize();
		}
	}

	private void Initialize()
	{
		semaphore = new Semaphore(0, CPUBudget.coreCount - 1);
		for (int i = 0; i < CPUBudget.coreCount - 1; i++)
		{
			threads.Add(new WorkerThread(semaphore, this, $"KWorker{i}", i + 1));
		}
	}

	public bool DoNextWorkItem(int threadIndex)
	{
		int num = Interlocked.Increment(ref nextWorkIndex);
		if (num < workItems.Count)
		{
			workItems.InternalDoWorkItem(num, threadIndex);
			return true;
		}
		return false;
	}

	public void Cleanup()
	{
		isShuttingDown = true;
		if (semaphore != null)
		{
			semaphore.Release(threads.Count);
		}
		foreach (WorkerThread thread in threads)
		{
			thread.Cleanup();
		}
		threads.Clear();
	}

	public void Run(IWorkItemCollection work_items)
	{
		if (CPUBudget.coreCount <= 1 || runSingleThreaded)
		{
			runSingleThreaded = true;
		}
		else if (semaphore == null)
		{
			Initialize();
		}
		if (runSingleThreaded || threads.Count == 0)
		{
			for (int i = 0; i < work_items.Count; i++)
			{
				work_items.InternalDoWorkItem(i, 0);
			}
			return;
		}
		workerThreadCount = threads.Count;
		nextWorkIndex = -1;
		workItems = work_items;
		Thread.MemoryBarrier();
		semaphore.Release(threads.Count);
		while (DoNextWorkItem(0))
		{
		}
		manualResetEvent.WaitOne();
		manualResetEvent.Reset();
		if (!errorOccured)
		{
			return;
		}
		foreach (WorkerThread thread in threads)
		{
			thread.PrintExceptions();
		}
	}

	public void DebugRunSingleThreaded(IWorkItemCollection work_items)
	{
		for (int i = 0; i < work_items.Count; i++)
		{
			work_items.InternalDoWorkItem(i, 0);
		}
	}

	public void DecrementActiveWorkerThreadCount()
	{
		if (Interlocked.Decrement(ref workerThreadCount) == 0)
		{
			manualResetEvent.Set();
		}
	}
}
