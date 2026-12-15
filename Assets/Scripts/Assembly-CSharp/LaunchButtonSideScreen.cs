using System.Collections.Generic;
using STRINGS;
using UnityEngine;

public class LaunchButtonSideScreen : SideScreenContent
{
	public KButton launchButton;

	public LocText statusText;

	private RocketModuleCluster rocketModule;

	private LaunchPad selectedPad;

	private bool acknowledgeWarnings;

	private float lastRefreshTime;

	private const float UPDATE_FREQUENCY = 1f;

	public const int ROCKET_SIDESCREENS_ORDER_ROOT = 100;

	private static readonly EventSystem.IntraObjectHandler<LaunchButtonSideScreen> RefreshDelegate = new EventSystem.IntraObjectHandler<LaunchButtonSideScreen>((LaunchButtonSideScreen cmp, object data) =>
	{
		cmp.Refresh();
	});

	protected override void OnSpawn()
	{
		Refresh();
		launchButton.onClick += TriggerLaunch;
	}

	public override int GetSideScreenSortOrder()
	{
		return -1000;
	}

	public override bool IsValidForTarget(GameObject target)
	{
		if (!(target.GetComponent<RocketModuleCluster>() != null))
		{
			if ((bool)target.GetComponent<LaunchPad>())
			{
				return target.GetComponent<LaunchPad>().HasRocketWithCommandModule();
			}
			return false;
		}
		return true;
	}

	public override void SetTarget(GameObject target)
	{
		bool flag = rocketModule == null || rocketModule.gameObject != target;
		selectedPad = null;
		rocketModule = target.GetComponent<RocketModuleCluster>();
		if (rocketModule == null)
		{
			selectedPad = target.GetComponent<LaunchPad>();
			if (selectedPad != null)
			{
				foreach (Ref<RocketModuleCluster> clusterModule in selectedPad.LandedRocket.CraftInterface.ClusterModules)
				{
					if ((bool)clusterModule.Get().GetComponent<LaunchableRocketCluster>())
					{
						rocketModule = clusterModule.Get().GetComponent<RocketModuleCluster>();
						break;
					}
				}
			}
		}
		if (selectedPad == null)
		{
			CraftModuleInterface craftInterface = rocketModule.CraftInterface;
			selectedPad = craftInterface.CurrentPad;
		}
		if (flag)
		{
			acknowledgeWarnings = false;
		}
		rocketModule.CraftInterface.Subscribe(543433792, RefreshDelegate);
		rocketModule.CraftInterface.Subscribe(1655598572, RefreshDelegate);
		Refresh();
	}

	public override void ClearTarget()
	{
		if (rocketModule != null)
		{
			rocketModule.CraftInterface.Unsubscribe(543433792, RefreshDelegate);
			rocketModule.CraftInterface.Unsubscribe(1655598572, RefreshDelegate);
			rocketModule = null;
		}
	}

	private void TriggerLaunch()
	{
		bool num = !acknowledgeWarnings && rocketModule.CraftInterface.HasLaunchWarnings();
		bool flag = rocketModule.CraftInterface.IsLaunchRequested();
		if (num)
		{
			acknowledgeWarnings = true;
		}
		else if (flag)
		{
			rocketModule.CraftInterface.CancelLaunch();
			acknowledgeWarnings = false;
		}
		else
		{
			rocketModule.CraftInterface.TriggerLaunch();
		}
		Refresh();
	}

	public void Update()
	{
		if (Time.unscaledTime > lastRefreshTime + 1f)
		{
			lastRefreshTime = Time.unscaledTime;
			Refresh();
		}
	}

	private void Refresh()
	{
		if (rocketModule == null || selectedPad == null)
		{
			return;
		}
		bool flag = !acknowledgeWarnings && rocketModule.CraftInterface.HasLaunchWarnings();
		bool flag2 = rocketModule.CraftInterface.IsLaunchRequested();
		bool num = selectedPad.IsLogicInputConnected();
		bool flag3 = (num ? rocketModule.CraftInterface.CheckReadyForAutomatedLaunchCommand() : rocketModule.CraftInterface.CheckPreppedForLaunch());
		bool flag4 = rocketModule.CraftInterface.HasTag(GameTags.RocketNotOnGround);
		if (num)
		{
			launchButton.isInteractable = false;
			launchButton.GetComponentInChildren<LocText>().text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_AUTOMATION_CONTROLLED;
			launchButton.GetComponentInChildren<ToolTip>().toolTip = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_AUTOMATION_CONTROLLED_TOOLTIP;
		}
		else if (DebugHandler.InstantBuildMode | flag3)
		{
			launchButton.isInteractable = true;
			if (flag2)
			{
				launchButton.GetComponentInChildren<LocText>().text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_REQUESTED_BUTTON;
				launchButton.GetComponentInChildren<ToolTip>().toolTip = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_REQUESTED_BUTTON_TOOLTIP;
			}
			else if (flag)
			{
				launchButton.GetComponentInChildren<LocText>().text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_WARNINGS_BUTTON;
				launchButton.GetComponentInChildren<ToolTip>().toolTip = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_WARNINGS_BUTTON_TOOLTIP;
			}
			else
			{
				LocString locString = (DebugHandler.InstantBuildMode ? UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_BUTTON_DEBUG : UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_BUTTON);
				launchButton.GetComponentInChildren<LocText>().text = locString;
				launchButton.GetComponentInChildren<ToolTip>().toolTip = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_BUTTON_TOOLTIP;
			}
		}
		else
		{
			launchButton.isInteractable = false;
			launchButton.GetComponentInChildren<LocText>().text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_BUTTON;
			launchButton.GetComponentInChildren<ToolTip>().toolTip = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.LAUNCH_BUTTON_NOT_READY_TOOLTIP;
		}
		WorldContainer interiorWorld = rocketModule.CraftInterface.GetInteriorWorld();
		RoboPilotModule robotPilotModule = rocketModule.CraftInterface.GetRobotPilotModule();
		PassengerRocketModule passengerModule = rocketModule.CraftInterface.GetPassengerModule();
		if (interiorWorld != null)
		{
			List<RocketControlStation> worldItems = Components.RocketControlStations.GetWorldItems(rocketModule.CraftInterface.GetInteriorWorld().id);
			RocketControlStationLaunchWorkable rocketControlStationLaunchWorkable = null;
			if (worldItems != null && worldItems.Count > 0)
			{
				rocketControlStationLaunchWorkable = worldItems[0].GetComponent<RocketControlStationLaunchWorkable>();
			}
			if (passengerModule == null || rocketControlStationLaunchWorkable == null || robotPilotModule == null)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.STILL_PREPPING;
				return;
			}
			bool flag5 = passengerModule.CheckPassengersBoarded(robotPilotModule == null);
			if (!flag5 && robotPilotModule != null)
			{
				flag5 |= !passengerModule.HasCrewAssigned();
			}
			bool flag6 = !passengerModule.CheckExtraPassengers();
			bool flag7 = robotPilotModule != null || rocketControlStationLaunchWorkable.worker != null;
			if (!flag3)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.STILL_PREPPING;
			}
			else if (!flag2)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.READY_FOR_LAUNCH;
			}
			else if (!flag5)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.LOADING_CREW;
			}
			else if (!flag6)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.UNLOADING_PASSENGERS;
			}
			else if (!flag7)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.WAITING_FOR_PILOT;
			}
			else if (!flag4)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.COUNTING_DOWN;
			}
			else
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.TAKING_OFF;
			}
		}
		else if (robotPilotModule != null)
		{
			if (!flag3)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.STILL_PREPPING;
			}
			else if (!flag2)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.READY_FOR_LAUNCH;
			}
			else if (!flag4)
			{
				statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.COUNTING_DOWN;
			}
		}
		else
		{
			statusText.text = UI.UISIDESCREENS.LAUNCHPADSIDESCREEN.STATUS.STILL_PREPPING;
		}
	}
}
