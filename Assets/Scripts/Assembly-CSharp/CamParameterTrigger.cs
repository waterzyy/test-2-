using System.Collections.Generic;
using UnityEngine;

public class CamParameterTrigger : MonoBehaviour
{
	[Header("Dolly Cam")]
	public Transform navTarget;

	public float fovGoal = 60f;

	public float cameraHeight = 2f;

	public float navSpeed = 2f;

	public float stoppingDist = 0.1f;

	public List<CamParameterTrigger> warpIfPlayerCameFrom;

	public Room room;

	public bool warpHeight;

	[Header("Follow Player")]
	public bool followPlayer;

	public float navSpeedWalk = 2f;

	public float navSpeedRun = 4f;

	public float stoppingDistFollow = 1f;

	public bool rotateWithPlayer;

	public Vector3 followPlayerEuler;

	public Vector3 behindPlayerFollowOffset = Vector3.forward * -2f;

	public Vector3 inFrontPlayerFollowOffset = Vector3.forward * -5f;

	[Header("Fixed Cam")]
	[HelpBox("If the fixedCamPt is empty, it's autocreated from the navTarget + height", HelpBoxMessageType.None)]
	public bool isFixedOverride;

	public Transform fixedCamPt;

	public bool lookAtPlayer = true;

	[Header("Zoom")]
	public bool canZoom;

	public Vector2 distanceMinMax = new Vector2(6f, 12f);

	public float zoomMax = 30f;

	private void Start()
	{
		if (navTarget == null)
		{
			navTarget = base.transform;
		}
		if (fixedCamPt == null)
		{
			fixedCamPt = new GameObject("FixedCamPt").transform;
			fixedCamPt.SetPositionAndRotation(navTarget.position, navTarget.rotation);
			fixedCamPt.position = fixedCamPt.position.AddY(cameraHeight);
			fixedCamPt.SetParent(base.transform);
		}
		if (lookAtPlayer)
		{
			fixedCamPt.gameObject.AddComponent<LookAt>().target = PlayerManager.CamLookAtPt;
		}
	}

	private void OnTriggerEnter(Collider you)
	{
		if (you.CompareTag("Player"))
		{
			CamDollyGameplay.EnterCamTrigger(this);
		}
	}

	private void OnTriggerStay(Collider you)
	{
		if (you.CompareTag("Player"))
		{
			CamDollyGameplay.StayCamTrigger(this);
			PlayerManager.FixedCamPtGameplay = fixedCamPt;
		}
	}
}
