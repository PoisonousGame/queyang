using System;
using UnityEngine;

public class FleeChore : Chore<FleeChore.StatesInstance>
{
	public class StatesInstance : GameStateMachine<States, StatesInstance, FleeChore, object>.GameInstance
	{
		public StatesInstance(FleeChore master)
			: base(master)
		{
		}
	}

	public class States : GameStateMachine<States, StatesInstance, FleeChore>
	{
		public TargetParameter fleeFromTarget;

		public TargetParameter fleeToTarget;

		public TargetParameter self;

		public State planFleeRoute;

		public ApproachSubState<IApproachable> flee;

		public State cower;

		public State end;

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = planFleeRoute;
			root.ToggleStatusItem(Db.Get().DuplicantStatusItems.Fleeing, null).ToggleNotification((StatesInstance smi) => new Notification(Db.Get().DuplicantStatusItems.Fleeing.notificationText, Db.Get().DuplicantStatusItems.Fleeing.notificationType, null, null, expires: true, 0f, null, null, smi.master.gameObject.transform));
			planFleeRoute.Enter((StatesInstance smi) =>
			{
				int fleeFromCell = Grid.PosToCell(fleeFromTarget.Get(smi));
				int startCell = Grid.PosToCell(smi.master.gameObject);
				int num = FloodFill.FindBest(RateCell, BoundaryCondition, startCell, 300);
				if (num != -1)
				{
					smi.sm.fleeToTarget.Set(smi.master.CreateLocator(Grid.CellToPos(num)), smi);
					smi.sm.fleeToTarget.Get(smi).name = "FleeLocator";
					if (num == fleeFromCell)
					{
						smi.GoTo(cower);
					}
					else
					{
						smi.GoTo(flee);
					}
				}
				else
				{
					smi.GoTo(cower);
				}
				FloodFill.BoundaryCheckResult BoundaryCondition(int cell)
				{
					if (!smi.master.CanFleeTo(cell))
					{
						return FloodFill.BoundaryCheckResult.Halt;
					}
					return FloodFill.BoundaryCheckResult.Continue;
				}
				float RateCell(int cell)
				{
					int num2 = -1;
					if (!smi.master.nav.CanReach(cell))
					{
						return num2;
					}
					num2 += Grid.GetCellDistance(cell, fleeFromCell);
					if (smi.master.isInFavoredDirection(cell, fleeFromCell))
					{
						num2 += 8;
					}
					return num2;
				}
			});
			flee.InitializeStates(self, fleeToTarget, cower, cower, null, NavigationTactics.ReduceTravelDistance).ToggleAnims("anim_loco_run_insane_kanim", 2f);
			cower.ToggleAnims("anim_cringe_kanim", 4f).PlayAnim("cringe_pre").QueueAnim("cringe_loop")
				.QueueAnim("cringe_pst")
				.OnAnimQueueComplete(end);
			end.Enter((StatesInstance smi) =>
			{
				smi.StopSM("stopped");
			});
		}
	}

	private Navigator nav;

	public FleeChore(IStateMachineTarget target, GameObject enemy)
		: base(Db.Get().ChoreTypes.Flee, target, target.GetComponent<ChoreProvider>(), false, (Action<Chore>)null, (Action<Chore>)null, (Action<Chore>)null, PriorityScreen.PriorityClass.compulsory, 5, false, true, 0, false, ReportManager.ReportType.WorkTime)
	{
		base.smi = new StatesInstance(this);
		base.smi.sm.self.Set(gameObject, base.smi);
		nav = gameObject.GetComponent<Navigator>();
		base.smi.sm.fleeFromTarget.Set(enemy, base.smi);
	}

	private bool isInFavoredDirection(int cell, int fleeFromCell)
	{
		int num = ((Grid.CellToPos(fleeFromCell).x < gameObject.transform.GetPosition().x) ? 1 : 0);
		bool flag = ((Grid.CellToPos(fleeFromCell).x < Grid.CellToPos(cell).x) ? true : false);
		return num == (flag ? 1 : 0);
	}

	private bool CanFleeTo(int cell)
	{
		if (!nav.CanReach(cell) && !nav.CanReach(Grid.OffsetCell(cell, -1, -1)) && !nav.CanReach(Grid.OffsetCell(cell, 1, -1)) && !nav.CanReach(Grid.OffsetCell(cell, -1, 1)))
		{
			return nav.CanReach(Grid.OffsetCell(cell, 1, 1));
		}
		return true;
	}

	public GameObject CreateLocator(Vector3 pos)
	{
		return ChoreHelpers.CreateLocator("GoToLocator", pos);
	}

	protected override void OnStateMachineStop(string reason, StateMachine.Status status)
	{
		if (base.smi.sm.fleeToTarget.Get(base.smi) != null)
		{
			ChoreHelpers.DestroyLocator(base.smi.sm.fleeToTarget.Get(base.smi));
		}
		base.OnStateMachineStop(reason, status);
	}
}
