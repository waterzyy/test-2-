using UnityEngine;

public class CamTrigger : MonoBehaviour
{
	public float fov = 60f;

	public Transform CamPt;

	private Transform cameraTransform;

	private Camera camera;

	private void Awake()
	{
	}

	private void OnTriggerStay(Collider you)
	{
		PlayerManager.FixedCamPtGameplay = CamPt;
		PlayerManager.CamFovGameplay = fov;
	}

	public void SetCamPt(Transform newPt)
	{
		CamPt = newPt;
	}
}
