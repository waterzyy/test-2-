using MEC;
using UnityEngine;
using UnityEngine.Events;

public class EventTrigger : MonoBehaviour
{
	public string tagToTrigger = "Player";

	public Probability.Type Probability = global::Probability.Type.Always100;

	[ReadOnly]
	public int ProbabilityActual;

	[SerializeField]
	private float delay;

	[SerializeField]
	private float windDown;

	public bool isBusy;

	[SerializeField]
	private bool loop;

	public UnityEvent OnEnter;

	public UnityEvent OnExit;

	public UnityEvent OnStay;

	private void Start()
	{
		ProbabilityActual = global::Probability.Value[Probability];
	}

	public void OnTriggerEnter(Collider you)
	{
		if (isBusy || !you.CompareTag(tagToTrigger.ToString()))
		{
			return;
		}
		isBusy = true;
		if (global::Probability.Calculate(ProbabilityActual))
		{
			Debug.Log(true);
			Timing.CallDelayed(delay, () =>
			{
				OnEnter.Invoke();
			});
		}
		else
		{
			Debug.Log(false);
		}
		if (loop)
		{
			Timing.CallDelayed(delay + windDown, () =>
			{
				isBusy = false;
			});
		}
	}

	public void OnTriggerStay(Collider you)
	{
		if (isBusy)
		{
			return;
		}
		if (you.CompareTag(tagToTrigger.ToString()))
		{
			isBusy = true;
			Timing.CallDelayed(delay, () =>
			{
				OnStay.Invoke();
			});
		}
		if (loop)
		{
			Timing.CallDelayed(windDown, () =>
			{
				isBusy = false;
			});
		}
	}

	public void OnTriggerExit(Collider you)
	{
		if (you.CompareTag(tagToTrigger.ToString()))
		{
			Timing.CallDelayed(delay, () =>
			{
				OnExit.Invoke();
			});
		}
	}
}
