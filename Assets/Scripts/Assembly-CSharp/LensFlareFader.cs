using System.Collections;
using DG.Tweening;
using UnityEngine;

public class LensFlareFader : MonoBehaviour
{
	public float FadeSpeed = 3f;

	public float WaitTime = 3f;

	public float BrightnessMax = 1.5f;

	public float BrightnessMin = 1f;

	private LensFlare lensFlare;

	private void OnEnable()
	{
		lensFlare = GetComponent<LensFlare>();
		StartCoroutine(faderLoop());
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private IEnumerator faderLoop()
	{
		yield return new WaitForSeconds(Random.Range(0.25f, WaitTime));
		while (true)
		{
			DOTween.To(() => lensFlare.brightness, (float x) =>
			{
				lensFlare.brightness = x;
			}, BrightnessMax, FadeSpeed);
			yield return new WaitForSeconds(FadeSpeed);
			yield return new WaitForSeconds(0.25f);
			DOTween.To(() => lensFlare.brightness, (float x) =>
			{
				lensFlare.brightness = x;
			}, BrightnessMin, FadeSpeed);
			yield return new WaitForSeconds(FadeSpeed);
			yield return new WaitForSeconds(0.25f);
		}
	}
}
