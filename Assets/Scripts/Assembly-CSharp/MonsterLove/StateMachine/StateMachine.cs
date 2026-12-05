using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace MonsterLove.StateMachine
{
	public class StateMachine<T> : IStateMachine where T : struct, IConvertible, IComparable
	{
		private StateMachineRunner engine;

		private MonoBehaviour component;

		private StateMapping lastState;

		private StateMapping currentState;

		private StateMapping destinationState;

		private Dictionary<object, StateMapping> stateLookup;

		private readonly string[] ignoredNames = new string[4] { "add", "remove", "get", "set" };

		private bool isInTransition;

		private IEnumerator currentTransition;

		private IEnumerator exitRoutine;

		private IEnumerator enterRoutine;

		private IEnumerator queuedChange;

		public T LastState
		{
			get
			{
				if (lastState == null)
				{
					return default;
				}
				return (T)lastState.state;
			}
		}

		public T State => (T)currentState.state;

		public bool IsInTransition => isInTransition;

		public StateMapping CurrentStateMap => currentState;

		public MonoBehaviour Component => component;

		public event Action<T> Changed;

		public StateMachine(StateMachineRunner engine, MonoBehaviour component)
		{
			this.engine = engine;
			this.component = component;
			Array values = Enum.GetValues(typeof(T));
			if (values.Length < 1)
			{
				throw new ArgumentException("Enum provided to Initialize must have at least 1 visible definition");
			}
			stateLookup = new Dictionary<object, StateMapping>();
			for (int i = 0; i < values.Length; i++)
			{
				StateMapping stateMapping = new StateMapping((Enum)values.GetValue(i));
				stateLookup.Add(stateMapping.state, stateMapping);
			}
			MethodInfo[] methods = component.GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			char[] separator = "_".ToCharArray();
			for (int j = 0; j < methods.Length; j++)
			{
				if (methods[j].GetCustomAttributes(typeof(CompilerGeneratedAttribute), inherit: true).Length != 0)
				{
					continue;
				}
				string[] array = methods[j].Name.Split(separator);
				if (array.Length <= 1)
				{
					continue;
				}
				Enum key;
				try
				{
					key = (Enum)Enum.Parse(typeof(T), array[0]);
				}
				catch (ArgumentException)
				{
					continue;
				}
				StateMapping stateMapping2 = stateLookup[key];
				switch (array[1])
				{
				case "Enter":
					if (methods[j].ReturnType == typeof(IEnumerator))
					{
						stateMapping2.hasEnterRoutine = true;
						stateMapping2.EnterRoutine = CreateDelegate<Func<IEnumerator>>(methods[j], component);
					}
					else
					{
						stateMapping2.hasEnterRoutine = false;
						stateMapping2.EnterCall = CreateDelegate<Action>(methods[j], component);
					}
					break;
				case "Exit":
					if (methods[j].ReturnType == typeof(IEnumerator))
					{
						stateMapping2.hasExitRoutine = true;
						stateMapping2.ExitRoutine = CreateDelegate<Func<IEnumerator>>(methods[j], component);
					}
					else
					{
						stateMapping2.hasExitRoutine = false;
						stateMapping2.ExitCall = CreateDelegate<Action>(methods[j], component);
					}
					break;
				case "Finally":
					stateMapping2.Finally = CreateDelegate<Action>(methods[j], component);
					break;
				case "Update":
					stateMapping2.Update = CreateDelegate<Action>(methods[j], component);
					break;
				case "LateUpdate":
					stateMapping2.LateUpdate = CreateDelegate<Action>(methods[j], component);
					break;
				case "FixedUpdate":
					stateMapping2.FixedUpdate = CreateDelegate<Action>(methods[j], component);
					break;
				case "OnCollisionEnter":
					stateMapping2.OnCollisionEnter = CreateDelegate<Action<Collision>>(methods[j], component);
					break;
				}
			}
			currentState = new StateMapping(null);
		}

		private V CreateDelegate<V>(MethodInfo method, object target) where V : class
		{
			return (Delegate.CreateDelegate(typeof(V), target, method) as V) ?? throw new ArgumentException("Unabled to create delegate for method called " + method.Name);
		}

		public void ChangeState(T newState)
		{
			ChangeState(newState, StateTransition.Overwrite);
		}

		public void ChangeState(T newState, StateTransition transition)
		{
			if (stateLookup == null)
			{
				throw new Exception("States have not been configured, please call initialized before trying to set state");
			}
			if (!stateLookup.ContainsKey(newState))
			{
				throw new Exception("No state with the name " + newState.ToString() + " can be found. Please make sure you are called the correct type the statemachine was initialized with");
			}
			StateMapping stateMapping = stateLookup[newState];
			if (currentState == stateMapping && transition == StateTransition.Safe)
			{
				return;
			}
			if (queuedChange != null)
			{
				engine.StopCoroutine(queuedChange);
				queuedChange = null;
			}
			switch (transition)
			{
			case StateTransition.Safe:
				if (isInTransition)
				{
					if (exitRoutine != null)
					{
						destinationState = stateMapping;
						return;
					}
					if (enterRoutine != null)
					{
						queuedChange = WaitForPreviousTransition(stateMapping);
						engine.StartCoroutine(queuedChange);
						return;
					}
				}
				break;
			case StateTransition.Overwrite:
				if (currentTransition != null)
				{
					engine.StopCoroutine(currentTransition);
				}
				if (exitRoutine != null)
				{
					engine.StopCoroutine(exitRoutine);
				}
				if (enterRoutine != null)
				{
					engine.StopCoroutine(enterRoutine);
				}
				break;
			}
			if ((currentState != null && currentState.hasExitRoutine) || stateMapping.hasEnterRoutine)
			{
				isInTransition = true;
				currentTransition = ChangeToNewStateRoutine(stateMapping, transition);
				engine.StartCoroutine(currentTransition);
				return;
			}
			if (currentState != null)
			{
				currentState.ExitCall();
				currentState.Finally();
			}
			lastState = currentState;
			currentState = stateMapping;
			if (currentState != null)
			{
				currentState.EnterCall();
				if (Changed != null)
				{
					Changed((T)currentState.state);
				}
			}
			isInTransition = false;
		}

		private IEnumerator ChangeToNewStateRoutine(StateMapping newState, StateTransition transition)
		{
			destinationState = newState;
			if (currentState != null)
			{
				if (currentState.hasExitRoutine)
				{
					exitRoutine = currentState.ExitRoutine();
					if (exitRoutine != null && transition != StateTransition.Overwrite)
					{
						yield return engine.StartCoroutine(exitRoutine);
					}
					exitRoutine = null;
				}
				else
				{
					currentState.ExitCall();
				}
				currentState.Finally();
			}
			lastState = currentState;
			currentState = destinationState;
			if (currentState != null)
			{
				if (currentState.hasEnterRoutine)
				{
					enterRoutine = currentState.EnterRoutine();
					if (enterRoutine != null)
					{
						yield return engine.StartCoroutine(enterRoutine);
					}
					enterRoutine = null;
				}
				else
				{
					currentState.EnterCall();
				}
				if (Changed != null)
				{
					Changed((T)currentState.state);
				}
			}
			isInTransition = false;
		}

		private IEnumerator WaitForPreviousTransition(StateMapping nextState)
		{
			while (isInTransition)
			{
				yield return null;
			}
			ChangeState((T)nextState.state);
		}

		public static StateMachine<T> Initialize(MonoBehaviour component)
		{
			StateMachineRunner stateMachineRunner = component.GetComponent<StateMachineRunner>();
			if (stateMachineRunner == null)
			{
				stateMachineRunner = component.gameObject.AddComponent<StateMachineRunner>();
			}
			return stateMachineRunner.Initialize<T>(component);
		}

		public static StateMachine<T> Initialize(MonoBehaviour component, T startState)
		{
			StateMachineRunner stateMachineRunner = component.GetComponent<StateMachineRunner>();
			if (stateMachineRunner == null)
			{
				stateMachineRunner = component.gameObject.AddComponent<StateMachineRunner>();
			}
			return stateMachineRunner.Initialize(component, startState);
		}
	}
}
