using System.Collections.Generic;
using MEC;
using UnityEngine;

public class Jitter : MonoBehaviour
{
	[SerializeField]
	private float rate = 1f;

	[SerializeField]
	private Vector2 xJitter;

	[SerializeField]
	private Vector2 yJitter;

	[SerializeField]
	private Vector2 zJitter;

	private Vector3 origin;

	private new Transform transform;

	private void Start()
	{
		transform = base.transform;
		origin = transform.localPosition;
		Timing.RunCoroutine(jitterLoop());
	}

	private IEnumerator<float> jitterLoop()
	{
		while (true)
		{
			transform.localPosition = origin + new Vector3(xJitter.Random(), yJitter.Random(), zJitter.Random());
			yield return Timing.WaitForSeconds(rate);
			yield return float.NegativeInfinity;
		}
	}
}
