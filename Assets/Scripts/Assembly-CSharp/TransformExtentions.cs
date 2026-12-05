using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public static class TransformExtentions
{
	public static void SetParent(this Transform transform, Transform newParent, Vector3 localPosition, Vector3 localEulerAngles)
	{
		transform.SetParentZero(newParent);
		transform.localPosition = localPosition;
		transform.localEulerAngles = localEulerAngles;
	}

	public static void SetParentZero(this Transform transform, Transform newParent)
	{
		transform.parent = newParent;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
	}

	public static void SetTo(this Transform transform, Transform setTo)
	{
		transform.SetPositionAndRotation(setTo.position, setTo.rotation);
	}

	public static void AddPosY(this Transform transform, float newY)
	{
		transform.position = new Vector3(transform.position.x, transform.position.y + newY, transform.position.z);
	}

	public static void AddPosX(this Transform transform, float newX)
	{
		transform.position = new Vector3(transform.position.x + newX, transform.position.y, transform.position.z);
	}

	public static void AddPosZ(this Transform transform, float newZ)
	{
		transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + newZ);
	}

	public static void AddLocalPosX(this Transform transform, float newX)
	{
		transform.localPosition = new Vector3(transform.localPosition.x + newX, transform.localPosition.y, transform.localPosition.z);
	}

	public static void AddLocalPosZ(this Transform transform, float newZ)
	{
		transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z + newZ);
	}

	public static void AddLocalEulerZ(this Transform transform, float newZ)
	{
		transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, transform.localEulerAngles.z + newZ);
	}

	public static void LookAt(this Transform transform, Transform lookAt, bool lockY)
	{
		Vector3 position = lookAt.position;
		position.y = transform.position.y;
		transform.LookAt(position);
	}

	public static Tweener DORotateY(this Transform transform, Vector3 angle, float duraton)
	{
		Vector3 endValue = new Vector3(0f, angle.y, 0f);
		return transform.DORotate(endValue, duraton);
	}

	public static void LookAtLocal(this Transform transform, Transform lookAt)
	{
		Vector3 position = lookAt.position;
		Vector3 position2 = transform.InverseTransformPoint(lookAt.position);
		position2.y = 0f;
		position = transform.TransformPoint(position2);
		transform.LookAt(position);
	}

	public static Vector2 PosXZVec2(this Transform transform)
	{
		return new Vector2(transform.position.x, transform.position.z);
	}

	public static Vector3 PosXZVec3(this Transform transform)
	{
		return new Vector3(transform.position.x, 0f, transform.position.z);
	}

	public static Vector2 ForwardXZ(this Transform transform)
	{
		return new Vector2(transform.forward.x, transform.forward.z);
	}

	public static float DistanceXZ(this Transform transform, Transform testAgainst)
	{
		return Vector2.Distance(transform.PosXZVec2(), testAgainst.PosXZVec2());
	}

	public static float DistCheap(this Transform transform, Transform otherTransform)
	{
		float num = otherTransform.position.x - transform.position.x;
		float num2 = otherTransform.position.y - transform.position.y;
		float num3 = otherTransform.position.z - transform.position.z;
		return Mathf.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public static Vector3 DirHoriz(this Transform transform, float angle)
	{
		return Quaternion.AngleAxis(angle, transform.up) * transform.forward;
	}

	public static Vector3 DirVert(this Transform transform, float angle)
	{
		return Quaternion.AngleAxis(angle, -transform.right) * transform.forward;
	}

	public static void RotateVert(this Transform transform, float angle)
	{
		transform.eulerAngles = new Vector3(transform.eulerAngles.x + (0f - angle), transform.eulerAngles.y, transform.eulerAngles.z);
	}

	public static void SetPosRotLocal(this Transform transform, Vector3 pos, Quaternion rot)
	{
		transform.localPosition = pos;
		transform.localRotation = rot;
	}

	public static void SetPosRotLocal(this Transform transform, Transform setTo)
	{
		transform.localPosition = setTo.localPosition;
		transform.localRotation = setTo.localRotation;
	}

	public static List<GameObject> FindGameObjectsByTagInChildren(this Transform parent, string tag)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.tag == tag)
			{
				list.Add(child.gameObject);
			}
			if (child.childCount > 0)
			{
				list.AddRange(child.FindGameObjectsByTagInChildren(tag));
			}
		}
		return list;
	}

	public static Transform FindDeepChild(this Transform aParent, string aName)
	{
		Transform transform = aParent.Find(aName);
		if (transform != null)
		{
			return transform;
		}
		foreach (Transform item in aParent)
		{
			transform = item.FindDeepChild(aName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
