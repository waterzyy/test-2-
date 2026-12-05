using MEC;
using UnityEngine;

public class Rotate : MonoBehaviour
{
	public Vector3 rotation;

	[SerializeField]
	private bool local;

	private new Transform transform;

	private void Start()
	{
		transform = base.transform;
		Timing.RunCoroutine(MecUtil.Update(mecUpdate, this), Segment.Update);
	}

	private void mecUpdate()
	{
		if (local)
		{
			transform.Rotate(rotation * Time.deltaTime, Space.Self);
		}
		else
		{
			transform.Rotate(rotation * Time.deltaTime);
		}
	}
}
