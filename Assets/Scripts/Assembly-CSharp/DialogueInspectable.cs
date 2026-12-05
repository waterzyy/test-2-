using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class DialogueInspectable : MonoBehaviour, IInspect
{
	[Serializable]
	public class Choices
	{
		public bool MakeChoice;

		public string Choice0;

		public string Choice1;

		public UnityEvent Choice0Event;

		public UnityEvent Choice1Event;
	}

	[Header("General")]
	[SerializeField]
	private float maxDistance = 2f;

	public bool TimeFreeze = true;

	public Transform CameraPt;

	public float FieldOfView = 60f;

	public bool PlayerVisible;

	public PlayerManager.StateType EndStatePlayer;

	[Header("Dialogue")]
	public string Character = string.Empty;

	[TextArea]
	public List<string> Subtitles;

	public Choices Choice;

	[Header("Collectables")]
	public Item item;

	public Document Document;

	public bool dontChangeTag;

	[Header("Events")]
	public UnityEvent StartEvent;

	public UnityEvent EndEvent;

	private Vector3 originalRotation;

	public float MaxDistance => maxDistance;

	private void Start()
	{
		if (!dontChangeTag)
		{
			base.gameObject.tag = "Dialogue";
		}
	}

	public void Inspect()
	{
	}

	public void BackToGameplay()
	{
		if (Message.PlayerChangeStateEvent != null)
		{
			Message.PlayerChangeStateEvent(PlayerManager.StateType.Gameplay);
		}
	}

	public void ReadDocument()
	{
		if (Message.ReadDocumentEvent != null)
		{
			Message.ReadDocumentEvent(Document, arg2: true);
		}
		base.gameObject.SetActive(value: false);
	}

	public void ItemPickup()
	{
		if (item != null && Message.ItemPickupEvent != null)
		{
			Message.ItemPickupEvent(item, base.gameObject);
		}
	}

	public void AnimationChange(string animation)
	{
		GetComponent<Animator>().CrossFadeInFixedTime(animation, 0.5f);
	}

	public void LookAt(Transform target)
	{
		base.transform.DOLookAt(target.position, 1f, AxisConstraint.Y);
	}

	public void TurnToPlayer()
	{
		originalRotation = base.transform.eulerAngles;
		base.transform.DOKill();
		base.transform.DOLookAt(GameObject.FindGameObjectWithTag("Player").transform.position, 1f, AxisConstraint.Y);
	}

	public void TurnBack()
	{
		base.transform.DOKill();
		base.transform.DORotate(originalRotation, 1f);
	}
}
