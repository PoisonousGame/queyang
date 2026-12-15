using System.Collections.Generic;
using UnityEngine;

public class CircuitManager
{
	private struct CircuitInfo
	{
		public List<Generator> generators;

		public List<IEnergyConsumer> consumers;

		public List<Battery> batteries;

		public List<Battery> inputTransformers;

		public List<Generator> outputTransformers;

		public List<WireUtilityNetworkLink>[] bridgeGroups;

		public float minBatteryPercentFull;

		public float wattsUsed;
	}

	public enum ConnectionStatus
	{
		NotConnected = 0,
		Unpowered = 1,
		Powered = 2
	}

	public const ushort INVALID_ID = ushort.MaxValue;

	private const int SimUpdateSortKey = 1000;

	private const float MIN_POWERED_THRESHOLD = 0.01f;

	private bool dirty = true;

	private HashSet<Generator> generators = new HashSet<Generator>();

	private HashSet<IEnergyConsumer> consumers = new HashSet<IEnergyConsumer>();

	private HashSet<WireUtilityNetworkLink> bridges = new HashSet<WireUtilityNetworkLink>();

	private float elapsedTime;

	private List<CircuitInfo> circuitInfo = new List<CircuitInfo>();

	private List<IEnergyConsumer> consumersShadow = new List<IEnergyConsumer>();

	private List<Generator> activeGenerators = new List<Generator>();

	public void Connect(Generator generator)
	{
		if (!Game.IsQuitting())
		{
			generators.Add(generator);
			dirty = true;
		}
	}

	public void Disconnect(Generator generator)
	{
		if (!Game.IsQuitting())
		{
			generators.Remove(generator);
			dirty = true;
		}
	}

	public void Connect(IEnergyConsumer consumer)
	{
		if (!Game.IsQuitting())
		{
			consumers.Add(consumer);
			dirty = true;
		}
	}

	public void Disconnect(IEnergyConsumer consumer, bool isDestroy)
	{
		if (!Game.IsQuitting())
		{
			consumers.Remove(consumer);
			if (!isDestroy)
			{
				consumer.SetConnectionStatus(ConnectionStatus.NotConnected);
			}
			dirty = true;
		}
	}

	public void Connect(WireUtilityNetworkLink bridge)
	{
		bridges.Add(bridge);
		dirty = true;
	}

	public void Disconnect(WireUtilityNetworkLink bridge)
	{
		bridges.Remove(bridge);
		dirty = true;
	}

	public float GetPowerDraw(ushort circuitID, Generator generator)
	{
		if (circuitID < circuitInfo.Count)
		{
			CircuitInfo value = circuitInfo[circuitID];
			circuitInfo[circuitID] = value;
			circuitInfo[circuitID] = value;
		}
		return 0f;
	}

	public ushort GetCircuitID(int cell)
	{
		return (ushort)(Game.Instance.electricalConduitSystem.GetNetworkForCell(cell)?.id ?? 65535);
	}

	public ushort GetVirtualCircuitID(object virtualKey)
	{
		return (ushort)(Game.Instance.electricalConduitSystem.GetNetworkForVirtualKey(virtualKey)?.id ?? 65535);
	}

	public ushort GetCircuitID(ICircuitConnected ent)
	{
		if (!ent.IsVirtual)
		{
			return GetCircuitID(ent.PowerCell);
		}
		return GetVirtualCircuitID(ent.VirtualCircuitKey);
	}

	public void Sim200msFirst(float dt)
	{
		Refresh(dt);
	}

	public void RenderEveryTick(float dt)
	{
		Refresh(dt);
	}

	private void Refresh(float dt)
	{
		UtilityNetworkManager<ElectricalUtilityNetwork, Wire> electricalConduitSystem = Game.Instance.electricalConduitSystem;
		if (!electricalConduitSystem.IsDirty && !dirty)
		{
			return;
		}
		electricalConduitSystem.Update();
		IList<UtilityNetwork> networks = electricalConduitSystem.GetNetworks();
		while (circuitInfo.Count < networks.Count)
		{
			CircuitInfo item = new CircuitInfo
			{
				generators = new List<Generator>(),
				consumers = new List<IEnergyConsumer>(),
				batteries = new List<Battery>(),
				inputTransformers = new List<Battery>(),
				outputTransformers = new List<Generator>()
			};
			item.bridgeGroups = new List<WireUtilityNetworkLink>[6];
			for (int i = 0; i < item.bridgeGroups.Length; i++)
			{
				item.bridgeGroups[i] = new List<WireUtilityNetworkLink>();
			}
			circuitInfo.Add(item);
		}
		Rebuild();
	}

	public void Rebuild()
	{
		for (int i = 0; i < circuitInfo.Count; i++)
		{
			CircuitInfo value = circuitInfo[i];
			value.generators.Clear();
			value.consumers.Clear();
			value.batteries.Clear();
			value.inputTransformers.Clear();
			value.outputTransformers.Clear();
			value.minBatteryPercentFull = 1f;
			for (int j = 0; j < value.bridgeGroups.Length; j++)
			{
				value.bridgeGroups[j].Clear();
			}
			value.wattsUsed = -1f;
			circuitInfo[i] = value;
		}
		consumersShadow.AddRange(consumers);
		List<IEnergyConsumer>.Enumerator enumerator = consumersShadow.GetEnumerator();
		while (enumerator.MoveNext())
		{
			IEnergyConsumer current = enumerator.Current;
			ushort circuitID = GetCircuitID(current);
			if (circuitID == ushort.MaxValue)
			{
				continue;
			}
			Battery battery = current as Battery;
			if (battery != null)
			{
				CircuitInfo value2 = circuitInfo[circuitID];
				if (battery.powerTransformer != null)
				{
					value2.inputTransformers.Add(battery);
				}
				else
				{
					value2.batteries.Add(battery);
					value2.minBatteryPercentFull = Mathf.Min(circuitInfo[circuitID].minBatteryPercentFull, battery.PercentFull);
				}
				circuitInfo[circuitID] = value2;
			}
			else
			{
				circuitInfo[circuitID].consumers.Add(current);
			}
		}
		consumersShadow.Clear();
		for (int k = 0; k < circuitInfo.Count; k++)
		{
			circuitInfo[k].consumers.Sort((IEnergyConsumer a, IEnergyConsumer b) => a.WattsNeededWhenActive.CompareTo(b.WattsNeededWhenActive));
		}
		HashSet<Generator>.Enumerator enumerator2 = generators.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			Generator current2 = enumerator2.Current;
			ushort circuitID2 = GetCircuitID(current2);
			if (circuitID2 != ushort.MaxValue)
			{
				if (current2.GetType() == typeof(PowerTransformer))
				{
					circuitInfo[circuitID2].outputTransformers.Add(current2);
				}
				else
				{
					circuitInfo[circuitID2].generators.Add(current2);
				}
			}
		}
		HashSet<WireUtilityNetworkLink>.Enumerator enumerator3 = bridges.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			WireUtilityNetworkLink current3 = enumerator3.Current;
			ushort circuitID3 = GetCircuitID(current3);
			if (circuitID3 != ushort.MaxValue)
			{
				Wire.WattageRating maxWattageRating = current3.GetMaxWattageRating();
				circuitInfo[circuitID3].bridgeGroups[(int)maxWattageRating].Add(current3);
			}
		}
		dirty = false;
	}

	private float GetBatteryJoulesAvailable(List<Battery> batteries, out int num_powered)
	{
		float result = 0f;
		num_powered = 0;
		for (int i = 0; i < batteries.Count; i++)
		{
			if (batteries[i].JoulesAvailable > 0f)
			{
				result = batteries[i].JoulesAvailable;
				num_powered = batteries.Count - i;
				break;
			}
		}
		return result;
	}

	public void Sim200msLast(float dt)
	{
		elapsedTime += dt;
		if (elapsedTime < 0.2f)
		{
			return;
		}
		elapsedTime -= 0.2f;
		for (int i = 0; i < circuitInfo.Count; i++)
		{
			CircuitInfo value = circuitInfo[i];
			value.wattsUsed = 0f;
			activeGenerators.Clear();
			List<Generator> list = value.generators;
			List<IEnergyConsumer> list2 = value.consumers;
			List<Battery> batteries = value.batteries;
			List<Generator> outputTransformers = value.outputTransformers;
			batteries.Sort((Battery a, Battery b) => a.JoulesAvailable.CompareTo(b.JoulesAvailable));
			bool flag = false;
			bool flag2 = list.Count > 0;
			for (int num = 0; num < list.Count; num++)
			{
				Generator generator = list[num];
				if (generator.JoulesAvailable > 0f)
				{
					flag = true;
					activeGenerators.Add(generator);
				}
			}
			activeGenerators.Sort((Generator a, Generator b) => a.JoulesAvailable.CompareTo(b.JoulesAvailable));
			if (!flag)
			{
				for (int num2 = 0; num2 < outputTransformers.Count; num2++)
				{
					if (outputTransformers[num2].JoulesAvailable > 0f)
					{
						flag = true;
					}
				}
			}
			float num3 = 1f;
			for (int num4 = 0; num4 < batteries.Count; num4++)
			{
				Battery battery = batteries[num4];
				if (battery.JoulesAvailable > 0f)
				{
					flag = true;
				}
				num3 = Mathf.Min(num3, battery.PercentFull);
			}
			for (int num5 = 0; num5 < value.inputTransformers.Count; num5++)
			{
				Battery battery2 = value.inputTransformers[num5];
				num3 = Mathf.Min(num3, battery2.PercentFull);
			}
			value.minBatteryPercentFull = num3;
			if (flag)
			{
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					IEnergyConsumer energyConsumer = list2[num6];
					float num7 = energyConsumer.WattsUsed * 0.2f;
					if (num7 > 0f)
					{
						bool flag3 = false;
						for (int num8 = 0; num8 < activeGenerators.Count; num8++)
						{
							Generator g = activeGenerators[num8];
							num7 = PowerFromGenerator(num7, g, energyConsumer);
							if (num7 <= 0f)
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							for (int num9 = 0; num9 < outputTransformers.Count; num9++)
							{
								Generator g2 = outputTransformers[num9];
								num7 = PowerFromGenerator(num7, g2, energyConsumer);
								if (num7 <= 0f)
								{
									flag3 = true;
									break;
								}
							}
						}
						if (!flag3)
						{
							num7 = PowerFromBatteries(num7, batteries, energyConsumer);
							flag3 = num7 <= 0.01f;
						}
						if (flag3)
						{
							value.wattsUsed += energyConsumer.WattsUsed;
						}
						else
						{
							value.wattsUsed += energyConsumer.WattsUsed - num7 / 0.2f;
						}
						energyConsumer.SetConnectionStatus((!flag3) ? ConnectionStatus.Unpowered : ConnectionStatus.Powered);
					}
					else
					{
						energyConsumer.SetConnectionStatus((!flag) ? ConnectionStatus.Unpowered : ConnectionStatus.Powered);
					}
				}
			}
			else if (flag2)
			{
				for (int num10 = 0; num10 < list2.Count; num10++)
				{
					list2[num10].SetConnectionStatus(ConnectionStatus.Unpowered);
				}
			}
			else
			{
				for (int num11 = 0; num11 < list2.Count; num11++)
				{
					list2[num11].SetConnectionStatus(ConnectionStatus.NotConnected);
				}
			}
			circuitInfo[i] = value;
		}
		for (int num12 = 0; num12 < circuitInfo.Count; num12++)
		{
			CircuitInfo value2 = circuitInfo[num12];
			value2.batteries.Sort((Battery a, Battery b) => (a.Capacity - a.JoulesAvailable).CompareTo(b.Capacity - b.JoulesAvailable));
			value2.inputTransformers.Sort((Battery a, Battery b) => (a.Capacity - a.JoulesAvailable).CompareTo(b.Capacity - b.JoulesAvailable));
			value2.generators.Sort((Generator a, Generator b) => a.JoulesAvailable.CompareTo(b.JoulesAvailable));
			float joules_used = 0f;
			ChargeTransformers(value2.inputTransformers, value2.generators, ref joules_used);
			ChargeTransformers(value2.inputTransformers, value2.outputTransformers, ref joules_used);
			float joules_used2 = 0f;
			ChargeBatteries(value2.batteries, value2.generators, ref joules_used2);
			ChargeBatteries(value2.batteries, value2.outputTransformers, ref joules_used2);
			value2.minBatteryPercentFull = 1f;
			for (int num13 = 0; num13 < value2.batteries.Count; num13++)
			{
				float percentFull = value2.batteries[num13].PercentFull;
				if (percentFull < value2.minBatteryPercentFull)
				{
					value2.minBatteryPercentFull = percentFull;
				}
			}
			for (int num14 = 0; num14 < value2.inputTransformers.Count; num14++)
			{
				float percentFull2 = value2.inputTransformers[num14].PercentFull;
				if (percentFull2 < value2.minBatteryPercentFull)
				{
					value2.minBatteryPercentFull = percentFull2;
				}
			}
			value2.wattsUsed += joules_used / 0.2f;
			circuitInfo[num12] = value2;
		}
		for (int num15 = 0; num15 < circuitInfo.Count; num15++)
		{
			CircuitInfo value3 = circuitInfo[num15];
			value3.batteries.Sort((Battery a, Battery b) => a.JoulesAvailable.CompareTo(b.JoulesAvailable));
			float joules_used3 = 0f;
			ChargeTransformers(value3.inputTransformers, value3.batteries, ref joules_used3);
			value3.wattsUsed += joules_used3 / 0.2f;
			circuitInfo[num15] = value3;
		}
		for (int num16 = 0; num16 < circuitInfo.Count; num16++)
		{
			CircuitInfo value4 = circuitInfo[num16];
			bool is_connected_to_something_useful = value4.generators.Count + value4.consumers.Count + value4.outputTransformers.Count > 0;
			UpdateBatteryConnectionStatus(value4.batteries, is_connected_to_something_useful, num16);
			bool flag4 = value4.generators.Count > 0 || value4.outputTransformers.Count > 0;
			if (!flag4)
			{
				foreach (Battery battery3 in value4.batteries)
				{
					if (battery3.JoulesAvailable > 0f)
					{
						flag4 = true;
						break;
					}
				}
			}
			UpdateBatteryConnectionStatus(value4.inputTransformers, flag4, num16);
			circuitInfo[num16] = value4;
		}
		for (int num17 = 0; num17 < circuitInfo.Count; num17++)
		{
			CheckCircuitOverloaded(0.2f, num17, circuitInfo[num17].wattsUsed);
		}
	}

	private float PowerFromBatteries(float joules_needed, List<Battery> batteries, IEnergyConsumer c)
	{
		int num_powered;
		do
		{
			float num = GetBatteryJoulesAvailable(batteries, out num_powered) * (float)num_powered;
			float num2 = ((num < joules_needed) ? num : joules_needed);
			joules_needed -= num2;
			ReportManager.Instance.ReportValue(ReportManager.ReportType.EnergyCreated, 0f - num2, c.Name);
			float joules = num2 / (float)num_powered;
			for (int i = batteries.Count - num_powered; i < batteries.Count; i++)
			{
				batteries[i].ConsumeEnergy(joules);
			}
		}
		while (joules_needed >= 0.01f && num_powered > 0);
		return joules_needed;
	}

	private float PowerFromGenerator(float joules_needed, Generator g, IEnergyConsumer c)
	{
		float num = Mathf.Min(g.JoulesAvailable, joules_needed);
		joules_needed -= num;
		g.ApplyDeltaJoules(0f - num);
		ReportManager.Instance.ReportValue(ReportManager.ReportType.EnergyCreated, 0f - num, c.Name);
		return joules_needed;
	}

	private void ChargeBatteries(List<Battery> sink_batteries, List<Generator> source_generators, ref float joules_used)
	{
		if (sink_batteries.Count == 0)
		{
			return;
		}
		foreach (Generator source_generator in source_generators)
		{
			for (bool flag = true; flag && source_generator.JoulesAvailable >= 1f; flag = ChargeBatteriesFromGenerator(sink_batteries, source_generator, ref joules_used))
			{
			}
		}
	}

	private bool ChargeBatteriesFromGenerator(List<Battery> sink_batteries, Generator source_generator, ref float joules_used)
	{
		float num = source_generator.JoulesAvailable;
		float num2 = 0f;
		for (int i = 0; i < sink_batteries.Count; i++)
		{
			Battery battery = sink_batteries[i];
			if (battery != null && source_generator != null && battery.gameObject != source_generator.gameObject)
			{
				float num3 = battery.Capacity - battery.JoulesAvailable;
				if (num3 > 0f)
				{
					float num4 = Mathf.Min(num3, num / (float)(sink_batteries.Count - i));
					battery.AddEnergy(num4);
					num -= num4;
					num2 += num4;
				}
			}
		}
		if (num2 > 0f)
		{
			source_generator.ApplyDeltaJoules(0f - num2);
			joules_used += num2;
			return true;
		}
		return false;
	}

	private void UpdateBatteryConnectionStatus(List<Battery> batteries, bool is_connected_to_something_useful, int circuit_id)
	{
		foreach (Battery battery in batteries)
		{
			if (!(battery == null))
			{
				if (battery.powerTransformer == null)
				{
					battery.SetConnectionStatus(is_connected_to_something_useful ? ConnectionStatus.Powered : ConnectionStatus.NotConnected);
				}
				else if (GetCircuitID(battery) == circuit_id)
				{
					battery.SetConnectionStatus((!is_connected_to_something_useful) ? ConnectionStatus.Unpowered : ConnectionStatus.Powered);
				}
			}
		}
	}

	private void ChargeTransformer<T>(Battery sink_transformer, List<T> source_energy_producers, ref float joules_used) where T : IEnergyProducer
	{
		if (source_energy_producers.Count <= 0)
		{
			return;
		}
		float num = Mathf.Min(sink_transformer.Capacity - sink_transformer.JoulesAvailable, sink_transformer.ChargeCapacity);
		if (num <= 0f)
		{
			return;
		}
		float num2 = num;
		float num3 = 0f;
		for (int i = 0; i < source_energy_producers.Count; i++)
		{
			T val = source_energy_producers[i];
			if (val.JoulesAvailable > 0f)
			{
				float num4 = Mathf.Min(val.JoulesAvailable, num2 / (float)(source_energy_producers.Count - i));
				val.ConsumeEnergy(num4);
				num2 -= num4;
				num3 += num4;
			}
		}
		sink_transformer.AddEnergy(num3);
		joules_used += num3;
	}

	private void ChargeTransformers<T>(List<Battery> sink_transformers, List<T> source_energy_producers, ref float joules_used) where T : IEnergyProducer
	{
		foreach (Battery sink_transformer in sink_transformers)
		{
			ChargeTransformer(sink_transformer, source_energy_producers, ref joules_used);
		}
	}

	private void CheckCircuitOverloaded(float dt, int id, float watts_used)
	{
		UtilityNetwork networkByID = Game.Instance.electricalConduitSystem.GetNetworkByID(id);
		if (networkByID != null)
		{
			((ElectricalUtilityNetwork)networkByID)?.UpdateOverloadTime(dt, watts_used, circuitInfo[id].bridgeGroups);
		}
	}

	public float GetWattsUsedByCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return -1f;
		}
		return circuitInfo[circuitID].wattsUsed;
	}

	public float GetWattsNeededWhenActive(ushort originCircuitId)
	{
		if (originCircuitId == ushort.MaxValue)
		{
			return -1f;
		}
		HashSet<ushort> hashSet = new HashSet<ushort>();
		HashSet<ushort> hashSet2 = new HashSet<ushort>();
		HashSet<ushort> hashSet3 = new HashSet<ushort>();
		hashSet2.Add(originCircuitId);
		int num = 0;
		while (hashSet2.Count > 0)
		{
			num++;
			if (num > 100)
			{
				break;
			}
			foreach (ushort item in hashSet2)
			{
				if (item < 0 || item >= circuitInfo.Count)
				{
					continue;
				}
				foreach (Battery inputTransformer in circuitInfo[item].inputTransformers)
				{
					ushort circuitID = inputTransformer.powerTransformer.CircuitID;
					if (inputTransformer.powerTransformer.CircuitID != ushort.MaxValue)
					{
						hashSet3.Add(circuitID);
					}
				}
				hashSet.Add(item);
			}
			hashSet2.Clear();
			foreach (ushort item2 in hashSet3)
			{
				if (!hashSet.Contains(item2))
				{
					hashSet2.Add(item2);
				}
			}
			hashSet3.Clear();
		}
		Dictionary<ushort, float> dictionary = new Dictionary<ushort, float>();
		foreach (ushort item3 in hashSet)
		{
			if (item3 < 0 || item3 >= circuitInfo.Count)
			{
				continue;
			}
			float num2 = 0f;
			foreach (IEnergyConsumer consumer in circuitInfo[item3].consumers)
			{
				num2 += consumer.WattsNeededWhenActive;
			}
			dictionary.Add(item3, num2);
		}
		Dictionary<ushort, float> dictionary2 = new Dictionary<ushort, float>();
		foreach (Battery inputTransformer2 in circuitInfo[originCircuitId].inputTransformers)
		{
			dictionary.TryGetValue(inputTransformer2.powerTransformer.CircuitID, out var value);
			float b = Mathf.Min(inputTransformer2.powerTransformer.WattageRating, value);
			dictionary2.TryGetValue(inputTransformer2.powerTransformer.CircuitID, out var value2);
			dictionary2[inputTransformer2.powerTransformer.CircuitID] = Mathf.Max(value2, b);
		}
		dictionary.TryGetValue(originCircuitId, out var value3);
		foreach (var (_, num5) in dictionary2)
		{
			value3 += num5;
		}
		return value3;
	}

	public float GetWattsGeneratedByCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return -1f;
		}
		float num = 0f;
		foreach (Generator generator in circuitInfo[circuitID].generators)
		{
			if (!(generator == null) && generator.IsProducingPower())
			{
				num += generator.WattageRating;
			}
		}
		return num;
	}

	public float GetPotentialWattsGeneratedByCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return -1f;
		}
		float num = 0f;
		foreach (Generator generator in circuitInfo[circuitID].generators)
		{
			num += generator.WattageRating;
		}
		return num;
	}

	public float GetJoulesAvailableOnCircuit(ushort circuitID)
	{
		int num_powered;
		return GetBatteryJoulesAvailable(GetBatteriesOnCircuit(circuitID), out num_powered) * (float)num_powered;
	}

	public List<Generator> GetGeneratorsOnCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return null;
		}
		return circuitInfo[circuitID].generators;
	}

	public List<IEnergyConsumer> GetConsumersOnCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return null;
		}
		return circuitInfo[circuitID].consumers;
	}

	public List<Battery> GetTransformersOnCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return null;
		}
		return circuitInfo[circuitID].inputTransformers;
	}

	public List<Battery> GetBatteriesOnCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return null;
		}
		return circuitInfo[circuitID].batteries;
	}

	public float GetMinBatteryPercentFullOnCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return 0f;
		}
		return circuitInfo[circuitID].minBatteryPercentFull;
	}

	public bool HasBatteries(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return false;
		}
		return circuitInfo[circuitID].batteries.Count + circuitInfo[circuitID].inputTransformers.Count > 0;
	}

	public bool HasGenerators(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return false;
		}
		return circuitInfo[circuitID].generators.Count + circuitInfo[circuitID].outputTransformers.Count > 0;
	}

	public bool HasGenerators()
	{
		return generators.Count > 0;
	}

	public bool HasConsumers(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return false;
		}
		return circuitInfo[circuitID].consumers.Count > 0;
	}

	public float GetMaxSafeWattageForCircuit(ushort circuitID)
	{
		if (circuitID == ushort.MaxValue)
		{
			return 0f;
		}
		if (!(Game.Instance.electricalConduitSystem.GetNetworkByID(circuitID) is ElectricalUtilityNetwork electricalUtilityNetwork))
		{
			return 0f;
		}
		return electricalUtilityNetwork.GetMaxSafeWattage(circuitInfo[circuitID].bridgeGroups);
	}
}
