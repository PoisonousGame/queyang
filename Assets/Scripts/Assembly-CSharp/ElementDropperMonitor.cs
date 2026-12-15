using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ElementDropperMonitor : GameStateMachine<ElementDropperMonitor, ElementDropperMonitor.Instance, IStateMachineTarget, ElementDropperMonitor.Def>
{
	public class Def : BaseDef
	{
		public SimHashes dirtyEmitElement;

		public float dirtyProbabilityPercent;

		public float dirtyCellToTargetMass;

		public float dirtyMassPerDirty;

		public float dirtyMassReleaseOnDeath;

		public byte emitDiseaseIdx = byte.MaxValue;

		public float emitDiseasePerKg;
	}

	public new class Instance : GameInstance
	{
		private ulong cellChangeHandlerID;

		private static readonly Action<object> OnCellChangeDispatcher = (object obj) =>
		{
			Unsafe.As<Instance>(obj).OnCellChange();
		};

		public Instance(IStateMachineTarget master, Def def)
			: base(master, def)
		{
			cellChangeHandlerID = Singleton<CellChangeMonitor>.Instance.RegisterCellChangedHandler(base.transform, OnCellChangeDispatcher, this, "ElementDropperMonitor.Instance");
		}

		public override void StopSM(string reason)
		{
			base.StopSM(reason);
			Singleton<CellChangeMonitor>.Instance.UnregisterCellChangedHandler(ref cellChangeHandlerID);
		}

		private void OnCellChange()
		{
			base.sm.cellChangedSignal.Trigger(this);
		}

		public bool ShouldDropElement()
		{
			if (IsValidDropCell())
			{
				return UnityEngine.Random.Range(0f, 100f) < base.def.dirtyProbabilityPercent;
			}
			return false;
		}

		public void DropDeathElement()
		{
			DropElement(base.def.dirtyMassReleaseOnDeath, base.def.dirtyEmitElement, base.def.emitDiseaseIdx, Mathf.RoundToInt(base.def.dirtyMassReleaseOnDeath * base.def.dirtyMassPerDirty));
		}

		public void DropPeriodicElement()
		{
			DropElement(base.def.dirtyMassPerDirty, base.def.dirtyEmitElement, base.def.emitDiseaseIdx, Mathf.RoundToInt(base.def.emitDiseasePerKg * base.def.dirtyMassPerDirty));
		}

		public void DropElement(float mass, SimHashes element_id, byte disease_idx, int disease_count)
		{
			if (!(mass <= 0f))
			{
				Element element = ElementLoader.FindElementByHash(element_id);
				float temperature = GetComponent<PrimaryElement>().Temperature;
				if (element.IsGas || element.IsLiquid)
				{
					SimMessages.AddRemoveSubstance(Grid.PosToCell(base.transform.GetPosition()), element_id, CellEventLogger.Instance.ElementConsumerSimUpdate, mass, temperature, disease_idx, disease_count);
				}
				else if (element.IsSolid)
				{
					element.substance.SpawnResource(base.transform.GetPosition() + new Vector3(0f, 0.5f, 0f), mass, temperature, disease_idx, disease_count, prevent_merge: false, forceTemperature: true);
				}
				PopFXManager.Instance.SpawnFX(PopFXManager.Instance.sprite_Resource, element.name, base.gameObject.transform);
			}
		}

		public bool IsValidDropCell()
		{
			int num = Grid.PosToCell(base.transform.GetPosition());
			if (!Grid.IsValidCell(num))
			{
				return false;
			}
			if (!Grid.IsGas(num))
			{
				return false;
			}
			if (Grid.Mass[num] > 1f)
			{
				return false;
			}
			return true;
		}
	}

	public State satisfied;

	public State readytodrop;

	public Signal cellChangedSignal;

	public override void InitializeStates(out BaseState default_state)
	{
		default_state = satisfied;
		root.EventHandler(GameHashes.DeathAnimComplete, (Instance smi) =>
		{
			smi.DropDeathElement();
		});
		satisfied.OnSignal(cellChangedSignal, readytodrop, (Instance smi, SignalParameter param) => smi.ShouldDropElement());
		readytodrop.ToggleBehaviour(GameTags.Creatures.WantsToDropElements, (Instance smi) => true, (Instance smi) =>
		{
			smi.GoTo(satisfied);
		}).EventHandler(GameHashes.ObjectMovementStateChanged, (Instance smi, object d) =>
		{
			if (Boxed<GameHashes>.Unbox(d) == GameHashes.ObjectMovementWakeUp)
			{
				smi.GoTo(satisfied);
			}
		});
	}
}
