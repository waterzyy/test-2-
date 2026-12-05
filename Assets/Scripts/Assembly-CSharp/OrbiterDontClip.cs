using UnityEngine;

public class OrbiterDontClip : MonoBehaviour
{
	public Transform Pivot;

	public Transform Orbiter;

	public Transform CameraPosition;

	[ReadOnly]
	public bool OrbitalCam;

	[ReadOnly]
	public Vector3 desiredOffset;

	[SerializeField]
	private float gap = 0.2f;

	[SerializeField]
	private float offset = -0.3f;

	[SerializeField]
	private bool testDebug;

	private LayerMask clippingLayers;

	private Ray clippingCheckRay;

	private void Start()
	{
		clippingLayers = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Door"));
	}

	public void ManualUpdate()
	{
		float num = 0f;
		RaycastHit hitInfo;
		if (OrbitalCam)
		{
			Orbiter.localPosition = desiredOffset;
			CameraPosition.localPosition = desiredOffset;
			clippingCheckRay.origin = Pivot.position + Orbiter.forward * gap;
			clippingCheckRay.direction = Orbiter.position - clippingCheckRay.origin;
			num = clippingCheckRay.origin.Distance(Orbiter.position);
			if (testDebug)
			{
				Debug.DrawRay(clippingCheckRay.origin, clippingCheckRay.direction * 3f, Color.yellow);
				Debug.Log(num + " distance");
			}
			Orbiter.LookAt(Pivot);
			clippingCheckRay.origin = Pivot.position;
			clippingCheckRay.direction = Orbiter.position - clippingCheckRay.origin;
			if (Physics.Raycast(clippingCheckRay, out hitInfo, 1.5f + gap, clippingLayers))
			{
				Orbiter.position = hitInfo.point + Orbiter.forward * 0.1f;
				CameraPosition.position = Orbiter.position;
			}
		}
		else
		{
			num = Vector3.Distance(Pivot.position, Pivot.position + desiredOffset);
			clippingCheckRay.origin = Pivot.position;
			clippingCheckRay.direction = Quaternion.LookRotation(Pivot.forward, Vector3.up) * (Pivot.position + desiredOffset - Pivot.position);
			if (testDebug)
			{
				Debug.DrawRay(clippingCheckRay.origin, clippingCheckRay.direction * (num + gap), Color.yellow);
			}
			if (Physics.Raycast(clippingCheckRay, out hitInfo, num + gap, clippingLayers) && hitInfo.collider != null)
			{
				CameraPosition.position = hitInfo.point + (Pivot.position - hitInfo.point) * (num + offset);
			}
			else
			{
				CameraPosition.localPosition = desiredOffset;
			}
		}
	}
}
