using System;
using KSerialization;
using UnityEngine;

[SerializationConfig(MemberSerialization.OptIn)]
public class RustDeoxidizer : StateMachineComponent<RustDeoxidizer.StatesInstance>
{
	public class StatesInstance : GameStateMachine<States, StatesInstance, RustDeoxidizer, object>.GameInstance
	{
		public StatesInstance(RustDeoxidizer smi)
			: base(smi)
		{
		}
	}

	public class States : GameStateMachine<States, StatesInstance, RustDeoxidizer>
	{
		public State disabled;

		public State waiting;

		public State converting;

		public State overpressure;

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = disabled;
			root.EventTransition(GameHashes.OperationalChanged, disabled, (StatesInstance smi) => !smi.master.operational.IsOperational);
			disabled.EventTransition(GameHashes.OperationalChanged, waiting, (StatesInstance smi) => smi.master.operational.IsOperational);
			waiting.Enter("Waiting", (StatesInstance smi) =>
			{
				smi.master.operational.SetActive(value: false);
			}).EventTransition(GameHashes.OnStorageChange, converting, (StatesInstance smi) => smi.master.GetComponent<ElementConverter>().HasEnoughMassToStartConverting());
			converting.Enter("Ready", (StatesInstance smi) =>
			{
				smi.master.operational.SetActive(value: true);
			}).Transition(waiting, (StatesInstance smi) => !smi.master.GetComponent<ElementConverter>().CanConvertAtAll()).Transition(overpressure, (StatesInstance smi) => !smi.master.RoomForPressure);
			overpressure.Enter("OverPressure", (StatesInstance smi) =>
			{
				smi.master.operational.SetActive(value: false);
			}).ToggleStatusItem(Db.Get().BuildingStatusItems.PressureOk).Transition(converting, (StatesInstance smi) => smi.master.RoomForPressure);
		}
	}

	[SerializeField]
	public float maxMass = 2.5f;

	[MyCmpAdd]
	private Storage storage;

	[MyCmpGet]
	private ElementConverter emitter;

	[MyCmpReq]
	private Operational operational;

	private MeterController meter;

	private readonly Func<int, bool> overPressure;

	private bool RoomForPressure
	{
		get
		{
			int cell = Grid.PosToCell(base.transform.GetPosition());
			cell = Grid.CellAbove(cell);
			return !FloodFill.Any(overPressure, cell, new FloodFill.MaxDepth(3), stop_at_solid: true, stop_at_liquid: true);
		}
	}

	public RustDeoxidizer()
	{
		overPressure = (int cell) => Grid.Mass[cell] > maxMass;
	}

	protected override void OnSpawn()
	{
		base.smi.StartSM();
		Tutorial.Instance.oxygenGenerators.Add(base.gameObject);
	}

	protected override void OnCleanUp()
	{
		Tutorial.Instance.oxygenGenerators.Remove(base.gameObject);
		base.OnCleanUp();
	}
}
