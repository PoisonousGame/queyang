using UnityEngine;

public abstract class SelectModuleCondition
{
	public enum SelectionContext
	{
		AddModuleAbove = 0,
		AddModuleBelow = 1,
		ReplaceModule = 2
	}

	public abstract bool EvaluateCondition(GameObject existingModule, BuildingDef selectedPart, SelectionContext selectionContext);

	public abstract string GetStatusTooltip(bool ready, GameObject moduleBase, BuildingDef selectedPart);

	public virtual bool IgnoreInSanboxMode()
	{
		return false;
	}
}
