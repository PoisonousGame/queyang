using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Components
{
	public class Cmps<T> : ICollection, IEnumerable, IEnumerable<T>
	{
		private Dictionary<T, HandleVector<int>.Handle> table;

		private KCompactedVector<T> items;

		public List<T> Items => items.GetDataList();

		public int Count => items.Count;

		public T this[int idx] => Items[idx];

		public bool IsSynchronized
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public object SyncRoot
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public event Action<T> OnAdd;

		public event Action<T> OnRemove;

		public Cmps()
		{
			App.OnPreLoadScene = (System.Action)Delegate.Combine(App.OnPreLoadScene, new System.Action(Clear));
			items = new KCompactedVector<T>();
			table = new Dictionary<T, HandleVector<int>.Handle>();
		}

		private void Clear()
		{
			items.Clear();
			table.Clear();
			OnAdd = null;
			OnRemove = null;
		}

		public void Add(T cmp)
		{
			HandleVector<int>.Handle value = items.Allocate(cmp);
			table[cmp] = value;
			if (OnAdd != null)
			{
				OnAdd(cmp);
			}
		}

		public void Remove(T cmp)
		{
			HandleVector<int>.Handle value = HandleVector<int>.InvalidHandle;
			if (table.TryGetValue(cmp, out value))
			{
				table.Remove(cmp);
				items.Free(value);
				if (OnRemove != null)
				{
					OnRemove(cmp);
				}
			}
		}

		public void Register(Action<T> on_add, Action<T> on_remove)
		{
			OnAdd += on_add;
			OnRemove += on_remove;
			foreach (T item in Items)
			{
				OnAdd(item);
			}
		}

		public void Unregister(Action<T> on_add, Action<T> on_remove)
		{
			OnAdd -= on_add;
			OnRemove -= on_remove;
		}

		public List<T> GetWorldItems(int worldId, bool checkChildWorlds = false)
		{
			if (ClusterManager.Instance.worldCount == 1)
			{
				return Items;
			}
			ICollection<int> otherWorldIds = null;
			if (checkChildWorlds)
			{
				WorldContainer world = ClusterManager.Instance.GetWorld(worldId);
				if (world != null)
				{
					otherWorldIds = world.GetChildWorldIds();
				}
			}
			return GetWorldItems(worldId, otherWorldIds, null);
		}

		public List<T> GetWorldItems(int worldId, bool checkChildWorlds, Func<T, bool> filter)
		{
			ICollection<int> otherWorldIds = null;
			if (checkChildWorlds)
			{
				WorldContainer world = ClusterManager.Instance.GetWorld(worldId);
				if (world != null)
				{
					otherWorldIds = world.GetChildWorldIds();
				}
			}
			return GetWorldItems(worldId, otherWorldIds, filter);
		}

		public List<T> GetWorldItems(int worldId, ICollection<int> otherWorldIds, Func<T, bool> filter)
		{
			List<T> list = new List<T>();
			for (int i = 0; i < Items.Count; i++)
			{
				T val = Items[i];
				int myWorldId = (val as KMonoBehaviour).GetMyWorldId();
				bool flag = worldId == myWorldId;
				if (!flag && otherWorldIds != null && otherWorldIds.Contains(myWorldId))
				{
					flag = true;
				}
				if (flag && filter != null)
				{
					flag = filter(val);
				}
				if (flag)
				{
					list.Add(val);
				}
			}
			return list;
		}

		public IEnumerable<T> WorldItemsEnumerate(int worldId, bool checkChildWorlds = false)
		{
			ICollection<int> otherWorldIds = null;
			if (checkChildWorlds)
			{
				otherWorldIds = ClusterManager.Instance.GetWorld(worldId).GetChildWorldIds();
			}
			return WorldItemsEnumerate(worldId, otherWorldIds);
		}

		public IEnumerable<T> WorldItemsEnumerate(int worldId, ICollection<int> otherWorldIds = null)
		{
			for (int index = 0; index < Items.Count; index++)
			{
				T val = Items[index];
				int myWorldId = (val as KMonoBehaviour).GetMyWorldId();
				if (myWorldId == worldId || (otherWorldIds != null && otherWorldIds.Contains(myWorldId)))
				{
					yield return val;
				}
			}
		}

		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return items.GetEnumerator();
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return items.GetEnumerator();
		}

		public IEnumerator GetEnumerator()
		{
			return items.GetEnumerator();
		}
	}

	public class CmpsByWorld<T>
	{
		private Dictionary<int, Cmps<T>> m_CmpsByWorld;

		public int GlobalCount
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<int, Cmps<T>> item in m_CmpsByWorld)
				{
					num += item.Value.Count;
				}
				return num;
			}
		}

		public CmpsByWorld()
		{
			App.OnPreLoadScene = (System.Action)Delegate.Combine(App.OnPreLoadScene, new System.Action(Clear));
			m_CmpsByWorld = new Dictionary<int, Cmps<T>>();
		}

		public void Clear()
		{
			m_CmpsByWorld.Clear();
		}

		public Cmps<T> CreateOrGetCmps(int worldId)
		{
			if (!m_CmpsByWorld.TryGetValue(worldId, out var value))
			{
				value = new Cmps<T>();
				m_CmpsByWorld[worldId] = value;
			}
			return value;
		}

		public void Add(int worldId, T cmp)
		{
			DebugUtil.DevAssertArgs(worldId != -1, "CmpsByWorld tried to add a component to an invalid world. Did you call this during a state machine's constructor instead of StartSM? ", cmp);
			CreateOrGetCmps(worldId).Add(cmp);
		}

		public void Remove(int worldId, T cmp)
		{
			CreateOrGetCmps(worldId).Remove(cmp);
		}

		public void Register(int worldId, Action<T> on_add, Action<T> on_remove)
		{
			CreateOrGetCmps(worldId).Register(on_add, on_remove);
		}

		public void Unregister(int worldId, Action<T> on_add, Action<T> on_remove)
		{
			CreateOrGetCmps(worldId).Unregister(on_add, on_remove);
		}

		public List<T> GetItems(int worldId)
		{
			return CreateOrGetCmps(worldId).Items;
		}

		public Dictionary<int, Cmps<T>>.KeyCollection GetWorldsIds()
		{
			return m_CmpsByWorld.Keys;
		}

		public int CountWorldItems(int worldId, bool includeChildren = false)
		{
			int num = GetItems(worldId).Count;
			if (includeChildren)
			{
				foreach (int childWorldId in ClusterManager.Instance.GetWorld(worldId).GetChildWorldIds())
				{
					num += GetItems(childWorldId).Count;
				}
			}
			return num;
		}

		public IEnumerable<T> WorldItemsEnumerate(int worldId, bool checkChildWorlds = false)
		{
			ICollection<int> otherWorldIds = null;
			if (checkChildWorlds)
			{
				otherWorldIds = ClusterManager.Instance.GetWorld(worldId).GetChildWorldIds();
			}
			return WorldItemsEnumerate(worldId, otherWorldIds);
		}

		public IEnumerable<T> WorldItemsEnumerate(int worldId, ICollection<int> otherWorldIds = null)
		{
			List<T> items = GetItems(worldId);
			for (int index = 0; index < items.Count; index++)
			{
				yield return items[index];
			}
			if (otherWorldIds == null)
			{
				yield break;
			}
			foreach (int otherWorldId in otherWorldIds)
			{
				items = GetItems(otherWorldId);
				for (int index = 0; index < items.Count; index++)
				{
					yield return items[index];
				}
			}
		}
	}

	public static Cmps<RobotAi.Instance> LiveRobotsIdentities = new Cmps<RobotAi.Instance>();

	public static Cmps<MinionIdentity> LiveMinionIdentities = new Cmps<MinionIdentity>();

	public static Cmps<MinionIdentity> MinionIdentities = new Cmps<MinionIdentity>();

	public static Cmps<StoredMinionIdentity> StoredMinionIdentities = new Cmps<StoredMinionIdentity>();

	public static Cmps<MinionStorage> MinionStorages = new Cmps<MinionStorage>();

	public static Cmps<MinionResume> MinionResumes = new Cmps<MinionResume>();

	public static Dictionary<Tag, Cmps<MinionIdentity>> MinionIdentitiesByModel = new Dictionary<Tag, Cmps<MinionIdentity>>();

	public static Dictionary<Tag, Cmps<MinionIdentity>> LiveMinionIdentitiesByModel = new Dictionary<Tag, Cmps<MinionIdentity>>();

	public static CmpsByWorld<Sleepable> NormalBeds = new CmpsByWorld<Sleepable>();

	public static Cmps<IUsable> Toilets = new Cmps<IUsable>();

	public static Cmps<GunkEmptierWorkable> GunkExtractors = new Cmps<GunkEmptierWorkable>();

	public static Cmps<Pickupable> Pickupables = new Cmps<Pickupable>();

	public static Cmps<Brain> Brains = new Cmps<Brain>();

	public static Cmps<BuildingComplete> BuildingCompletes = new Cmps<BuildingComplete>();

	public static Cmps<Notifier> Notifiers = new Cmps<Notifier>();

	public static Cmps<Fabricator> Fabricators = new Cmps<Fabricator>();

	public static Cmps<Refinery> Refineries = new Cmps<Refinery>();

	public static CmpsByWorld<PlantablePlot> PlantablePlots = new CmpsByWorld<PlantablePlot>();

	public static Cmps<Ladder> Ladders = new Cmps<Ladder>();

	public static Cmps<NavTeleporter> NavTeleporters = new Cmps<NavTeleporter>();

	public static Cmps<ITravelTubePiece> ITravelTubePieces = new Cmps<ITravelTubePiece>();

	public static CmpsByWorld<CreatureFeeder> CreatureFeeders = new CmpsByWorld<CreatureFeeder>();

	public static CmpsByWorld<MilkFeeder.Instance> MilkFeeders = new CmpsByWorld<MilkFeeder.Instance>();

	public static Cmps<Light2D> Light2Ds = new Cmps<Light2D>();

	public static Cmps<Radiator> Radiators = new Cmps<Radiator>();

	public static Cmps<Edible> Edibles = new Cmps<Edible>();

	public static Cmps<Diggable> Diggables = new Cmps<Diggable>();

	public static Cmps<IResearchCenter> ResearchCenters = new Cmps<IResearchCenter>();

	public static Cmps<Harvestable> Harvestables = new Cmps<Harvestable>();

	public static Cmps<HarvestDesignatable> HarvestDesignatables = new Cmps<HarvestDesignatable>();

	public static Cmps<Uprootable> Uprootables = new Cmps<Uprootable>();

	public static Cmps<Health> Health = new Cmps<Health>();

	public static Cmps<Equipment> Equipment = new Cmps<Equipment>();

	public static Cmps<FactionAlignment> FactionAlignments = new Cmps<FactionAlignment>();

	public static Cmps<FactionAlignment> PlayerTargeted = new Cmps<FactionAlignment>();

	public static Cmps<Telepad> Telepads = new Cmps<Telepad>();

	public static Cmps<Generator> Generators = new Cmps<Generator>();

	public static Cmps<EnergyConsumer> EnergyConsumers = new Cmps<EnergyConsumer>();

	public static Cmps<Battery> Batteries = new Cmps<Battery>();

	public static Cmps<Breakable> Breakables = new Cmps<Breakable>();

	public static Cmps<Crop> Crops = new Cmps<Crop>();

	public static Cmps<Prioritizable> Prioritizables = new Cmps<Prioritizable>();

	public static Cmps<Clinic> Clinics = new Cmps<Clinic>();

	public static Cmps<HandSanitizer> HandSanitizers = new Cmps<HandSanitizer>();

	public static Cmps<EntityCellVisualizer> EntityCellVisualizers = new Cmps<EntityCellVisualizer>();

	public static Cmps<RoleStation> RoleStations = new Cmps<RoleStation>();

	public static Cmps<Telescope> Telescopes = new Cmps<Telescope>();

	public static Cmps<Capturable> Capturables = new Cmps<Capturable>();

	public static Cmps<NotCapturable> NotCapturables = new Cmps<NotCapturable>();

	public static Cmps<DiseaseSourceVisualizer> DiseaseSourceVisualizers = new Cmps<DiseaseSourceVisualizer>();

	public static Cmps<Grave> Graves = new Cmps<Grave>();

	public static Cmps<AttachableBuilding> AttachableBuildings = new Cmps<AttachableBuilding>();

	public static Cmps<BuildingAttachPoint> BuildingAttachPoints = new Cmps<BuildingAttachPoint>();

	public static Cmps<MinionAssignablesProxy> MinionAssignablesProxy = new Cmps<MinionAssignablesProxy>();

	public static Cmps<ComplexFabricator> ComplexFabricators = new Cmps<ComplexFabricator>();

	public static Cmps<MonumentPart> MonumentParts = new Cmps<MonumentPart>();

	public static Cmps<PlantableSeed> PlantableSeeds = new Cmps<PlantableSeed>();

	public static Cmps<ClamHarvestable> ClamHarvestables = new Cmps<ClamHarvestable>();

	public static Cmps<IBasicBuilding> BasicBuildings = new Cmps<IBasicBuilding>();

	public static Cmps<Painting> Paintings = new Cmps<Painting>();

	public static Cmps<BuildingComplete> TemplateBuildings = new Cmps<BuildingComplete>();

	public static Cmps<Teleporter> Teleporters = new Cmps<Teleporter>();

	public static Cmps<MutantPlant> MutantPlants = new Cmps<MutantPlant>();

	public static Cmps<LandingBeacon.Instance> LandingBeacons = new Cmps<LandingBeacon.Instance>();

	public static Cmps<HighEnergyParticle> HighEnergyParticles = new Cmps<HighEnergyParticle>();

	public static Cmps<HighEnergyParticlePort> HighEnergyParticlePorts = new Cmps<HighEnergyParticlePort>();

	public static Cmps<Clustercraft> Clustercrafts = new Cmps<Clustercraft>();

	public static Cmps<ClustercraftInteriorDoor> ClusterCraftInteriorDoors = new Cmps<ClustercraftInteriorDoor>();

	public static Cmps<PassengerRocketModule> PassengerRocketModules = new Cmps<PassengerRocketModule>();

	public static Cmps<ClusterTraveler> ClusterTravelers = new Cmps<ClusterTraveler>();

	public static Cmps<LaunchPad> LaunchPads = new Cmps<LaunchPad>();

	public static Cmps<WarpReceiver> WarpReceivers = new Cmps<WarpReceiver>();

	public static Cmps<RocketControlStation> RocketControlStations = new Cmps<RocketControlStation>();

	public static Cmps<Reactor> NuclearReactors = new Cmps<Reactor>();

	public static Cmps<BuildingComplete> EntombedBuildings = new Cmps<BuildingComplete>();

	public static Cmps<SpaceArtifact> SpaceArtifacts = new Cmps<SpaceArtifact>();

	public static Cmps<ArtifactAnalysisStationWorkable> ArtifactAnalysisStations = new Cmps<ArtifactAnalysisStationWorkable>();

	public static Cmps<RocketConduitReceiver> RocketConduitReceivers = new Cmps<RocketConduitReceiver>();

	public static Cmps<RocketConduitSender> RocketConduitSenders = new Cmps<RocketConduitSender>();

	public static Cmps<LogicBroadcaster> LogicBroadcasters = new Cmps<LogicBroadcaster>();

	public static Cmps<Telephone> Telephones = new Cmps<Telephone>();

	public static Cmps<MissionControlWorkable> MissionControlWorkables = new Cmps<MissionControlWorkable>();

	public static Cmps<MissionControlClusterWorkable> MissionControlClusterWorkables = new Cmps<MissionControlClusterWorkable>();

	public static Cmps<MinorFossilDigSite.Instance> MinorFossilDigSites = new Cmps<MinorFossilDigSite.Instance>();

	public static Cmps<MajorFossilDigSite.Instance> MajorFossilDigSites = new Cmps<MajorFossilDigSite.Instance>();

	public static Cmps<GameObject> FoodRehydrators = new Cmps<GameObject>();

	public static CmpsByWorld<SocialGatheringPoint> SocialGatheringPoints = new CmpsByWorld<SocialGatheringPoint>();

	public static CmpsByWorld<Geyser> Geysers = new CmpsByWorld<Geyser>();

	public static CmpsByWorld<GeoTuner.Instance> GeoTuners = new CmpsByWorld<GeoTuner.Instance>();

	public static CmpsByWorld<CritterCondo.Instance> CritterCondos = new CmpsByWorld<CritterCondo.Instance>();

	public static CmpsByWorld<GeothermalController> GeothermalControllers = new CmpsByWorld<GeothermalController>();

	public static CmpsByWorld<GeothermalVent> GeothermalVents = new CmpsByWorld<GeothermalVent>();

	public static CmpsByWorld<RemoteWorkerDock> RemoteWorkerDocks = new CmpsByWorld<RemoteWorkerDock>();

	public static CmpsByWorld<IRemoteDockWorkTarget> RemoteDockWorkTargets = new CmpsByWorld<IRemoteDockWorkTarget>();

	public static CmpsByWorld<IPoopStation> PoopStations = new CmpsByWorld<IPoopStation>();

	public static Cmps<Assignable> AssignableItems = new Cmps<Assignable>();

	public static CmpsByWorld<Comet> Meteors = new CmpsByWorld<Comet>();

	public static CmpsByWorld<DetectorNetwork.Instance> DetectorNetworks = new CmpsByWorld<DetectorNetwork.Instance>();

	public static CmpsByWorld<ScannerNetworkVisualizer> ScannerVisualizers = new CmpsByWorld<ScannerNetworkVisualizer>();

	public static CmpsByWorld<Electrobank> Electrobanks = new CmpsByWorld<Electrobank>();

	public static CmpsByWorld<SelfChargingElectrobank> SelfChargingElectrobanks = new CmpsByWorld<SelfChargingElectrobank>();

	public static Cmps<ClusterGridEntity> LongRangeMissileTargetables = new Cmps<ClusterGridEntity>();

	public static Cmps<UnderwaterBreathingLocation> UnderwaterBreathingLocations = new Cmps<UnderwaterBreathingLocation>();

	public static Cmps<IncubationMonitor.Instance> IncubationMonitors = new Cmps<IncubationMonitor.Instance>();

	public static Cmps<FixedCapturableMonitor.Instance> FixedCapturableMonitors = new Cmps<FixedCapturableMonitor.Instance>();

	public static Cmps<BeeHive.StatesInstance> BeeHives = new Cmps<BeeHive.StatesInstance>();

	public static Cmps<StateMachine.Instance> EffectImmunityProviderStations = new Cmps<StateMachine.Instance>();

	public static Cmps<PeeChoreMonitor.Instance> CriticalBladders = new Cmps<PeeChoreMonitor.Instance>();

	public static Cmps<MissileLauncher.Instance> MissileLaunchers = new Cmps<MissileLauncher.Instance>();

	public static Cmps<MinnowImperativePOIStates.Instance> MinnowImperativePOIs = new Cmps<MinnowImperativePOIStates.Instance>();

	public static Cmps<MinionIdentity> GetMinionIdentitiesByModel(Tag tag)
	{
		Cmps<MinionIdentity> value = null;
		if (MinionIdentitiesByModel.TryGetValue(tag, out value))
		{
			return value;
		}
		return new Cmps<MinionIdentity>();
	}
}
