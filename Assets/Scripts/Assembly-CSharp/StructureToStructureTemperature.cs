using System;
using System.Collections.Generic;
using UnityEngine;

public class StructureToStructureTemperature : KMonoBehaviour
{
	public enum BuildingChangeType
	{
		Created = 0,
		Destroyed = 1,
		Moved = 2
	}

	public struct InContactBuildingData
	{
		public int buildingInContact;

		public int cellsInContact;
	}

	public struct BuildingChangedObj
	{
		public BuildingChangeType changeType;

		public int simHandler;

		public Building building;

		public BuildingChangedObj(BuildingChangeType _changeType, Building _building, int sim_handler)
		{
			changeType = _changeType;
			building = _building;
			simHandler = sim_handler;
		}
	}

	[MyCmpGet]
	private Building building;

	private List<int> conductiveCells;

	private HashSet<int> inContactBuildings = new HashSet<int>();

	private bool hasBeenRegister;

	private bool buildingDestroyed;

	private int selfHandle;

	protected static readonly EventSystem.IntraObjectHandler<StructureToStructureTemperature> OnStructureTemperatureRegisteredDelegate = new EventSystem.IntraObjectHandler<StructureToStructureTemperature>((StructureToStructureTemperature component, object data) =>
	{
		component.OnStructureTemperatureRegistered(data);
	});

	protected override void OnPrefabInit()
	{
		base.OnPrefabInit();
		Subscribe(-1555603773, OnStructureTemperatureRegisteredDelegate);
	}

	protected override void OnSpawn()
	{
		base.OnSpawn();
		DefineConductiveCells();
		GameScenePartitioner.Instance.AddGlobalLayerListener(GameScenePartitioner.Instance.contactConductiveLayer, OnAnyBuildingChanged);
	}

	protected override void OnCleanUp()
	{
		GameScenePartitioner.Instance.RemoveGlobalLayerListener(GameScenePartitioner.Instance.contactConductiveLayer, OnAnyBuildingChanged);
		UnregisterToSIM();
		base.OnCleanUp();
	}

	private void OnStructureTemperatureRegistered(object _sim_handle)
	{
		int value = ((Boxed<int>)_sim_handle).value;
		RegisterToSIM(value);
	}

	private void RegisterToSIM(int sim_handle)
	{
		_ = building.Def.Name;
		SimMessages.RegisterBuildingToBuildingHeatExchange(sim_handle, Game.Instance.simComponentCallbackManager.Add((int sim_handle2, object callback_data) =>
		{
			OnSimRegistered(sim_handle2);
		}, null, "StructureToStructureTemperature.SimRegister").index);
	}

	private void OnSimRegistered(int sim_handle)
	{
		if (sim_handle != -1)
		{
			selfHandle = sim_handle;
			hasBeenRegister = true;
			if (buildingDestroyed)
			{
				UnregisterToSIM();
			}
			else
			{
				Refresh_InContactBuildings();
			}
		}
	}

	private void UnregisterToSIM()
	{
		if (hasBeenRegister)
		{
			SimMessages.RemoveBuildingToBuildingHeatExchange(selfHandle);
		}
		buildingDestroyed = true;
	}

	private void DefineConductiveCells()
	{
		conductiveCells = new List<int>(building.PlacementCells);
		conductiveCells.Remove(building.GetUtilityInputCell());
		conductiveCells.Remove(building.GetUtilityOutputCell());
	}

	private void Add(InContactBuildingData buildingData)
	{
		if (inContactBuildings.Add(buildingData.buildingInContact))
		{
			SimMessages.AddBuildingToBuildingHeatExchange(selfHandle, buildingData.buildingInContact, buildingData.cellsInContact);
		}
	}

	private void Remove(int building)
	{
		if (inContactBuildings.Contains(building))
		{
			inContactBuildings.Remove(building);
			SimMessages.RemoveBuildingInContactFromBuildingToBuildingHeatExchange(selfHandle, building);
		}
	}

	private void OnAnyBuildingChanged(int _cell, object _data)
	{
		if (!hasBeenRegister)
		{
			return;
		}
		BuildingChangedObj buildingChangedObj = (BuildingChangedObj)_data;
		bool flag = false;
		int num = 0;
		for (int i = 0; i < buildingChangedObj.building.PlacementCells.Length; i++)
		{
			int item = buildingChangedObj.building.PlacementCells[i];
			if (conductiveCells.Contains(item))
			{
				flag = true;
				num++;
			}
		}
		if (flag)
		{
			int simHandler = buildingChangedObj.simHandler;
			switch (buildingChangedObj.changeType)
			{
			case BuildingChangeType.Created:
			{
				InContactBuildingData buildingData = new InContactBuildingData
				{
					buildingInContact = simHandler,
					cellsInContact = num
				};
				Add(buildingData);
				break;
			}
			case BuildingChangeType.Destroyed:
				Remove(simHandler);
				break;
			}
		}
	}

	private void Refresh_InContactBuildings()
	{
		foreach (InContactBuildingData all_InContact_Building in GetAll_InContact_Buildings())
		{
			Add(all_InContact_Building);
		}
	}

	private List<InContactBuildingData> GetAll_InContact_Buildings()
	{
		Dictionary<Building, int> dictionary = new Dictionary<Building, int>();
		List<InContactBuildingData> list = new List<InContactBuildingData>();
		List<GameObject> buildingsInCell = new List<GameObject>();
		foreach (int cell in conductiveCells)
		{
			buildingsInCell.Clear();
			Action<int> action = (int layer) =>
			{
				GameObject gameObject = Grid.Objects[cell, layer];
				if (gameObject != null && !buildingsInCell.Contains(gameObject))
				{
					buildingsInCell.Add(gameObject);
				}
			};
			action(1);
			action(26);
			action(27);
			action(31);
			action(32);
			action(30);
			action(12);
			action(13);
			action(16);
			action(17);
			action(24);
			action(2);
			for (int num = 0; num < buildingsInCell.Count; num++)
			{
				Building building = ((buildingsInCell[num] == null) ? null : buildingsInCell[num].GetComponent<Building>());
				if (building != null && building.Def.UseStructureTemperature && building.PlacementCellsContainCell(cell))
				{
					if (!dictionary.ContainsKey(building))
					{
						dictionary.Add(building, 0);
					}
					dictionary[building]++;
				}
			}
		}
		foreach (Building key in dictionary.Keys)
		{
			HandleVector<int>.Handle handle = GameComps.StructureTemperatures.GetHandle(key);
			if (handle != HandleVector<int>.InvalidHandle)
			{
				int simHandleCopy = GameComps.StructureTemperatures.GetPayload(handle).simHandleCopy;
				InContactBuildingData item = new InContactBuildingData
				{
					buildingInContact = simHandleCopy,
					cellsInContact = dictionary[key]
				};
				list.Add(item);
			}
		}
		return list;
	}
}
