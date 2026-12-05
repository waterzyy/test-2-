using System.Collections.Generic;
using DG.Tweening;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace Humanoid
{
	[Name("NavTo", 0)]
	[Category("+ Humanoid")]
	public class SetAndNavigateToTarget : ActionTask<Transform>
	{
		public BBParameter<Transform> Target;

		public BBParameter<NavigationControllerModular.SpeedNav> Speed = NavigationControllerModular.SpeedNav.Walk;

		public BBParameter<float> StoppingDistance = 0.1f;

		public BBParameter<bool> matchPos;

		public BBParameter<bool> matchRot;

		public BBParameter<float> matchPosRotDuration = 0.5f;

		public BBParameter<bool> waitTillComplete;

		private NavigationControllerModular navigationController;

		private NavMeshAgent navMeshAgent;

		protected override string info => $"<b>{base.agentInfo}</b>: NavTo <b>{Target.ToString()}</b>";

		protected override void OnExecute()
		{
			navigationController = base.agent.GetComponent<NavigationControllerModular>();
			navMeshAgent = base.agent.GetComponent<NavMeshAgent>();
			navigationController.Speed = Speed.value;
			navigationController.StoppingDistance = StoppingDistance.value;
			navigationController.NavTo(Target.value.position, 1f);
			if (!waitTillComplete.value)
			{
				EndAction(success: true);
			}
			else
			{
				Timing.RunCoroutine(waitUntilCompete());
			}
		}

		private IEnumerator<float> waitUntilCompete()
		{
			yield return float.NegativeInfinity;
			while (!navMeshAgent.isOnNavMesh || navMeshAgent.pathPending || navMeshAgent.remainingDistance == float.PositiveInfinity || !(navMeshAgent.remainingDistance < navMeshAgent.stoppingDistance))
			{
				yield return float.NegativeInfinity;
			}
			navMeshAgent.isStopped = true;
			isComplete();
		}

		public bool isPathComplete()
		{
			if (navMeshAgent.isOnNavMesh && !navMeshAgent.pathPending && navMeshAgent.remainingDistance != float.PositiveInfinity && navMeshAgent.remainingDistance < navMeshAgent.stoppingDistance)
			{
				return true;
			}
			return false;
		}

		private void isComplete()
		{
			if (!matchRot.value && !matchPos.value)
			{
				EndAction();
				return;
			}
			if (matchRot.value)
			{
				base.agent.DORotateY(Target.value.eulerAngles, matchPosRotDuration.value);
			}
			if (matchPos.value)
			{
				base.agent.DOMove(Target.value.position, matchPosRotDuration.value);
			}
			Timing.CallDelayed(matchPosRotDuration.value, () =>
			{
				EndAction();
			});
		}
	}
}
