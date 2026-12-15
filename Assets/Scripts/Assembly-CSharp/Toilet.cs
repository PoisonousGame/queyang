using System;
using System.Collections.Generic;
using KSerialization;
using Klei.AI;
using STRINGS;
using UnityEngine;

public class Toilet : StateMachineComponent<Toilet.StatesInstance>, ISaveLoadable, IUsable, IGameObjectEffectDescriptor, IBasicBuilding
{
	[Serializable]
	public struct SpawnInfo
	{
		[HashedEnum]
		public SimHashes elementID;

		public float mass;

		public float interval;

		public SpawnInfo(SimHashes element_id, float mass, float interval)
		{
			elementID = element_id;
			this.mass = mass;
			this.interval = interval;
		}
	}

	public class StatesInstance : GameStateMachine<States, StatesInstance, Toilet, object>.GameInstance
	{
		public Chore cleanChore;

		public List<Chore> activeUseChores;

		public float monsterSpawnTime = 1200f;

		public bool IsCloggedWithGunk => base.sm.cloggedWithGunk.Get(this);

		public bool IsSoiled => base.master.FlushesUsed > 0;

		public StatesInstance(Toilet master)
			: base(master)
		{
			activeUseChores = new List<Chore>();
		}

		public int GetFlushesRemaining()
		{
			return base.master.maxFlushes - base.master.FlushesUsed;
		}

		public bool RequiresDirtDelivery()
		{
			if (base.master.storage.IsEmpty())
			{
				return true;
			}
			if (!base.master.storage.Has(GameTags.Dirt))
			{
				return true;
			}
			if (!(base.master.storage.GetAmountAvailable(GameTags.Dirt) >= base.master.manualdeliverykg.capacity) && !IsSoiled)
			{
				return true;
			}
			return false;
		}

		public float MassPerFlush()
		{
			return base.master.solidWastePerUse.mass;
		}

		public float DirtUsedPerFlush()
		{
			return base.master.dirtUsedPerFlush;
		}

		public bool IsToxicSandRemoved()
		{
			Tag tag = GameTagExtensions.Create(base.master.solidWastePerUse.elementID);
			return base.master.storage.FindFirst(tag) == null;
		}

		public void CreateCleanChore()
		{
			if (cleanChore != null)
			{
				cleanChore.Cancel("dupe");
			}
			ToiletWorkableClean component = base.master.GetComponent<ToiletWorkableClean>();
			component.SetIsCloggedByGunk(IsCloggedWithGunk);
			cleanChore = new WorkChore<ToiletWorkableClean>(Db.Get().ChoreTypes.CleanToilet, component, null, run_until_complete: true, OnCleanComplete, null, null, allow_in_red_alert: true, null, ignore_schedule_block: false, only_when_operational: true, null, is_preemptable: false, allow_in_context_menu: true, allow_prioritization: true, PriorityScreen.PriorityClass.basic, 5, ignore_building_assignment: true);
		}

		public void CancelCleanChore()
		{
			if (cleanChore != null)
			{
				cleanChore.Cancel("Cancelled");
				cleanChore = null;
			}
		}

		private void DropFromStorage(Tag tag)
		{
			ListPool<GameObject, Toilet>.PooledList pooledList = ListPool<GameObject, Toilet>.Allocate();
			base.master.storage.Find(tag, pooledList);
			foreach (GameObject item in pooledList)
			{
				base.master.storage.Drop(item);
			}
			pooledList.Recycle();
		}

		private void OnCleanComplete(Chore chore)
		{
			cleanChore = null;
			Tag tag = GameTagExtensions.Create(base.master.solidWastePerUse.elementID);
			Tag tag2 = ElementLoader.FindElementByHash(SimHashes.Dirt).tag;
			DropFromStorage(tag);
			DropFromStorage(tag2);
			base.sm.cloggedWithGunk.Set(value: false, this);
			base.master.meter.SetPositionPercent((float)base.master.FlushesUsed / (float)base.master.maxFlushes);
		}

		public void Flush()
		{
			WorkerBase worker = base.master.GetComponent<ToiletWorkableUse>().worker;
			base.master.Flush(worker);
		}

		public void FlushAll()
		{
			WorkerBase worker = base.master.GetComponent<ToiletWorkableUse>().worker;
			base.master.FlushMultiple(worker, base.master.maxFlushes - base.master.FlushesUsed);
		}

		public void FlushGunk()
		{
			base.sm.cloggedWithGunk.Set(value: true, this);
			Flush();
		}

		public HashedString[] GetCloggedAnimations()
		{
			if (IsCloggedWithGunk)
			{
				return GUNK_CLOGGED_ANIMS;
			}
			return FULL_ANIMS;
		}
	}

	public class States : GameStateMachine<States, StatesInstance, Toilet>
	{
		public class ReadyStates : State
		{
			public State idle;

			public State inuse;

			public State flush;
		}

		public State needsdirt;

		public State empty;

		public State notoperational;

		public State ready;

		public State earlyclean;

		public State earlyWaitingForClean;

		public State full;

		public State fullWaitingForClean;

		public State exit_full;

		public BoolParameter cloggedWithGunk;

		public IntParameter flushes = new IntParameter(0);

		public override void InitializeStates(out BaseState default_state)
		{
			default_state = needsdirt;
			base.serializable = SerializeType.ParamsOnly;
			root.PlayAnim("off").EventTransition(GameHashes.OnStorageChange, needsdirt, (StatesInstance smi) => smi.RequiresDirtDelivery()).EventTransition(GameHashes.OperationalChanged, notoperational, (StatesInstance smi) => !smi.Get<Operational>().IsOperational);
			needsdirt.Enter((StatesInstance smi) =>
			{
				if (smi.RequiresDirtDelivery())
				{
					smi.master.manualdeliverykg.RequestDelivery();
				}
			}).ToggleMainStatusItem(Db.Get().BuildingStatusItems.Unusable).EventTransition(GameHashes.OnStorageChange, ready, (StatesInstance smi) => !smi.RequiresDirtDelivery());
			ready.ParamTransition(flushes, full, (StatesInstance smi, int p) => smi.GetFlushesRemaining() <= 0).ParamTransition(flushes, earlyclean, (StatesInstance smi, int p) => smi.IsCloggedWithGunk).ToggleMainStatusItem(Db.Get().BuildingStatusItems.Toilet)
				.ToggleRecurringChore(CreateUrgentUseChore)
				.ToggleRecurringChore(CreateBreakUseChore)
				.ToggleTag(GameTags.Usable)
				.EventHandler(GameHashes.Flush, (StatesInstance smi, object data) =>
				{
					smi.Flush();
				})
				.EventHandler(GameHashes.FlushGunk, (StatesInstance smi, object data) =>
				{
					smi.FlushGunk();
				});
			earlyclean.PlayAnims(GetCloggedAnimations).OnAnimQueueComplete(earlyWaitingForClean);
			earlyWaitingForClean.Enter((StatesInstance smi) =>
			{
				smi.CreateCleanChore();
			}).Exit((StatesInstance smi) =>
			{
				smi.CancelCleanChore();
			}).ToggleStatusItem(Db.Get().BuildingStatusItems.ToiletNeedsEmptying)
				.ToggleMainStatusItem((StatesInstance smi) => (!smi.sm.cloggedWithGunk.Get(smi)) ? Db.Get().BuildingStatusItems.Unusable : Db.Get().BuildingStatusItems.UnusableGunked)
				.EventTransition(GameHashes.OnStorageChange, exit_full, (StatesInstance smi) => smi.IsToxicSandRemoved());
			full.PlayAnims(GetCloggedAnimations).OnAnimQueueComplete(fullWaitingForClean);
			fullWaitingForClean.Enter((StatesInstance smi) =>
			{
				smi.CreateCleanChore();
			}).Exit((StatesInstance smi) =>
			{
				smi.CancelCleanChore();
			}).ToggleStatusItem(Db.Get().BuildingStatusItems.ToiletNeedsEmptying)
				.ToggleMainStatusItem((StatesInstance smi) => (!smi.sm.cloggedWithGunk.Get(smi)) ? Db.Get().BuildingStatusItems.Unusable : Db.Get().BuildingStatusItems.UnusableGunked)
				.EventTransition(GameHashes.OnStorageChange, exit_full, (StatesInstance smi) => smi.IsToxicSandRemoved())
				.Enter((StatesInstance smi) =>
				{
					smi.Schedule(smi.monsterSpawnTime, delegate
					{
						smi.master.SpawnMonster();
					});
				});
			exit_full.PlayAnim((Func<StatesInstance, string>)GetUnclogedAnimation, KAnim.PlayMode.Once).OnAnimQueueComplete(empty).Exit(ClearCloggedByGunkFlag)
				.ScheduleGoTo(0.74f, empty);
			empty.PlayAnim("off").Enter("ClearFlushes", (StatesInstance smi) =>
			{
				smi.master.FlushesUsed = 0;
			}).GoTo(needsdirt);
			notoperational.EventTransition(GameHashes.OperationalChanged, needsdirt, (StatesInstance smi) => smi.Get<Operational>().IsOperational).ToggleMainStatusItem(Db.Get().BuildingStatusItems.Unusable);
		}

		private static void ClearCloggedByGunkFlag(StatesInstance smi)
		{
			smi.sm.cloggedWithGunk.Set(value: false, smi);
		}

		public static string GetUnclogedAnimation(StatesInstance smi)
		{
			if (!smi.sm.cloggedWithGunk.Get(smi))
			{
				return "full_pst";
			}
			return "full_gunk_pst";
		}

		public static HashedString[] GetCloggedAnimations(StatesInstance smi)
		{
			return smi.GetCloggedAnimations();
		}

		private Chore CreateUrgentUseChore(StatesInstance smi)
		{
			Chore chore = CreateUseChore(smi, Db.Get().ChoreTypes.Pee);
			chore.AddPrecondition(ChorePreconditions.instance.IsBladderFull);
			chore.AddPrecondition(ChorePreconditions.instance.NotCurrentlyPeeing);
			return chore;
		}

		private Chore CreateBreakUseChore(StatesInstance smi)
		{
			Chore chore = CreateUseChore(smi, Db.Get().ChoreTypes.BreakPee);
			chore.AddPrecondition(ChorePreconditions.instance.IsBladderNotFull);
			chore.AddPrecondition(ChorePreconditions.instance.IsScheduledTime, Db.Get().ScheduleBlockTypes.Hygiene);
			return chore;
		}

		private Chore CreateUseChore(StatesInstance smi, ChoreType choreType)
		{
			WorkChore<ToiletWorkableUse> workChore = new WorkChore<ToiletWorkableUse>(choreType, smi.master, null, run_until_complete: true, null, null, null, allow_in_red_alert: false, null, ignore_schedule_block: true, only_when_operational: true, null, is_preemptable: false, allow_in_context_menu: true, allow_prioritization: false, PriorityScreen.PriorityClass.personalNeeds, 5, ignore_building_assignment: false, add_to_daily_report: false);
			smi.activeUseChores.Add(workChore);
			workChore.onExit = (Action<Chore>)Delegate.Combine(workChore.onExit, (Action<Chore>)((Chore exiting_chore) =>
			{
				smi.activeUseChores.Remove(exiting_chore);
			}));
			workChore.AddPrecondition(ChorePreconditions.instance.IsPreferredAssignableOrUrgentBladder, smi.master.GetComponent<Assignable>());
			workChore.AddPrecondition(ChorePreconditions.instance.IsExclusivelyAvailableWithOtherChores, smi.activeUseChores);
			return workChore;
		}
	}

	private static readonly HashedString[] FULL_ANIMS = new HashedString[2] { "full_pre", "full" };

	private const string EXIT_FULL_ANIM_NAME = "full_pst";

	private const string EXIT_FULL_GUNK_ANIM_NAME = "full_gunk_pst";

	private static readonly HashedString[] GUNK_CLOGGED_ANIMS = new HashedString[2] { "full_gunk_pre", "full_gunk" };

	[SerializeField]
	public SpawnInfo solidWastePerUse;

	[SerializeField]
	public float solidWasteTemperature;

	[SerializeField]
	public SpawnInfo gasWasteWhenFull;

	[SerializeField]
	public int maxFlushes = 15;

	[SerializeField]
	public string diseaseId;

	[SerializeField]
	public int diseasePerFlush;

	[SerializeField]
	public int diseaseOnDupePerFlush;

	[SerializeField]
	public float dirtUsedPerFlush = 13f;

	[Serialize]
	public int _flushesUsed;

	private MeterController meter;

	[MyCmpReq]
	private Storage storage;

	[MyCmpReq]
	private ManualDeliveryKG manualdeliverykg;

	private static readonly EventSystem.IntraObjectHandler<Toilet> OnRefreshUserMenuDelegate = new EventSystem.IntraObjectHandler<Toilet>((Toilet component, object data) =>
	{
		component.OnRefreshUserMenu(data);
	});

	public int FlushesUsed
	{
		get
		{
			return _flushesUsed;
		}
		set
		{
			_flushesUsed = value;
			base.smi.sm.flushes.Set(value, base.smi);
		}
	}

	protected override void OnSpawn()
	{
		base.OnSpawn();
		Components.Toilets.Add(this);
		Components.BasicBuildings.Add(this);
		base.smi.StartSM();
		GetComponent<ToiletWorkableUse>().trackUses = true;
		meter = new MeterController(GetComponent<KBatchedAnimController>(), "meter_target", "meter", Meter.Offset.Behind, Grid.SceneLayer.NoLayer, "meter_target", "meter_arrow", "meter_scale");
		meter.SetPositionPercent((float)FlushesUsed / (float)maxFlushes);
		FlushesUsed = _flushesUsed;
		Subscribe(493375141, OnRefreshUserMenuDelegate);
	}

	protected override void OnCleanUp()
	{
		base.OnCleanUp();
		Components.BasicBuildings.Remove(this);
		Components.Toilets.Remove(this);
	}

	public bool IsUsable()
	{
		return base.smi.HasTag(GameTags.Usable);
	}

	public void Flush(WorkerBase worker)
	{
		FlushMultiple(worker, 1);
	}

	public void FlushMultiple(WorkerBase worker, int flushCount)
	{
		int b = maxFlushes - FlushesUsed;
		int num = Mathf.Min(flushCount, b);
		FlushesUsed += num;
		meter.SetPositionPercent((float)FlushesUsed / (float)maxFlushes);
		float aggregate_temperature = 0f;
		Tag tag = ElementLoader.FindElementByHash(SimHashes.Dirt).tag;
		storage.ConsumeAndGetDisease(tag, base.smi.DirtUsedPerFlush() * (float)num, out var amount_consumed, out var disease_info, out aggregate_temperature);
		byte index = Db.Get().Diseases.GetIndex(diseaseId);
		int num2 = diseasePerFlush * num;
		float mass = base.smi.MassPerFlush() + amount_consumed;
		GameObject gameObject = ElementLoader.FindElementByHash(solidWastePerUse.elementID).substance.SpawnResource(base.transform.GetPosition(), mass, solidWasteTemperature, index, num2, prevent_merge: true);
		gameObject.GetComponent<PrimaryElement>().AddDisease(disease_info.idx, disease_info.count, "Toilet.Flush");
		num2 += disease_info.count;
		storage.Store(gameObject);
		int num3 = diseaseOnDupePerFlush * num;
		worker.GetComponent<PrimaryElement>().AddDisease(index, num3, "Toilet.Flush");
		PopFXManager.Instance.SpawnFX(PopFXManager.Instance.sprite_Resource, string.Format(DUPLICANTS.DISEASES.ADDED_POPFX, Db.Get().Diseases[index].Name, num2 + num3), base.transform, Vector3.up);
		Tutorial.Instance.TutorialMessage(Tutorial.TutorialMessages.TM_LotsOfGerms);
	}

	private void OnRefreshUserMenu(object data)
	{
		if (base.smi.GetCurrentState() != base.smi.sm.full && base.smi.IsSoiled && base.smi.cleanChore == null)
		{
			Game.Instance.userMenu.AddButton(base.gameObject, new KIconButtonMenu.ButtonInfo("status_item_toilet_needs_emptying", UI.USERMENUACTIONS.CLEANTOILET.NAME, () =>
			{
				base.smi.GoTo(base.smi.sm.earlyclean);
			}, Action.NumActions, null, null, null, UI.USERMENUACTIONS.CLEANTOILET.TOOLTIP));
		}
	}

	private void SpawnMonster()
	{
		GameUtil.KInstantiate(Assets.GetPrefab(new Tag("Glom")), base.smi.transform.GetPosition(), Grid.SceneLayer.Creatures).SetActive(value: true);
	}

	public List<Descriptor> RequirementDescriptors()
	{
		List<Descriptor> list = new List<Descriptor>();
		string arg = GetComponent<ManualDeliveryKG>().RequestedItemTag.ProperName();
		float mass = base.smi.DirtUsedPerFlush();
		Descriptor item = default;
		item.SetupDescriptor(string.Format(UI.BUILDINGEFFECTS.ELEMENTCONSUMEDPERUSE, arg, GameUtil.GetFormattedMass(mass, GameUtil.TimeSlice.None, GameUtil.MetricMassFormat.UseThreshold, includeSuffix: true, "{0:0.##}")), string.Format(UI.BUILDINGEFFECTS.TOOLTIPS.ELEMENTCONSUMEDPERUSE, arg, GameUtil.GetFormattedMass(mass, GameUtil.TimeSlice.None, GameUtil.MetricMassFormat.UseThreshold, includeSuffix: true, "{0:0.##}")), Descriptor.DescriptorType.Requirement);
		list.Add(item);
		return list;
	}

	public List<Descriptor> EffectDescriptors()
	{
		List<Descriptor> list = new List<Descriptor>();
		string arg = ElementLoader.FindElementByHash(solidWastePerUse.elementID).tag.ProperName();
		float mass = base.smi.MassPerFlush() + base.smi.DirtUsedPerFlush();
		list.Add(new Descriptor(string.Format(UI.BUILDINGEFFECTS.ELEMENTEMITTED_TOILET, arg, GameUtil.GetFormattedMass(mass, GameUtil.TimeSlice.None, GameUtil.MetricMassFormat.UseThreshold, includeSuffix: true, "{0:0.##}"), GameUtil.GetFormattedTemperature(solidWasteTemperature)), string.Format(UI.BUILDINGEFFECTS.TOOLTIPS.ELEMENTEMITTED_TOILET, arg, GameUtil.GetFormattedMass(mass, GameUtil.TimeSlice.None, GameUtil.MetricMassFormat.UseThreshold, includeSuffix: true, "{0:0.##}"), GameUtil.GetFormattedTemperature(solidWasteTemperature))));
		Disease disease = Db.Get().Diseases.Get(diseaseId);
		int units = diseasePerFlush + diseaseOnDupePerFlush;
		list.Add(new Descriptor(string.Format(UI.BUILDINGEFFECTS.DISEASEEMITTEDPERUSE, disease.Name, GameUtil.GetFormattedDiseaseAmount(units)), string.Format(UI.BUILDINGEFFECTS.TOOLTIPS.DISEASEEMITTEDPERUSE, disease.Name, GameUtil.GetFormattedDiseaseAmount(units)), Descriptor.DescriptorType.DiseaseSource));
		return list;
	}

	public List<Descriptor> GetDescriptors(GameObject go)
	{
		List<Descriptor> list = new List<Descriptor>();
		list.AddRange(RequirementDescriptors());
		list.AddRange(EffectDescriptors());
		return list;
	}
}
