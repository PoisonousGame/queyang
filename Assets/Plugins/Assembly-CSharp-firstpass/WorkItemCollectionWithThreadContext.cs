using System.Collections.Generic;

public class WorkItemCollectionWithThreadContext<WorkItemType, SharedDataType, ThreadDataType> : IWorkItemCollection where WorkItemType : IWorkItemWithThreadContext<SharedDataType, ThreadDataType> where ThreadDataType : class
{
	public List<WorkItemType> items = new List<WorkItemType>();

	public SharedDataType sharedData;

	public List<ThreadDataType> threadContexts = new List<ThreadDataType>();

	public int Count => items.Count;

	void IWorkItemCollection.InternalDoWorkItem(int work_item_idx, int threadIndex)
	{
		WorkItemType value = items[work_item_idx];
		value.Run(ref sharedData, threadContexts[threadIndex], threadIndex);
		items[work_item_idx] = value;
	}
}
