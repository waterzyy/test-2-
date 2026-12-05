using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;

public class EventTriggerDist : MonoBehaviour
{
	public string tagToTrigger = "Player";

	[SerializeField]
	private float dist = 1f;

	[SerializeField]
	private float delay;

	[SerializeField]
	private float windDown;

	[SerializeField]
	private bool loop;

	[SerializeField]
	private bool autoSetDist;

	[SerializeField]
	private bool isBusy;

	[SerializeField]
	private bool inRange;

	public UnityEvent OnEnter;

	private CoroutineHandle updateHandle;

	private new Transform transform;

	[SerializeField]
	private Transform player;

	private void OnEnable()
	{
		init();
		updateHandle = Timing.RunCoroutine(mecUpdate(), "EventTriggerDistance");
	}

	private void OnDisable()
	{
		Timing.KillCoroutines(updateHandle);
	}

	public void DisableTrigger()
	{
		inRange = false;
		base.gameObject.SetActive(value: false);
	}

	private void init()
	{
		if (!(transform != null))
		{
			transform = base.transform;
			if (autoSetDist)
			{
				dist = transform.localScale.x / 2f;
			}
			if (player == null)
			{
				player = GameObject.FindGameObjectWithTag(tagToTrigger.ToString()).transform;
			}
		}
	}

	private IEnumerator<float> mecUpdate()
	{
		while (true)
		{
			yield return float.NegativeInfinity;
			if (isBusy)
			{
				continue;
			}
			if (inRange && !loop)
			{
				break;
			}
			if (transform.DistCheap(player) < dist)
			{
				if (!inRange)
				{
					inRange = true;
					OnEnter.Invoke();
				}
			}
			else
			{
				inRange = false;
			}
		}
	}

	public void SetAgent(Transform newPlayer)
	{
		player = newPlayer;
	}

	private void OnDrawGizmos()
	{
		Color yellow = Color.yellow;
		yellow.a = 0.2f;
		Gizmos.color = yellow;
		Gizmos.DrawSphere(base.transform.position, dist);
	}
}
