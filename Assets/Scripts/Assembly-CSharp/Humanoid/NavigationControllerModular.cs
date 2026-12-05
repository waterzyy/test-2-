using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.AI;

namespace Humanoid
{
	public class NavigationControllerModular : MonoBehaviour
	{
		public enum ModeType
		{
			CalculatePath = 0,
			SetDestination = 1
		}

		public enum SpeedNav
		{
			Walk = 0,
			WalkBrisk = 1,
			Run = 2,
			RunQuick = 3,
			Crawling = 4,
			WalkSlow = 5,
			Custom = 6,
			RunSlow = 7
		}

		[Serializable]
		public class NavSpeedSetting
		{
			public SpeedNav Speed;

			public float CurrentSpeed = 0.4f;

			public float navAgentSpeed = 1f;

			public float navAgentAngularSpeed = 120f;

			public float navAgentAcceleration = 10f;

			public float animatorSpeed = 0.8f;

			public float motor2dMoveSpeedMultiplier = 1f;

			public float motor2dAnimSpeedMultiplier = 1.2f;
		}

		[HelpBox("CalculatePath - normal\nSetDestination - when you want to use OffMeshLinks", HelpBoxMessageType.None)]
		[SerializeField]
		private ModeType Mode;

		[SerializeField]
		private bool canCrawl;

		[SerializeField]
		private bool updateRotation;

		[SerializeField]
		private List<NavSpeedSetting> NavSpeedSettings = new List<NavSpeedSetting>();

		[ReadOnly]
		[Range(0f, 1f)]
		public float CurrentSpeed;

		[ReadOnly]
		[SerializeField]
		private bool pathValid;

		[ReadOnly]
		[SerializeField]
		private SpeedNav speedNavMine;

		[ReadOnly]
		[SerializeField]
		private bool isCrawling;

		[ReadOnly]
		[SerializeField]
		private Vector3 moveVelocity;

		[ReadOnly]
		[SerializeField]
		private Transform navMarker;

		private float stoppingDistanceDefault;

		private CoroutineHandle checkPathCompleteCoroutine;

		private CoroutineHandle followTargetUpdateCoroutine;

		private CoroutineHandle navigatingCallbackCoroutine;

		private new GameObject gameObject;

		private new Transform transform;

		private NavMeshAgent navMeshAgent;

		private Motor2dModular motor2d;

		private Rigidbody rigidbody;

		private Animator animator;

		[ReadOnly]
		[SerializeField]
		private Transform followTarget;

		public float StoppingDistance
		{
			get
			{
				return navMeshAgent.stoppingDistance;
			}
			set
			{
				navMeshAgent.stoppingDistance = value;
			}
		}

		public SpeedNav Speed
		{
			get
			{
				return speedNavMine;
			}
			set
			{
				NavSpeedSetting navSpeedSetting = NavSpeedSettings.Find((NavSpeedSetting x) => x.Speed == value);
				Debug.Log(value);
				CurrentSpeed = navSpeedSetting.CurrentSpeed;
				navMeshAgent.speed = navSpeedSetting.navAgentSpeed;
				navMeshAgent.angularSpeed = navSpeedSetting.navAgentAngularSpeed;
				navMeshAgent.acceleration = navSpeedSetting.navAgentAcceleration;
				motor2d.MoveSpeedMultiplier = navSpeedSetting.motor2dMoveSpeedMultiplier;
				motor2d.m_AnimSpeedMultiplier = navSpeedSetting.motor2dAnimSpeedMultiplier;
				animator.speed = navSpeedSetting.animatorSpeed;
				speedNavMine = value;
			}
		}

		public float NavAgentSpeed
		{
			set
			{
				navMeshAgent.speed = value;
			}
		}

		public float MoveSpeedMultiplier
		{
			set
			{
				motor2d.MoveSpeedMultiplier = value;
			}
		}

		public float AnimSpeedMultiplier
		{
			set
			{
				motor2d.m_AnimSpeedMultiplier = value;
			}
		}

		private void Start()
		{
			this.gameObject = base.gameObject;
			transform = base.transform;
			navMeshAgent = GetComponent<NavMeshAgent>();
			rigidbody = GetComponent<Rigidbody>();
			animator = GetComponent<Animator>();
			motor2d = GetComponent<Motor2dModular>();
			navMeshAgent.updateRotation = updateRotation;
			navMeshAgent.updatePosition = true;
			stoppingDistanceDefault = navMeshAgent.stoppingDistance;
			navMeshAgent.avoidancePriority = UnityEngine.Random.Range(1, 100);
			Speed = SpeedNav.Walk;
			GameObject gameObject = new GameObject($"Marker {this.gameObject.name}");
			navMarker = gameObject.transform;
			navMarker.transform.SetParent(InstanceParent.i.Transform);
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(checkPathCompleteCoroutine);
			Timing.KillCoroutines(navigatingCallbackCoroutine);
			StopFollow();
		}

		public void NavTo(Vector3 target, float offMeshSearchRange)
		{
			if (navMeshAgent.stoppingDistance <= 0f)
			{
				navMeshAgent.stoppingDistance = 0.1f;
			}
			switch (Mode)
			{
			case ModeType.CalculatePath:
				navMarker.position = createPath(target, offMeshSearchRange);
				break;
			case ModeType.SetDestination:
				navMeshAgent.SetDestination(target);
				break;
			}
			navMeshAgent.isStopped = false;
		}

		public void NavTo(Vector3 targetPos)
		{
			NavTo(targetPos, 2f);
		}

		public void StopNav()
		{
			if (!(navMeshAgent == null))
			{
				navMeshAgent.isStopped = true;
			}
		}

		private void Update()
		{
			if (!navMeshAgent.enabled || navMeshAgent.isStopped)
			{
				motor2d.Move2d(Vector3.zero, isCrawling, jump: false);
				return;
			}
			moveVelocity = navMeshAgent.desiredVelocity;
			moveVelocity *= CurrentSpeed;
			motor2d.Move2d(moveVelocity, isCrawling, jump: false);
		}

		private Vector3 createPath(Vector3 targetPos, float offMeshSearchRange)
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			navMeshAgent.CalculatePath(targetPos, navMeshPath);
			if (navMeshPath.status == NavMeshPathStatus.PathComplete)
			{
				navMeshAgent.SetPath(navMeshPath);
				return targetPos;
			}
			NavMesh.SamplePosition(targetPos, out var hit, offMeshSearchRange, -1);
			navMeshAgent.SetDestination(hit.position);
			return hit.position;
		}

		private IEnumerator<float> checkPathComplete()
		{
			yield return float.NegativeInfinity;
			while (!navMeshAgent.isOnNavMesh || navMeshAgent.pathPending || navMeshAgent.remainingDistance == float.PositiveInfinity || !(navMeshAgent.remainingDistance < navMeshAgent.stoppingDistance))
			{
				yield return float.NegativeInfinity;
			}
			navMeshAgent.isStopped = true;
			if (Message.NavToCompleteEvent != null)
			{
				Message.NavToCompleteEvent(transform, navMarker.position);
			}
		}

		public bool isPathComplete()
		{
			if (navMeshAgent.isOnNavMesh && !navMeshAgent.pathPending && navMeshAgent.remainingDistance != float.PositiveInfinity && navMeshAgent.remainingDistance < navMeshAgent.stoppingDistance)
			{
				return true;
			}
			return false;
		}

		public void StartFollow(Transform target, SpeedNav normalSpeed, SpeedNav maxSpeed, float maxDist, float stoppingDistance)
		{
			Timing.KillCoroutines(followTargetUpdateCoroutine);
			followTargetUpdateCoroutine = Timing.RunCoroutine(followTargetUpdate(target, normalSpeed, maxSpeed, maxDist, stoppingDistance));
		}

		public void StopFollow()
		{
			if (!(navMeshAgent == null))
			{
				Timing.KillCoroutines(followTargetUpdateCoroutine);
				navMeshAgent.stoppingDistance = stoppingDistanceDefault;
			}
		}

		private IEnumerator<float> followTargetUpdate(Transform target, SpeedNav normalSpeed, SpeedNav maxSpeed, float maxDist, float stoppingDistance)
		{
			navMeshAgent.stoppingDistance = stoppingDistance;
			followTarget = target;
			while (followTarget != null)
			{
				float num = Vector3.Distance(transform.position, target.position);
				if (num > maxDist && Speed != maxSpeed)
				{
					Speed = maxSpeed;
				}
				else if (num <= maxDist && Speed != normalSpeed)
				{
					Speed = normalSpeed;
				}
				navMarker.position = createPath(followTarget.position, 2f);
				navMeshAgent.isStopped = false;
				yield return Timing.WaitForSeconds(0.5f);
			}
		}

		public void CrouchToggle(bool toggle)
		{
			isCrawling = toggle;
			motor2d.isCrouching = toggle;
		}
	}
}
