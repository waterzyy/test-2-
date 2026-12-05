using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MonsterLove.StateMachine
{
	public class StateMachineRunner : MonoBehaviour
	{
		private List<IStateMachine> stateMachineList = new List<IStateMachine>();

		public StateMachine<T> Initialize<T>(MonoBehaviour component) where T : struct, IConvertible, IComparable
		{
			StateMachine<T> stateMachine = new StateMachine<T>(this, component);
			stateMachineList.Add(stateMachine);
			return stateMachine;
		}

		public StateMachine<T> Initialize<T>(MonoBehaviour component, T startState) where T : struct, IConvertible, IComparable
		{
			StateMachine<T> stateMachine = Initialize<T>(component);
			stateMachine.ChangeState(startState);
			return stateMachine;
		}

		private void FixedUpdate()
		{
			for (int i = 0; i < stateMachineList.Count; i++)
			{
				IStateMachine stateMachine = stateMachineList[i];
				if (!stateMachine.IsInTransition && stateMachine.Component.enabled)
				{
					stateMachine.CurrentStateMap.FixedUpdate();
				}
			}
		}

		private void Update()
		{
			for (int i = 0; i < stateMachineList.Count; i++)
			{
				IStateMachine stateMachine = stateMachineList[i];
				if (!stateMachine.IsInTransition && stateMachine.Component.enabled)
				{
					stateMachine.CurrentStateMap.Update();
				}
			}
		}

		private void LateUpdate()
		{
			for (int i = 0; i < stateMachineList.Count; i++)
			{
				IStateMachine stateMachine = stateMachineList[i];
				if (!stateMachine.IsInTransition && stateMachine.Component.enabled)
				{
					stateMachine.CurrentStateMap.LateUpdate();
				}
			}
		}

		public static void DoNothing()
		{
		}

		public static void DoNothingCollider(Collider other)
		{
		}

		public static void DoNothingCollision(Collision other)
		{
		}

		public static IEnumerator DoNothingCoroutine()
		{
			yield break;
		}
	}
}
