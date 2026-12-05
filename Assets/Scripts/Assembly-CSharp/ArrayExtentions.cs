using System.Collections.Generic;
using UnityEngine;

public static class ArrayExtentions
{
	public static int? FirstEmptyIndex<T>(this IEnumerable<T> src)
	{
		using (IEnumerator<T> enumerator = src.GetEnumerator())
		{
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == null)
				{
					return num;
				}
				num++;
			}
		}
		return null;
	}

	public static int ClampIndex(this int index, int arrayCount)
	{
		if (index >= arrayCount)
		{
			index = 0;
		}
		if (index < 0)
		{
			index = arrayCount - 1;
		}
		return index;
	}

	public static int ClampIndex(this int index, int add, int arrayCount)
	{
		index += add;
		if (index >= arrayCount)
		{
			index = 0;
		}
		if (index < 0)
		{
			index = arrayCount - 1;
		}
		return index;
	}

	public static T[] Convert<T>(this GameObject[] gameObjectArray)
	{
		T[] array = new T[gameObjectArray.Length];
		for (int i = 0; i < gameObjectArray.Length; i++)
		{
			array[i] = gameObjectArray[i].GetComponent<T>();
		}
		return array;
	}
}
