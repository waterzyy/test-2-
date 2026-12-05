using UnityEngine;

public class LookAt : MonoBehaviour
{
	public Transform target;

	private new Transform transform;

	[SerializeField]
	private float smoothing = -1f;

	private void Awake()
	{
		transform = base.transform;
	}

	private void LateUpdate()
	{
		if (smoothing <= 0f)
		{
			transform.LookAt(target);
			return;
		}
		Vector3 forward = target.position - transform.position;
		transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(forward), Time.time * smoothing);
	}
}
