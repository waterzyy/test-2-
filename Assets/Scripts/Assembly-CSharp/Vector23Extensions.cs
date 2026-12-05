using UnityEngine;

public static class Vector23Extensions
{
	public static Vector2 SetX(this Vector2 aVec, float aXValue)
	{
		aVec.x = aXValue;
		return aVec;
	}

	public static Vector2 SetY(this Vector2 aVec, float aYValue)
	{
		aVec.y = aYValue;
		return aVec;
	}

	public static Vector2 AddY(this Vector2 aVec, float aYValue)
	{
		aVec.y += aYValue;
		return aVec;
	}

	public static Vector2 AddX(this Vector2 aVec, float aXValue)
	{
		aVec.x += aXValue;
		return aVec;
	}

	public static float Random(this Vector2 aVec)
	{
		return UnityEngine.Random.Range(aVec.x, aVec.y);
	}

	public static float Distance2d(this Vector3 aVec, Vector3 bVec)
	{
		Vector2 a = new Vector2(aVec.x, aVec.z);
		Vector2 b = new Vector2(bVec.x, bVec.z);
		return Vector2.Distance(a, b);
	}

	public static Vector3 SetX(this Vector3 aVec, float aXValue)
	{
		aVec.x = aXValue;
		return aVec;
	}

	public static Vector3 SetY(this Vector3 aVec, float aYValue)
	{
		aVec = new Vector3(aVec.x, aYValue, aVec.z);
		return aVec;
	}

	public static Vector3 SetZ(this Vector3 aVec, float aZValue)
	{
		aVec.z = aZValue;
		return aVec;
	}

	public static Vector3 Clone(this Vector3 aVec, Vector3 bVec)
	{
		aVec = bVec;
		return aVec;
	}

	public static Vector3 AddY(this Vector3 aVec, float aYValue)
	{
		aVec.y += aYValue;
		return aVec;
	}

	public static Vector3 AddX(this Vector3 aVec, float aXValue)
	{
		aVec.x += aXValue;
		return aVec;
	}

	public static Vector3 AddZ(this Vector3 aVec, float aZValue)
	{
		aVec.z += aZValue;
		return aVec;
	}

	public static Vector3 RandomSpread(this Vector3 vec3, float minRange, float maxRange)
	{
		return new Vector3(vec3.x + UnityEngine.Random.Range(minRange, maxRange), vec3.y + UnityEngine.Random.Range(minRange, maxRange), vec3.z + UnityEngine.Random.Range(minRange, maxRange));
	}

	public static Vector3 RandomSpread(this Vector3 vec3, Vector2 range)
	{
		return vec3.RandomSpread(range.x, range.y);
	}

	public static float Distance(this Vector3 aVec, Vector3 bVec)
	{
		return Vector3.Distance(aVec, bVec);
	}

	public static Vector2 Vec3_XZ(this Vector2 aVec, Vector3 bVec)
	{
		return new Vector2(bVec.x, bVec.z);
	}

	public static bool isEqual(this Vector3 aVec, Vector3 bVec)
	{
		return aVec.isEqual(bVec, 0.05f);
	}

	public static float DistCheap(this Vector3 startVec3, Vector3 endVec3)
	{
		float num = endVec3.x - startVec3.x;
		float num2 = endVec3.y - startVec3.y;
		float num3 = endVec3.z - startVec3.z;
		return Mathf.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public static float DistCheap2d(this Vector3 startVec3, Vector3 endVec3)
	{
		float num = endVec3.x - startVec3.x;
		float num2 = endVec3.z - startVec3.z;
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	public static bool isEqual(this Vector3 aVec, Vector3 bVec, float precision)
	{
		bool result = true;
		if (Mathf.Abs(aVec.x - bVec.x) > precision)
		{
			result = false;
		}
		if (Mathf.Abs(aVec.y - bVec.y) > precision)
		{
			result = false;
		}
		if (Mathf.Abs(aVec.z - bVec.z) > precision)
		{
			result = false;
		}
		return result;
	}

	public static Quaternion Clone(this Quaternion aQuant, Quaternion bQuant)
	{
		aQuant = bQuant;
		return aQuant;
	}
}
