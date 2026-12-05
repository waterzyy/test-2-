using UnityEngine;
using UnityEngine.Events;

public class EventInspectable : MonoBehaviour, IInspect
{
	public UnityEvent StartEvent;

	[SerializeField]
	private float maxDistance = 2f;

	public float MaxDistance => maxDistance;

	private void Start()
	{
		base.gameObject.tag = "InspectableEvent";
	}

	public void Inspect()
	{
		StartEvent.Invoke();
		Debug.Log(base.name);
	}
}
