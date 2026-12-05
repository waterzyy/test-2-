using System.Collections.Generic;
using DG.Tweening;
using MEC;
using UnityEngine;

public class BounceUi : MonoBehaviour
{
	private new RectTransform transform;

	public float speed = 0.5f;

	public Vector2 dist;

	private void Start()
	{
		transform = GetComponent<RectTransform>();
		Timing.RunCoroutine(Update(), Segment.RealtimeUpdate);
	}

	private IEnumerator<float> Update()
	{
		while (true)
		{
			transform.DOMove(dist, speed).SetRelative(isRelative: true).SetUpdate(isIndependentUpdate: true);
			yield return Timing.WaitForSeconds(speed);
			transform.DOMove(-dist, speed).SetRelative(isRelative: true).SetUpdate(isIndependentUpdate: true);
			yield return Timing.WaitForSeconds(speed);
			yield return float.NegativeInfinity;
		}
	}
}
