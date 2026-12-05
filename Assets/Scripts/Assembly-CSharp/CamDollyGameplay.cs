using Humanoid;
using MEC;
using UnityEngine;
using UnityEngine.AI;

public class CamDollyGameplay : MonoBehaviour
{
	public static CamDollyGameplay i;

	[Header("Current Values")]
	[ReadOnly]
	[SerializeField]
	private Transform dollyCamPt;

	[ReadOnly]
	[SerializeField]
	private float fovGoal = 60f;

	[ReadOnly]
	[SerializeField]
	private float cameraHeight = 2f;

	[ReadOnly]
	[SerializeField]
	private Transform navTarget;

	[ReadOnly]
	[SerializeField]
	private float navSpeed = 2f;

	[ReadOnly]
	[SerializeField]
	private Vector3 playerTargetEuler;

	[ReadOnly]
	[SerializeField]
	private Vector3 playerTargetOffsetPos;

	[Header("Camera Trigger")]
	[SerializeField]
	private CamParameterTrigger camTriggerCurrent;

	[Header("Player Snap Values")]
	[SerializeField]
	private bool snapBehindPlayer;

	[SerializeField]
	private Transform navTargetPlayer;

	[SerializeField]
	private Transform playerFollow;

	[SerializeField]
	private float fovGoalPlayer = 80f;

	[SerializeField]
	private float heightGoalPlayer = 1.75f;

	[SerializeField]
	private float navSpeedWalkPlayer = 2f;

	[SerializeField]
	private float navSpeedRunPlayer = 4f;

	[SerializeField]
	private float stoppingDistancePlayer = 1f;

	[SerializeField]
	private Vector3 snapBehindFollowOffset = new Vector3(0f, 0f, -1f);

	private new Transform transform;

	private NavMeshAgent navAgent;

	private Vector3 lastNavTarget;

	private Transform player;

	private PlayerManager playerMoveController;

	private Motor3dModular playerMotor;

	private CamParameterTrigger lastTrigger;

	private LookAt lookAt;

	private bool fixedCamOverradeLastFrame;

	private bool cameraBehindPlayer = true;

	public float distance;

	public float distPercentage;

	public float zoomValue;

	public float fovZoomGoal;

	public static bool SnapBehindPlayer
	{
		get
		{
			return i.snapBehindPlayer;
		}
		set
		{
			i.snapBehindPlayer = value;
		}
	}

	private void Awake()
	{
		i = this;
		transform = base.transform;
		navAgent = GetComponent<NavMeshAgent>();
		player = GameObject.FindGameObjectWithTag("Player").transform;
		playerMoveController = player.GetComponent<PlayerManager>();
		playerMotor = player.GetComponent<Motor3dModular>();
		lookAt = dollyCamPt.GetComponent<LookAt>();
		PlayerManager.DollyCamPt = dollyCamPt;
	}

	public static void Warp(Transform newLocation)
	{
		i.navAgent.enabled = false;
		i.transform.SetPositionAndRotation(newLocation.position, newLocation.rotation);
		Timing.CallDelayed(0.1f, () =>
		{
			i.navAgent.enabled = true;
		});
	}

	public static void EnterCamTrigger(CamParameterTrigger trigger)
	{
		bool flag = false;
		if (i.lastTrigger != null && trigger.room != i.lastTrigger.room)
		{
			flag = true;
		}
		if (SnapBehindPlayer && !flag)
		{
			i.lastTrigger = trigger;
			return;
		}
		if (trigger.warpIfPlayerCameFrom.Find((CamParameterTrigger x) => x == i.lastTrigger) != null)
		{
			i.playerFollow.eulerAngles = trigger.followPlayerEuler;
			i.navTargetPlayer.localPosition = (i.cameraBehindPlayer ? trigger.behindPlayerFollowOffset : trigger.inFrontPlayerFollowOffset);
			i.navAgent.enabled = false;
			i.transform.position = trigger.navTarget.position;
			i.navTarget = trigger.navTarget;
			i.lastNavTarget = trigger.navTarget.position;
			Timing.CallDelayed(0.05f, () =>
			{
				i.navAgent.enabled = true;
				if (i.navAgent.isOnNavMesh)
				{
					i.navAgent.isStopped = true;
				}
			});
			if (trigger.warpHeight)
			{
				i.dollyCamPt.localPosition = Vector3.up * trigger.cameraHeight;
			}
		}
		i.lastTrigger = trigger;
	}

	public static void StayCamTrigger(CamParameterTrigger trigger)
	{
		i.camTriggerCurrent = trigger;
	}

	private void Update()
	{
		if (camTriggerCurrent == null)
		{
			return;
		}
		if (playerMoveController.Fsm.State == PlayerManager.StateType.CantMove && navAgent.isActiveAndEnabled && navAgent.isOnNavMesh)
		{
			navAgent.isStopped = true;
			return;
		}
		if (camTriggerCurrent.lookAtPlayer)
		{
			lookAt.enabled = true;
		}
		else
		{
			lookAt.enabled = false;
		}
		if (camTriggerCurrent.isFixedOverride && !SnapBehindPlayer)
		{
			dollyCamPt.SetPositionAndRotation(camTriggerCurrent.fixedCamPt.position, camTriggerCurrent.fixedCamPt.rotation);
			fovGoal = camTriggerCurrent.fovGoal;
			if (camTriggerCurrent.canZoom)
			{
				distance = Mathf.Clamp(Vector3.Distance(player.position, dollyCamPt.position), camTriggerCurrent.distanceMinMax.x, camTriggerCurrent.distanceMinMax.y) - camTriggerCurrent.distanceMinMax.x;
				distPercentage = distance / (camTriggerCurrent.distanceMinMax.y - camTriggerCurrent.distanceMinMax.x) * 100f;
				zoomValue = (camTriggerCurrent.fovGoal - camTriggerCurrent.zoomMax) * (distPercentage / 100f);
				fovZoomGoal = camTriggerCurrent.fovGoal - zoomValue;
				PlayerManager.CamFovGameplay = Mathf.Lerp(PlayerManager.CamFovGameplay, fovZoomGoal, Time.deltaTime);
			}
			else
			{
				PlayerManager.CamFovGameplay = Mathf.Lerp(PlayerManager.CamFovGameplay, fovGoal, Time.deltaTime);
			}
			fixedCamOverradeLastFrame = true;
			return;
		}
		if (fixedCamOverradeLastFrame && !camTriggerCurrent.isFixedOverride)
		{
			fixedCamOverradeLastFrame = false;
			dollyCamPt.localPosition = Vector3.up * cameraHeight;
		}
		if (camTriggerCurrent.rotateWithPlayer)
		{
			playerTargetEuler = player.eulerAngles;
			playerTargetOffsetPos = camTriggerCurrent.behindPlayerFollowOffset;
		}
		else
		{
			playerTargetEuler = camTriggerCurrent.followPlayerEuler;
			Vector3 lhs = player.TransformDirection(Vector3.forward);
			Vector3 rhs = navTargetPlayer.position - player.position;
			if (Vector3.Dot(lhs, rhs) < 0f)
			{
				playerTargetOffsetPos = camTriggerCurrent.behindPlayerFollowOffset;
				cameraBehindPlayer = true;
			}
			else
			{
				playerTargetOffsetPos = camTriggerCurrent.inFrontPlayerFollowOffset;
				cameraBehindPlayer = false;
				if (transform.DistCheap(navTarget) > 1.5f)
				{
					navSpeed = camTriggerCurrent.navSpeedRun * 2f;
				}
			}
		}
		if (snapBehindPlayer)
		{
			navTarget = navTargetPlayer;
			fovGoal = fovGoalPlayer;
			cameraHeight = heightGoalPlayer;
			navAgent.stoppingDistance = stoppingDistancePlayer;
			playerTargetEuler = player.eulerAngles;
			playerTargetOffsetPos = snapBehindFollowOffset;
			if (playerMotor.ForwardAmount > 0.75f)
			{
				navSpeed = navSpeedRunPlayer;
			}
			else
			{
				navSpeed = navSpeedWalkPlayer;
			}
		}
		else if (camTriggerCurrent.followPlayer)
		{
			navTarget = navTargetPlayer;
			fovGoal = camTriggerCurrent.fovGoal;
			cameraHeight = camTriggerCurrent.cameraHeight;
			navAgent.stoppingDistance = camTriggerCurrent.stoppingDistFollow;
			if (playerMotor.ForwardAmount > 0.75f)
			{
				navSpeed = camTriggerCurrent.navSpeedRun;
			}
			else
			{
				navSpeed = camTriggerCurrent.navSpeedWalk;
			}
		}
		else
		{
			navTarget = camTriggerCurrent.navTarget;
			fovGoal = camTriggerCurrent.fovGoal;
			cameraHeight = camTriggerCurrent.cameraHeight;
			navSpeed = camTriggerCurrent.navSpeed;
			navAgent.stoppingDistance = camTriggerCurrent.stoppingDist;
		}
		if (playerMoveController.CameraModeGameplay != PlayerManager.CameraMode.Override && playerMoveController.CameraModeGameplay != PlayerManager.CameraMode.FirstPerson)
		{
			if (camTriggerCurrent.canZoom)
			{
				distance = Mathf.Clamp(Vector3.Distance(player.position, transform.position), camTriggerCurrent.distanceMinMax.x, camTriggerCurrent.distanceMinMax.y) - camTriggerCurrent.distanceMinMax.x;
				distPercentage = distance / (camTriggerCurrent.distanceMinMax.y - camTriggerCurrent.distanceMinMax.x) * 100f;
				zoomValue = (camTriggerCurrent.fovGoal - camTriggerCurrent.zoomMax) * (distPercentage / 100f);
				fovZoomGoal = camTriggerCurrent.fovGoal - zoomValue;
				PlayerManager.CamFovGameplay = Mathf.Lerp(PlayerManager.CamFovGameplay, fovZoomGoal, Time.deltaTime);
			}
			else
			{
				PlayerManager.CamFovGameplay = Mathf.Lerp(PlayerManager.CamFovGameplay, fovGoal, Time.deltaTime);
			}
		}
		if (snapBehindPlayer)
		{
			dollyCamPt.localPosition = Vector3.Lerp(dollyCamPt.localPosition, Vector3.up * cameraHeight, Time.deltaTime);
		}
		else if (!snapBehindPlayer && Vector3.Distance(transform.position, player.position) < 1.5f && cameraHeight < 2f)
		{
			dollyCamPt.localPosition = Vector3.Lerp(dollyCamPt.localPosition, Vector3.up * 2f, Time.deltaTime);
		}
		else
		{
			dollyCamPt.localPosition = Vector3.Lerp(dollyCamPt.localPosition, Vector3.up * cameraHeight, Time.deltaTime);
		}
		playerFollow.eulerAngles = playerTargetEuler;
		navTargetPlayer.localPosition = Vector3.Lerp(navTargetPlayer.localPosition, playerTargetOffsetPos, Time.deltaTime);
		navAgent.speed = navSpeed;
		if (!(lastNavTarget == navTarget.position) && navAgent.isActiveAndEnabled && navAgent.isOnNavMesh)
		{
			navAgent.isStopped = false;
			navAgent.SetDestination(navTarget.position);
			lastNavTarget = navTarget.position;
		}
	}
}
