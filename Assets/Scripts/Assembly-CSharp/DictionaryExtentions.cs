using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DictionaryExtentions
{
	public static IEnumerable<TValue> RandomValues<TKey, TValue>(IDictionary<TKey, TValue> dict)
	{
		System.Random rand = new System.Random();
		List<TValue> values = dict.Values.ToList();
		int size = dict.Count;
		while (true)
		{
			yield return values[rand.Next(size)];
		}
	}

	public static TKey RandomKey<TKey, TValue>(this Dictionary<TKey, TValue> dict)
	{
		TKey[] array = dict.Keys.ToArray();
		return array[UnityEngine.Random.Range(0, array.Length)];
	}
}
