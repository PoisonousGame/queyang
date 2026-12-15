using System.Collections.Generic;

public abstract class WorkItemCollectionWithThreadContex<SharedDataType, ThreadDataType> : IWorkItemCollection where ThreadDataType : class
{
	protected int count;

	public SharedDataType sharedData;

	public List<ThreadDataType> threadContexts;

	public int Count => count;

	public abstract void RunItem(int item, ref SharedDataType shared_data, ThreadDataType thread_context, int threadIndex);

	void IWorkItemCollection.InternalDoWorkItem(int work_item_idx, int threadIndex)
	{
		RunItem(work_item_idx, ref sharedData, threadContexts[threadIndex], threadIndex);
	}
}
