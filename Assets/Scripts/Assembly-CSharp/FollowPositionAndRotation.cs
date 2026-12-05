using UnityEngine;

public class FollowPositionAndRotation : MonoBehaviour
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

	public bool isRigidbody;

	private Transform myTransform;

	private Rigidbody rigidbody;

	public UpdateType UpdateMine;

	private void Awake()
	{
		myTransform = base.transform;
		if (isRigidbody)
		{
			rigidbody = GetComponent<Rigidbody>();
		}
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
		if (isRigidbody)
		{
			if (Position)
			{
				rigidbody.position = target.position + offset;
			}
			if (Rotation)
			{
				rigidbody.rotation = target.rotation;
			}
			return;
		}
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
