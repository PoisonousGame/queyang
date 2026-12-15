using System.Collections.Generic;

public interface IDevQuickAction
{
	public enum CommonMenusNames
	{
		Storage = 0
	}

	List<DevQuickActionInstruction> GetDevInstructions();
}
