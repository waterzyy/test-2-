using System.Collections.Generic;
using MEC;
using UnityEngine;

public class PhotoCollectionManager : MonoBehaviour
{
	public List<Photo> PhotosToTake = new List<Photo>();

	[SerializeField]
	private LayerMask photoLayers;

	[SerializeField]
	private AudioSource photoCollectedAudio;

	[SerializeField]
	private bool testMe;

	private CoroutineHandle photoTakenMessageCoroutine;

	public void PhotoCollectionCheck(Transform focusPt)
	{
		foreach (Photo item in PhotosToTake)
		{
			int num = 0;
			if (item.CollectedCheckmarkUI.activeSelf)
			{
				continue;
			}
			foreach (Collider item2 in item.CollidersInFrame)
			{
				if (!UsefulMethods.CameraCheckInFrustum(item2.transform.position, item2, photoLayers, testMe))
				{
					break;
				}
				num++;
			}
			if (PointInOABB(focusPt.position, item.FocusBoxCollider) && num == item.CollidersInFrame.Count)
			{
				item.CollectedCheckmarkUI.SetActive(value: true);
				if (Message.HudMessageEvent != null)
				{
					Message.HudMessageEvent($"{item.Name} photo taken");
				}
				item.PhotoTakenEvent.Invoke();
				photoCollectedAudio.Play();
				break;
			}
		}
	}

	private bool PointInOABB(Vector3 point, BoxCollider box)
	{
		point = box.transform.InverseTransformPoint(point) - box.center;
		float num = box.size.x * 0.5f;
		float num2 = box.size.y * 0.5f;
		float num3 = box.size.z * 0.5f;
		if (point.x < num && point.x > 0f - num && point.y < num2 && point.y > 0f - num2 && point.z < num3 && point.z > 0f - num3)
		{
			return true;
		}
		return false;
	}
}
