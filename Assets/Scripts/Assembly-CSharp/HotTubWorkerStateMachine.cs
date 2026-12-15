using UnityEngine;

public class HotTubWorkerStateMachine : GameStateMachine<HotTubWorkerStateMachine, HotTubWorkerStateMachine.StatesInstance, WorkerBase>
{
	public class StatesInstance : GameInstance
	{
		public StatesInstance(WorkerBase master)
			: base(master)
		{
			base.sm.worker.Set(master, base.smi);
		}
	}

	private State pre_front;

	private State pre_back;

	private State loop;

	private State loop_reenter;

	private State pst_back;

	private State pst_front;

	private State complete;

	public TargetParameter worker;

	public static string[] workAnimLoopVariants = new string[3] { "working_loop1", "working_loop2", "working_loop3" };

	public override void InitializeStates(out BaseState default_state)
	{
		default_state = pre_front;
		Target(worker);
		root.ToggleAnims("anim_interacts_hottub_kanim");
		pre_front.PlayAnim("working_pre_front").OnAnimQueueComplete(pre_back);
		pre_back.PlayAnim("working_pre_back").Enter((StatesInstance smi) =>
		{
			Vector3 position = smi.transform.GetPosition();
			position.z = Grid.GetLayerZ(Grid.SceneLayer.BuildingUse);
			smi.transform.SetPosition(position);
		}).OnAnimQueueComplete(loop);
		loop.PlayAnim((StatesInstance smi) => workAnimLoopVariants[Random.Range(0, workAnimLoopVariants.Length)]).OnAnimQueueComplete(loop_reenter).EventTransition(GameHashes.WorkerPlayPostAnim, pst_back, (StatesInstance smi) => smi.GetComponent<WorkerBase>().GetState() == WorkerBase.State.PendingCompletion);
		loop_reenter.GoTo(loop).EventTransition(GameHashes.WorkerPlayPostAnim, pst_back, (StatesInstance smi) => smi.GetComponent<WorkerBase>().GetState() == WorkerBase.State.PendingCompletion);
		pst_back.PlayAnim("working_pst_back").OnAnimQueueComplete(pst_front);
		pst_front.PlayAnim("working_pst_front").Enter((StatesInstance smi) =>
		{
			Vector3 position = smi.transform.GetPosition();
			position.z = Grid.GetLayerZ(Grid.SceneLayer.Move);
			smi.transform.SetPosition(position);
		}).OnAnimQueueComplete(complete);
	}
}
