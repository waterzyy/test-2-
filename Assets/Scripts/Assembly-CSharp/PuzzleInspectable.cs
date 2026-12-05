using System;
using System.Collections.Generic;
using NodeCanvas.Framework;
using NodeCanvas.StateMachines;
using UnityEngine;
using UnityEngine.Events;

public class PuzzleInspectable : MonoBehaviour, IInspect
{
	[Serializable]
	public class RequiredItems
	{
		public ItemData itemData;

		public int state;
	}

	[SerializeField]
	private bool deleteItemAfterUse = true;

	public List<RequiredItems> requiredItems = new List<RequiredItems>();

	public UnityEvent InspectedEvent;

	public Transform CamPt;

	public bool TimeFreeze;

	[SerializeField]
	private float maxDistance = 1.5f;

	public float MaxDistance => maxDistance;

	private void Start()
	{
		base.gameObject.tag = "InspectableEvent";
	}

	private IEnumerator<float> realtimeUpdate()
	{
		FSMOwner fsmOwner = GetComponent<FSMOwner>();
		fsmOwner.updateMode = Graph.UpdateMode.Manual;
		while (fsmOwner.isRunning)
		{
			fsmOwner.UpdateBehaviour();
			yield return float.NegativeInfinity;
		}
	}

	public void Inspect()
	{
		if (TimeFreeze)
		{
			Time.timeScale = 0f;
		}
		InspectedEvent.Invoke();
	}

	public void ClearRequiredItems()
	{
		requiredItems.Clear();
	}

	public bool InspectWithItem(ItemData item)
	{
		RequiredItems requiredItems = this.requiredItems.Find((RequiredItems x) => x.itemData == item);
		if (requiredItems != null)
		{
			GetComponent<FSMOwner>().blackboard.variables["State"].value = requiredItems.state;
			InspectedEvent.Invoke();
			if (deleteItemAfterUse)
			{
				GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>().RemoveItem(item);
			}
			return true;
		}
		return false;
	}
}
