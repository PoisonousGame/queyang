using System;
using STRINGS;
using TUNING;
using UnityEngine;

public class JetSuitLocker : StateMachineComponent<JetSuitLocker.StatesInstance>, ISecondaryInput
{
	public class States : GameStateMachine<States, StatesInstance, JetSuitLocker>
	{
		public class ChargingStates : State
		{
			public State notoperational;

			public State operational;

			public State nofuel;
		}

		public State empty;

		public ChargingStates charging;

		public State charged;

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = empty;
			base.serializable = SerializeType.Both_DEPRECATED;
			root.Update("RefreshMeter", (StatesInstance smi, float dt) =>
			{
				smi.master.RefreshMeter();
			}, UpdateRate.RENDER_200ms);
			empty.EventTransition(GameHashes.OnStorageChange, charging, (StatesInstance smi) => smi.master.GetStoredOutfit() != null);
			charging.DefaultState(charging.notoperational).EventTransition(GameHashes.OnStorageChange, empty, (StatesInstance smi) => smi.master.GetStoredOutfit() == null).Transition(charged, (StatesInstance smi) => smi.master.IsSuitFullyCharged());
			charging.notoperational.TagTransition(GameTags.Operational, charging.operational);
			charging.operational.TagTransition(GameTags.Operational, charging.notoperational, on_remove: true).Transition(charging.nofuel, (StatesInstance smi) => !smi.master.HasFuel()).Update("FuelSuit", (StatesInstance smi, float dt) =>
			{
				smi.master.FuelSuit(dt);
			}, UpdateRate.SIM_1000ms);
			charging.nofuel.TagTransition(GameTags.Operational, charging.notoperational, on_remove: true).Transition(charging.operational, (StatesInstance smi) => smi.master.HasFuel()).ToggleStatusItem(BUILDING.STATUSITEMS.SUIT_LOCKER.NO_FUEL.NAME, BUILDING.STATUSITEMS.SUIT_LOCKER.NO_FUEL.TOOLTIP, "status_item_no_liquid_to_pump", StatusItem.IconType.Custom, NotificationType.BadMinor);
			charged.Transition(charging, (StatesInstance smi) => !smi.master.IsSuitFullyCharged()).EventTransition(GameHashes.OnStorageChange, empty, (StatesInstance smi) => smi.master.GetStoredOutfit() == null);
		}
	}

	public class StatesInstance : GameStateMachine<States, StatesInstance, JetSuitLocker, object>.GameInstance
	{
		public StatesInstance(JetSuitLocker jet_suit_locker)
			: base(jet_suit_locker)
		{
		}
	}

	[MyCmpReq]
	private Building building;

	[MyCmpReq]
	private Storage storage;

	[MyCmpReq]
	private SuitLocker suit_locker;

	[MyCmpReq]
	private KBatchedAnimController anim_controller;

	public const float FUEL_CAPACITY = 100f;

	[SerializeField]
	public ConduitPortInfo portInfo;

	private int secondaryInputCell = -1;

	private FlowUtilityNetwork.NetworkItem flowNetworkItem;

	private ConduitConsumer fuel_consumer;

	private Tag fuel_tag;

	private MeterController o2_meter;

	private MeterController fuel_meter;

	public float FuelAvailable => Math.Min((0f + storage.GetMassAvailable(fuel_tag)) / 100f, 1f);

	protected override void OnSpawn()
	{
		base.OnSpawn();
		fuel_tag = GameTags.CombustibleLiquid;
		fuel_consumer = base.gameObject.AddComponent<ConduitConsumer>();
		fuel_consumer.conduitType = portInfo.conduitType;
		fuel_consumer.consumptionRate = 10f;
		fuel_consumer.capacityTag = GameTags.CombustibleLiquid;
		fuel_consumer.wrongElementResult = ConduitConsumer.WrongElementResult.Dump;
		fuel_consumer.forceAlwaysSatisfied = true;
		fuel_consumer.capacityKG = 100f;
		fuel_consumer.useSecondaryInput = true;
		RequireInputs requireInputs = base.gameObject.AddComponent<RequireInputs>();
		requireInputs.conduitConsumer = fuel_consumer;
		requireInputs.SetRequirements(power: false, conduit: true);
		int cell = Grid.PosToCell(base.transform.GetPosition());
		CellOffset rotatedOffset = building.GetRotatedOffset(portInfo.offset);
		secondaryInputCell = Grid.OffsetCell(cell, rotatedOffset);
		IUtilityNetworkMgr networkManager = Conduit.GetNetworkManager(portInfo.conduitType);
		flowNetworkItem = new FlowUtilityNetwork.NetworkItem(portInfo.conduitType, Endpoint.Sink, secondaryInputCell, base.gameObject);
		networkManager.AddToNetworks(secondaryInputCell, flowNetworkItem, is_endpoint: true);
		fuel_meter = new MeterController(GetComponent<KBatchedAnimController>(), "meter_target_1", "meter_petrol", Meter.Offset.Infront, Grid.SceneLayer.NoLayer, Vector3.zero, "meter_target_1");
		o2_meter = new MeterController(GetComponent<KBatchedAnimController>(), "meter_target_2", "meter_oxygen", Meter.Offset.Infront, Grid.SceneLayer.NoLayer, Vector3.zero, "meter_target_2");
		base.smi.StartSM();
	}

	protected override void OnCleanUp()
	{
		Conduit.GetNetworkManager(portInfo.conduitType).RemoveFromNetworks(secondaryInputCell, flowNetworkItem, is_endpoint: true);
		base.OnCleanUp();
	}

	public bool IsSuitFullyCharged()
	{
		return suit_locker.IsSuitFullyCharged();
	}

	public KPrefabID GetStoredOutfit()
	{
		return suit_locker.GetStoredOutfit();
	}

	private void FuelSuit(float dt)
	{
		KPrefabID storedOutfit = suit_locker.GetStoredOutfit();
		if (!(storedOutfit == null) && HasFuel())
		{
			JetSuitTank component = storedOutfit.GetComponent<JetSuitTank>();
			float a = dt * 10f;
			a = Mathf.Min(a, 100f - component.amount);
			while (a > 0f && HasFuel())
			{
				float massAvailable = storage.GetMassAvailable(fuel_tag);
				massAvailable = Mathf.Min(massAvailable, a);
				component.amount += massAvailable;
				a -= massAvailable;
				SimHashes mostRelevantItemElement = SimHashes.Petroleum;
				storage.ConsumeAndGetDisease(fuel_tag, massAvailable, out var _, out var _, out var _, out mostRelevantItemElement);
				component.lastFuelUsed = mostRelevantItemElement;
			}
		}
	}

	bool ISecondaryInput.HasSecondaryConduitType(ConduitType type)
	{
		return portInfo.conduitType == type;
	}

	public CellOffset GetSecondaryConduitOffset(ConduitType type)
	{
		if (portInfo.conduitType == type)
		{
			return portInfo.offset;
		}
		return CellOffset.none;
	}

	public bool HasFuel()
	{
		if (storage.Has(fuel_tag) && storage.GetMassAvailable(fuel_tag) > 0f)
		{
			return true;
		}
		return false;
	}

	private void RefreshMeter()
	{
		o2_meter.SetPositionPercent(suit_locker.OxygenAvailable);
		fuel_meter.SetPositionPercent(FuelAvailable);
		anim_controller.SetSymbolVisiblity("oxygen_yes_bloom", IsOxygenTankAboveMinimumLevel());
		anim_controller.SetSymbolVisiblity("petrol_yes_bloom", IsFuelTankAboveMinimumLevel());
	}

	public bool IsOxygenTankAboveMinimumLevel()
	{
		KPrefabID storedOutfit = GetStoredOutfit();
		if (storedOutfit != null)
		{
			SuitTank component = storedOutfit.GetComponent<SuitTank>();
			if (component == null)
			{
				return true;
			}
			return component.PercentFull() >= TUNING.EQUIPMENT.SUITS.MINIMUM_USABLE_SUIT_CHARGE;
		}
		return false;
	}

	public bool IsFuelTankAboveMinimumLevel()
	{
		KPrefabID storedOutfit = GetStoredOutfit();
		if (storedOutfit != null)
		{
			JetSuitTank component = storedOutfit.GetComponent<JetSuitTank>();
			if (component == null)
			{
				return true;
			}
			return component.PercentFull() >= TUNING.EQUIPMENT.SUITS.MINIMUM_USABLE_SUIT_CHARGE;
		}
		return false;
	}
}
