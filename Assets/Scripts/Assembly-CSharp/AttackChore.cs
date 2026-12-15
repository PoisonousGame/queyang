using System;
using TUNING;
using UnityEngine;

public class AttackChore : Chore<AttackChore.StatesInstance>
{
	public class StatesInstance : GameStateMachine<States, StatesInstance, AttackChore, object>.GameInstance
	{
		public StatesInstance(AttackChore master)
			: base(master)
		{
		}
	}

	public class States : GameStateMachine<States, StatesInstance, AttackChore>
	{
		public TargetParameter attackTarget;

		public TargetParameter attacker;

		public ApproachSubState<RangedAttackable> approachtarget;

		public State attack;

		public State success;

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = approachtarget;
			root.ToggleStatusItem(Db.Get().DuplicantStatusItems.Fighting, (StatesInstance smi) => smi.master.gameObject).EventHandler(GameHashes.TargetLost, (StatesInstance smi) =>
			{
				smi.master.Fail("target lost");
			}).Enter((StatesInstance smi) =>
			{
				smi.master.GetComponent<Weapon>().Configure(DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.MIN_DAMAGE_PER_HIT, DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.MAX_DAMAGE_PER_HIT, DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.DAMAGE_TYPE, DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.TARGET_TYPE, DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.MAX_HITS, DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.AREA_OF_EFFECT_RADIUS);
			});
			approachtarget.InitializeStates(attacker, attackTarget, attack, null, BaseMinionConfig.ATTACK_OFFSETS, NavigationTactics.Range_3_ProhibitOverlap).Enter((StatesInstance smi) =>
			{
				smi.master.CleanUpMultitool();
				smi.master.Trigger(1039067354, attackTarget.Get(smi));
				Health component = attackTarget.Get(smi).GetComponent<Health>();
				if (component == null || component.IsDefeated())
				{
					smi.StopSM("target defeated approachtarget");
				}
			});
			attack.Target(attacker).Enter((StatesInstance smi) =>
			{
				attackTarget.Get(smi).Subscribe(1088554450, smi.master.OnTargetMoved);
				if (attackTarget != null && smi.master.multiTool == null)
				{
					smi.master.multiTool = new MultitoolController.Instance(attackTarget.Get(smi).GetComponent<Workable>(), smi.master.GetComponent<WorkerBase>(), "attack", Assets.GetPrefab(EffectConfigs.AttackSplashId));
					smi.master.multiTool.StartSM();
				}
				attackTarget.Get(smi).Subscribe(1969584890, smi.master.OnTargetDestroyed);
				smi.ScheduleGoTo(1f / DUPLICANTSTATS.STANDARD.Combat.BasicWeapon.ATTACKS_PER_SECOND, success);
			}).Update((StatesInstance smi, float dt) =>
			{
				if (smi.master.multiTool != null)
				{
					smi.master.multiTool.UpdateHitEffectTarget();
				}
			})
				.Exit((StatesInstance smi) =>
				{
					if (attackTarget.Get(smi) != null)
					{
						attackTarget.Get(smi).Unsubscribe(1088554450, smi.master.OnTargetMoved);
					}
				});
			success.Enter("finishAttack", (StatesInstance smi) =>
			{
				if (attackTarget.Get(smi) != null)
				{
					Transform transform = attackTarget.Get(smi).transform;
					Weapon component = attacker.Get(smi).gameObject.GetComponent<Weapon>();
					if (component != null)
					{
						component.AttackTarget(transform.gameObject);
						Health component2 = attackTarget.Get(smi).GetComponent<Health>();
						if (component2 != null)
						{
							if (!component2.IsDefeated())
							{
								smi.GoTo(attack);
							}
							else
							{
								smi.master.CleanUpMultitool();
								smi.StopSM("target defeated success");
							}
						}
					}
					else
					{
						smi.master.CleanUpMultitool();
						smi.StopSM("no weapon");
					}
				}
				else
				{
					smi.master.CleanUpMultitool();
					smi.StopSM("no target");
				}
			}).ReturnSuccess();
		}
	}

	private MultitoolController.Instance multiTool;

	protected override void OnStateMachineStop(string reason, StateMachine.Status status)
	{
		CleanUpMultitool();
		base.OnStateMachineStop(reason, status);
	}

	public AttackChore(IStateMachineTarget target, GameObject enemy)
		: base(Db.Get().ChoreTypes.Attack, target, target.GetComponent<ChoreProvider>(), false, (Action<Chore>)null, (Action<Chore>)null, (Action<Chore>)null, PriorityScreen.PriorityClass.basic, 5, false, true, 0, false, ReportManager.ReportType.WorkTime)
	{
		base.smi = new StatesInstance(this);
		base.smi.sm.attackTarget.Set(enemy, base.smi);
		Game.Instance.Trigger(1980521255, (object)enemy);
		SetPrioritizable(enemy.GetComponent<Prioritizable>());
	}

	public string GetHitAnim()
	{
		Workable component = base.smi.sm.attackTarget.Get(base.smi).gameObject.GetComponent<Workable>();
		if ((bool)component)
		{
			return MultitoolController.GetAnimationStrings(component, gameObject.GetComponent<WorkerBase>(), "hit")[1].Replace("_loop", "");
		}
		return "hit";
	}

	public void OnTargetMoved(object data)
	{
		int num = Grid.PosToCell(base.smi.master.gameObject);
		if (base.smi.sm.attackTarget.Get(base.smi) == null)
		{
			CleanUpMultitool();
			return;
		}
		if (base.smi.GetCurrentState() == base.smi.sm.attack)
		{
			int num2 = Grid.PosToCell(base.smi.sm.attackTarget.Get(base.smi).gameObject);
			CellOffset[] array = null;
			IApproachable component = base.smi.sm.attackTarget.Get(base.smi).gameObject.GetComponent<IApproachable>();
			if (component != null)
			{
				array = component.GetOffsets();
				if (num == num2 || !Grid.IsCellOffsetOf(num, num2, array))
				{
					if (multiTool != null)
					{
						CleanUpMultitool();
					}
					base.smi.GoTo(base.smi.sm.approachtarget);
				}
			}
			else
			{
				Debug.Log("has no approachable");
			}
		}
		if (multiTool != null)
		{
			multiTool.UpdateHitEffectTarget();
		}
	}

	public override void Begin(Precondition.Context context)
	{
		base.smi.sm.attacker.Set(context.consumerState.gameObject, base.smi);
		base.Begin(context);
	}

	protected override void End(string reason)
	{
		CleanUpMultitool();
		if (!base.smi.sm.attackTarget.IsNull(base.smi))
		{
			GameObject gameObject = base.smi.sm.attackTarget.Get(base.smi);
			Prioritizable component = gameObject.GetComponent<Prioritizable>();
			if (component != null && component.IsPrioritizable())
			{
				Prioritizable.RemoveRef(gameObject);
			}
		}
		base.End(reason);
	}

	public void OnTargetDestroyed(object data)
	{
		Fail("target destroyed");
	}

	private void CleanUpMultitool()
	{
		if (base.smi.master.multiTool != null)
		{
			multiTool.DestroyHitEffect();
			multiTool.StopSM("attack complete");
			multiTool = null;
		}
	}
}
