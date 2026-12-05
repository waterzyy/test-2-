using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;

public class ConversationInspectable : MonoBehaviour, IInspect
{
	[Serializable]
	public class State
	{
		public int Scene;

		public int Line;
	}

	[Serializable]
	public class Event
	{
		public string Name;

		public UnityEvent UnityEvent;
	}

	public int StateCurrent;

	public List<State> States = new List<State>();

	public List<Event> Events = new List<Event>();

	private Action finishedCallback;

	[SerializeField]
	private float maxDistance = 2f;

	public float MaxDistance => maxDistance;

	private void Start()
	{
		base.gameObject.tag = "InspectableEvent";
	}

	private void OnDestroy()
	{
		finishedCallback = null;
	}

	public void Inspect()
	{
		Timing.RunCoroutine(inspectStart());
	}

	public void InspectFinished()
	{
		Timing.RunCoroutine(inspectFinished());
	}

	private IEnumerator<float> inspectStart()
	{
		finishedCallback = InspectFinished;
		if (Message.PlayerChangeStateEvent != null)
		{
			Message.PlayerChangeStateEvent(PlayerManager.StateType.CantMove);
		}
		if (Message.FadeEvent != null)
		{
			Message.FadeEvent(arg1: true, 0.5f);
		}
		yield return Timing.WaitForSeconds(1f);
		Message.StartConversationEvent(States[StateCurrent].Scene, States[StateCurrent].Line, base.gameObject, finishedCallback);
		if (Message.FadeEvent != null)
		{
			Message.FadeEvent(arg1: false, 0.5f);
		}
	}

	private IEnumerator<float> inspectFinished()
	{
		finishedCallback = null;
		if (Message.FadeEvent != null)
		{
			Message.FadeEvent(arg1: true, 0.5f);
		}
		yield return Timing.WaitForSeconds(1f);
		if (Message.PlayerChangeStateEvent != null)
		{
			Message.PlayerChangeStateEvent(PlayerManager.StateType.Gameplay);
		}
		if (Message.FadeEvent != null)
		{
			Message.FadeEvent(arg1: false, 0.5f);
		}
	}
}
