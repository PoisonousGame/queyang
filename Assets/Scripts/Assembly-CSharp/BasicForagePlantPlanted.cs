using UnityEngine;

public class BasicForagePlantPlanted : StateMachineComponent<BasicForagePlantPlanted.StatesInstance>
{
	public class StatesInstance : GameStateMachine<States, StatesInstance, BasicForagePlantPlanted, object>.GameInstance
	{
		public StatesInstance(BasicForagePlantPlanted smi)
			: base(smi)
		{
		}
	}

	public class States : GameStateMachine<States, StatesInstance, BasicForagePlantPlanted>
	{
		public class AliveStates : PlantAliveSubState
		{
			public State idle;

			public State harvest;

			public State harvestDelayed;
		}

		public State seed_grow;

		public AliveStates alive;

		public State dead;

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = seed_grow;
			base.serializable = SerializeType.Both_DEPRECATED;
			seed_grow.PlayAnim("idle", KAnim.PlayMode.Once).EventTransition(GameHashes.AnimQueueComplete, alive.idle);
			alive.InitializeStates(masterTarget, dead);
			alive.idle.PlayAnim("idle").EventHandlerTransition(GameHashes.Harvest, alive.harvest, DoesNOTHavePreDeathAnimation).EventHandlerTransition(GameHashes.Harvest, alive.harvestDelayed, HasPreDeathAnimation)
				.Enter((StatesInstance smi) =>
				{
					smi.master.harvestable.SetCanBeHarvested(state: true);
				});
			alive.harvestDelayed.PlayAnim((StatesInstance smi) => smi.master.Pre_Death_Anim).OnAnimQueueComplete(alive.harvest);
			alive.harvest.Enter(DropSeed).EnterGoTo(dead);
			dead.Enter((StatesInstance smi) =>
			{
				GameUtil.KInstantiate(Assets.GetPrefab(EffectConfigs.PlantDeathId), smi.master.transform.GetPosition(), Grid.SceneLayer.FXFront).SetActive(value: true);
				smi.master.Trigger(1623392196);
				smi.master.animController.StopAndClear();
				Object.Destroy(smi.master.animController);
				smi.master.DestroySelf(null);
			});
		}
	}

	public string Pre_Death_Anim;

	[MyCmpReq]
	private Harvestable harvestable;

	[MyCmpReq]
	private SeedProducer seedProducer;

	[MyCmpReq]
	private KBatchedAnimController animController;

	private static bool DoesNOTHavePreDeathAnimation(StatesInstance smi, object o)
	{
		return string.IsNullOrEmpty(smi.master.Pre_Death_Anim);
	}

	private static bool HasPreDeathAnimation(StatesInstance smi, object o)
	{
		return !string.IsNullOrEmpty(smi.master.Pre_Death_Anim);
	}

	private static void DropSeed(StatesInstance smi)
	{
		smi.master.seedProducer.DropSeed();
	}

	protected override void OnSpawn()
	{
		base.OnSpawn();
		base.smi.StartSM();
	}

	protected void DestroySelf(object callbackParam)
	{
		CreatureHelpers.DeselectCreature(base.gameObject);
		Util.KDestroyGameObject(base.gameObject);
	}
}
