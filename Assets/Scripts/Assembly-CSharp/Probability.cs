using System;
using System.Collections.Generic;
using UnityEngine;

public class Probability
{
	public enum Type
	{
		Never0 = 0,
		LowVery1 = 1,
		Low5 = 2,
		Mid10 = 3,
		High25 = 4,
		Always100 = 5
	}

	public static Dictionary<Type, int> Value = new Dictionary<Type, int>
	{
		{
			Type.Never0,
			0
		},
		{
			Type.LowVery1,
			3
		},
		{
			Type.Low5,
			5
		},
		{
			Type.Mid10,
			10
		},
		{
			Type.High25,
			20
		},
		{
			Type.Always100,
			100
		}
	};

	public static bool Calculate(Type probability)
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		if (UnityEngine.Random.Range(0, 100) < Value[probability])
		{
			return true;
		}
		return false;
	}

	public static bool Calculate(float probability)
	{
		probability = Mathf.Clamp(probability, 0f, 100f);
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		if ((float)UnityEngine.Random.Range(0, 100) < probability)
		{
			return true;
		}
		return false;
	}

	public static bool CoinFlip()
	{
		return Calculate(50f);
	}
}
