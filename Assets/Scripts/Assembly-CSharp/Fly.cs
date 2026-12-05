using UnityEngine;

public class Fly : MonoBehaviour
{
	public bool debug;

	public float forwardSpeed;

	public float angularSpeed;

	public Vector3 targetPosition;

	private Transform thisTransform;

	private void Awake()
	{
		thisTransform = base.transform;
	}

	public void UpdateMove()
	{
		thisTransform.rotation = Quaternion.Lerp(thisTransform.rotation, Quaternion.LookRotation(targetPosition - thisTransform.position), angularSpeed * Time.deltaTime);
		thisTransform.position += thisTransform.forward * forwardSpeed * Time.deltaTime;
		if (debug)
		{
			Debug.DrawLine(thisTransform.position, targetPosition, Color.white);
		}
	}
}
