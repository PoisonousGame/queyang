public class RobotAi : GameStateMachine<RobotAi, RobotAi.Instance>
{
	public class Def : BaseDef
	{
		public bool DeleteOnDead;
	}

	public class AliveStates : State
	{
		public State normal;

		public State stored;
	}

	public new class Instance : GameInstance
	{
		public FallMonitor.Instance fallMonitor;

		private int onBeginChoreHandlerID;

		public Instance(IStateMachineTarget master, Def def)
			: base(master, (object)def)
		{
			ChoreConsumer component = GetComponent<ChoreConsumer>();
			component.AddUrge(Db.Get().Urges.EmoteHighPriority);
			component.AddUrge(Db.Get().Urges.EmoteIdle);
			onBeginChoreHandlerID = Subscribe(-1988963660, OnBeginChore);
		}

		private void OnBeginChore(object data)
		{
			Storage component = GetComponent<Storage>();
			if (component != null)
			{
				component.DropAll();
			}
		}

		protected override void OnCleanUp()
		{
			Unsubscribe(ref onBeginChoreHandlerID);
			base.OnCleanUp();
		}

		public void RefreshUserMenu()
		{
			Game.Instance.userMenu.Refresh(base.master.gameObject);
		}
	}

	public AliveStates alive;

	public State dead;

	public override void InitializeStates(out BaseState default_state)
	{
		default_state = root;
		root.ToggleStateMachine((Instance smi) => new DeathMonitor.Instance(smi.master, new DeathMonitor.Def())).Enter((Instance smi) =>
		{
			if (smi.HasTag(GameTags.Dead))
			{
				smi.GoTo(dead);
			}
			else
			{
				smi.GoTo(alive);
			}
		});
		alive.DefaultState(alive.normal).TagTransition(GameTags.Dead, dead).Toggle("Toggle Component Registration", (Instance smi) =>
		{
			ToggleRegistration(smi, register: true);
		}, (Instance smi) =>
		{
			ToggleRegistration(smi, register: false);
		});
		alive.normal.TagTransition(GameTags.Stored, alive.stored).Enter((Instance smi) =>
		{
			if (!smi.HasTag(GameTags.Robots.Models.FetchDrone))
			{
				smi.fallMonitor = new FallMonitor.Instance(smi.master, shouldPlayEmotes: false);
				smi.fallMonitor.StartSM();
			}
		}).Exit((Instance smi) =>
		{
			if (smi.fallMonitor != null)
			{
				smi.fallMonitor.StopSM("StoredRobotAI");
			}
		});
		alive.stored.PlayAnim("in_storage").TagTransition(GameTags.Stored, alive.normal, on_remove: true).ToggleBrain("stored")
			.Enter((Instance smi) =>
			{
				smi.GetComponent<Navigator>().Pause("stored");
			})
			.Exit((Instance smi) =>
			{
				smi.GetComponent<Navigator>().Unpause("unstored");
			});
		dead.ToggleBrain("dead").ToggleComponentIfFound<Deconstructable>().ToggleStateMachine((Instance smi) => new FallWhenDeadMonitor.Instance(smi.master))
			.Enter("RefreshUserMenu", (Instance smi) =>
			{
				smi.RefreshUserMenu();
			})
			.Enter("DropStorage", (Instance smi) =>
			{
				smi.GetComponent<Storage>().DropAll();
			})
			.Enter("Delete", DeleteOnDeath);
	}

	public static void DeleteOnDeath(Instance smi)
	{
		if (((Def)smi.def).DeleteOnDead)
		{
			smi.gameObject.DeleteObject();
		}
	}

	private static void ToggleRegistration(Instance smi, bool register)
	{
		if (register)
		{
			Components.LiveRobotsIdentities.Add(smi);
		}
		else
		{
			Components.LiveRobotsIdentities.Remove(smi);
		}
	}
}
