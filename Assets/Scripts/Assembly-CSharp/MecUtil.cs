using System;
using System.Collections.Generic;
using UnityEngine;

public static class MecUtil
{
	public static IEnumerator<float> Update(Action func, MonoBehaviour scr)
	{
		GameObject cached = scr.gameObject;
		yield return float.NegativeInfinity;
		while (cached != null)
		{
			if (cached.activeInHierarchy && scr.enabled)
			{
				func();
			}
			yield return float.NegativeInfinity;
		}
	}
}
