using UnityEngine;

public class FollowTarget : MonoBehaviour
{
	public enum UpdateType
	{
		Update = 0,
		LateUpdate = 1,
		FixedUpdate = 2
	}

	public Transform target;

	public bool Position;

	public bool Rotation;

	public Vector3 offset = new Vector3(0f, 0f, 0f);

	public float Smoothing;

	private Transform myTransform;

	public UpdateType UpdateMine;

	private void Awake()
	{
		myTransform = base.transform;
	}

	private void Update()
	{
		if (UpdateMine == UpdateType.Update)
		{
			set();
		}
	}

	private void LateUpdate()
	{
		if (UpdateMine == UpdateType.LateUpdate)
		{
			set();
		}
	}

	private void FixedUpdate()
	{
		if (UpdateMine == UpdateType.FixedUpdate)
		{
			set();
		}
	}

	private void set()
	{
		if (Position)
		{
			if (Smoothing <= 0f)
			{
				myTransform.position = target.position + offset;
			}
			else
			{
				myTransform.position = Vector3.Lerp(myTransform.position, target.position + offset, Smoothing * Time.deltaTime);
			}
		}
		if (Rotation)
		{
			if (Smoothing <= 0f)
			{
				myTransform.rotation = target.rotation;
			}
			else
			{
				myTransform.rotation = Quaternion.Lerp(myTransform.rotation, target.rotation, Smoothing * Time.deltaTime);
			}
		}
	}
}
