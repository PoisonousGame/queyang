using System;
using STRINGS;

public class MassiveHeatSink : StateMachineComponent<MassiveHeatSink.StatesInstance>
{
	public class States : GameStateMachine<States, StatesInstance, MassiveHeatSink>
	{
		public State disabled;

		public State idle;

		public State active;

		private string AwaitingFuelResolveString(string str, object obj)
		{
			ElementConverter elementConverter = ((StatesInstance)obj).master.elementConverter;
			string arg = elementConverter.consumedElements[0].Tag.ProperName();
			string formattedMass = GameUtil.GetFormattedMass(elementConverter.consumedElements[0].MassConsumptionRate, GameUtil.TimeSlice.PerSecond);
			str = string.Format(str, arg, formattedMass);
			return str;
		}

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = disabled;
			disabled.EventTransition(GameHashes.OperationalChanged, idle, (StatesInstance smi) => smi.master.operational.IsOperational);
			State state = idle.EventTransition(GameHashes.OperationalChanged, disabled, (StatesInstance smi) => !smi.master.operational.IsOperational);
			string text = BUILDING.STATUSITEMS.AWAITINGFUEL.NAME;
			string tooltip = BUILDING.STATUSITEMS.AWAITINGFUEL.TOOLTIP;
			Func<string, StatesInstance, string> resolve_string_callback = AwaitingFuelResolveString;
			state.ToggleStatusItem(text, tooltip, "", StatusItem.IconType.Exclamation, NotificationType.BadMinor, allow_multiples: false, default, 129022, resolve_string_callback).EventTransition(GameHashes.OnStorageChange, active, (StatesInstance smi) => smi.master.elementConverter.HasEnoughMassToStartConverting());
			active.EventTransition(GameHashes.OperationalChanged, disabled, (StatesInstance smi) => !smi.master.operational.IsOperational).EventTransition(GameHashes.OnStorageChange, idle, (StatesInstance smi) => !smi.master.elementConverter.HasEnoughMassToStartConverting()).Enter((StatesInstance smi) =>
			{
				smi.master.operational.SetActive(value: true);
			})
				.Exit((StatesInstance smi) =>
				{
					smi.master.operational.SetActive(value: false);
				});
		}
	}

	public class StatesInstance : GameStateMachine<States, StatesInstance, MassiveHeatSink, object>.GameInstance
	{
		public StatesInstance(MassiveHeatSink master)
			: base(master)
		{
		}
	}

	[MyCmpReq]
	private Operational operational;

	[MyCmpReq]
	private ElementConverter elementConverter;

	protected override void OnSpawn()
	{
		base.OnSpawn();
		base.smi.StartSM();
	}
}
