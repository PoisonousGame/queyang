using UnityEngine;

public class AutoPlumberSideScreen : SideScreenContent
{
	public KButton activateButton;

	public KButton powerButton;

	public KButton pipesButton;

	public KButton solidsButton;

	public KButton minionButton;

	private Building building;

	protected override void OnSpawn()
	{
		activateButton.onClick += () =>
		{
			DevAutoPlumber.AutoPlumbBuilding(building);
		};
		powerButton.onClick += () =>
		{
			DevAutoPlumber.DoElectricalPlumbing(building);
		};
		pipesButton.onClick += () =>
		{
			DevAutoPlumber.DoLiquidAndGasPlumbing(building);
		};
		solidsButton.onClick += () =>
		{
			DevAutoPlumber.SetupSolidOreDelivery(building);
		};
		minionButton.onClick += () =>
		{
			SpawnMinion();
		};
	}

	private void SpawnMinion()
	{
		MinionStartingStats minionStartingStats = new MinionStartingStats(is_starter_minion: false, null, null, isDebugMinion: true);
		GameObject prefab = Assets.GetPrefab(BaseMinionConfig.GetMinionIDForModel(minionStartingStats.personality.model));
		GameObject gameObject = Util.KInstantiate(prefab);
		gameObject.name = prefab.name;
		Immigration.Instance.ApplyDefaultPersonalPriorities(gameObject);
		TransformExtensions.SetLocalPosition(position: Grid.CellToPos(Grid.PosToCell(building), CellAlignment.Bottom, Grid.SceneLayer.Move), transform: gameObject.transform);
		gameObject.SetActive(value: true);
		minionStartingStats.Apply(gameObject);
	}

	public override int GetSideScreenSortOrder()
	{
		return -150;
	}

	public override bool IsValidForTarget(GameObject target)
	{
		if (DebugHandler.InstantBuildMode)
		{
			return target.GetComponent<Building>() != null;
		}
		return false;
	}

	public override void SetTarget(GameObject target)
	{
		building = target.GetComponent<Building>();
	}

	public override void ClearTarget()
	{
	}
}
