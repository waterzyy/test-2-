using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class UsefulMethods
{
	public static List<T> FindAndRemove<T>(this List<T> lst, Predicate<T> match)
	{
		List<T> result = lst.FindAll(match);
		lst.RemoveAll(match);
		return result;
	}

	public static void PlayClipNoRepeat(AudioClip[] clips, AudioSource source, int cached, Action<int> callback)
	{
		playClipNoRepeat(clips, source, cached, callback);
	}

	private static IEnumerator playClipNoRepeat(AudioClip[] clips, AudioSource source, int cached, Action<int> callback)
	{
		int num;
		while (true)
		{
			num = UnityEngine.Random.Range(0, clips.Length);
			if (num != cached)
			{
				break;
			}
			yield return null;
		}
		source.clip = clips[num];
		source.Play();
		callback(num);
	}

	public static T CopyComponent<T>(T original, GameObject destination) where T : Component
	{
		Type type = original.GetType();
		Component component = destination.AddComponent(type);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(component, fieldInfo.GetValue(original));
		}
		return component as T;
	}

	public static T CopyReplaceComponentFields<T>(T original, GameObject destination) where T : Component
	{
		Type type = original.GetType();
		Component component = destination.GetComponent(type);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(component, fieldInfo.GetValue(original));
		}
		return component as T;
	}

	public static T CopyReplaceComponentFields<T>(T original, T destination) where T : Component
	{
		FieldInfo[] fields = original.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(destination, fieldInfo.GetValue(original));
		}
		return destination as T;
	}

	public static void Shuffle<T>(this List<T> list, System.Random rnd)
	{
		for (int i = 0; i < list.Count; i++)
		{
			list.Swap(i, rnd.Next(i, list.Count));
		}
	}

	public static void Shuffle<T>(this System.Random rng, T[] array)
	{
		int num = array.Length;
		while (num > 1)
		{
			int num2 = rng.Next(num--);
			T val = array[num];
			array[num] = array[num2];
			array[num2] = val;
		}
	}

	public static void Swap<T>(this List<T> list, int i, int j)
	{
		T value = list[i];
		list[i] = list[j];
		list[j] = value;
	}

	public static T RandomEnumValue<T>()
	{
		Array values = Enum.GetValues(typeof(T));
		return (T)values.GetValue(new System.Random().Next(values.Length));
	}

	public static T[] GameObjectArrayToType<T>(GameObject[] gameObjectArray)
	{
		T[] array = new T[gameObjectArray.Length];
		for (int i = 0; i < gameObjectArray.Length; i++)
		{
			array[i] = gameObjectArray[i].GetComponent<T>();
		}
		return array;
	}

	public static int RandomIndexNoRepeat(int current, int max)
	{
		int num = UnityEngine.Random.Range(0, max);
		if (num == current)
		{
			return RandomIndexNoRepeat(current, max);
		}
		return num;
	}

	public static bool CameraCheckInFrustum(Vector3 checkPosition, Collider checkCollider, LayerMask layers, bool testMe)
	{
		if (GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(Camera.main), checkCollider.bounds))
		{
			return CameraCheckLineCast(checkPosition, checkCollider, layers, testMe);
		}
		return false;
	}

	public static bool CameraCheckLineCast(Vector3 checkPosition, Collider checkCollider, LayerMask layers, bool testMe)
	{
		bool result = false;
		if (testMe)
		{
			Debug.DrawLine(Camera.main.transform.position, checkPosition, Color.blue);
		}
		if (Physics.Linecast(Camera.main.transform.position, checkPosition, out var hitInfo, layers))
		{
			if (testMe)
			{
				Debug.Log(hitInfo.collider.gameObject);
			}
			if (testMe)
			{
				Debug.Log(hitInfo.collider);
			}
			result = ((hitInfo.collider == checkCollider) ? true : false);
		}
		return result;
	}

	public static T Next<T>(this T src) where T : struct
	{
		if (!typeof(T).IsEnum)
		{
			throw new ArgumentException($"Argumnent {typeof(T).FullName} is not an Enum");
		}
		T[] array = (T[])Enum.GetValues(src.GetType());
		int num = Array.IndexOf(array, src) + 1;
		if (array.Length != num)
		{
			return array[num];
		}
		return array[0];
	}

	public static T ParseEnum<T>(string value)
	{
		return (T)Enum.Parse(typeof(T), value, ignoreCase: true);
	}

	public static Transform[] FindAllTransformsWithTag(string tag)
	{
		return (from go in GameObject.FindGameObjectsWithTag(tag)
			select go.transform).ToArray();
	}

	public static T ArrayRandom<T>(IList<T> array)
	{
		return array[UnityEngine.Random.Range(0, array.Count)];
	}

	public static void ClampRotationZ(Transform transform, float minAngle, float maxAngle, float clampAroundAngle = 0f)
	{
		clampAroundAngle += 180f;
		float angle = transform.rotation.eulerAngles.z - clampAroundAngle;
		angle = WrapAngle(angle);
		angle -= 180f;
		angle = Mathf.Clamp(angle, minAngle, maxAngle);
		angle += 180f;
		transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, angle + clampAroundAngle);
	}

	private static float WrapAngle(float angle)
	{
		while (angle < 0f)
		{
			angle += 360f;
		}
		return Mathf.Repeat(angle, 360f);
	}

	public static float ClampAngle(float currentValue, float minAngle, float maxAngle, float clampAroundAngle = 0f)
	{
		float num;
		for (num = currentValue - (clampAroundAngle + 180f); num < 0f; num += 360f)
		{
		}
		num = Mathf.Repeat(num, 360f);
		return Mathf.Clamp(num - 180f, minAngle, maxAngle) + 360f + clampAroundAngle;
	}
}
