using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.UI;

public class Panic : MonoBehaviour
{
	public Transform Player;

	public Transform Killer;

	public Image PanicImage;

	public AudioSource KillerBeat;

	private bool panicing;

	private float killerDist = 20f;

	private float tempRate;

	private float tempMax;

	[SerializeField]
	private float distFactor = 6f;

	private bool myActive;

	private float cachedRate;

	private float cachedMin;

	private float cachedMax;

	private void Start()
	{
	}

	private IEnumerator<float> beating()
	{
		while (panicing)
		{
			KillerBeat.Play();
			KillerBeat.volume = 1f - killerDist / distFactor;
			float num = killerDist / distFactor;
			if (num <= 0f)
			{
				num = 0.2f;
			}
			yield return Timing.WaitForSeconds(num);
		}
	}

	private IEnumerator<float> panicingRotine()
	{
		while (panicing)
		{
			killerDist = Player.DistCheap(Killer);
			tempMax = (distFactor - killerDist) / distFactor;
			if (tempMax < 0.001f)
			{
				tempMax = 0.001f;
			}
			else if (tempMax > 1f)
			{
				tempMax = 1f;
			}
			ChangeRange(0f, tempMax);
			if (killerDist < distFactor)
			{
				tempRate = (distFactor - killerDist) * tempMax * 4f;
			}
			else
			{
				tempRate = 0.1f;
			}
			ChangeLoopRate(tempRate);
			yield return float.NegativeInfinity;
		}
	}

	public void PanicOn()
	{
		panicing = true;
		PanicImage.enabled = true;
		FadeLoop(PanicImage, new Color(1f, 1f, 1f, 0f), 5f, 1f, 0f);
		Timing.RunCoroutine(panicingRotine(), Segment.RealtimeUpdate);
		Timing.RunCoroutine(beating(), Segment.RealtimeUpdate);
	}

	public void PanicOff()
	{
		panicing = false;
		StopLoop();
		PanicImage.enabled = false;
	}

	public void FadeLoop(Image tempImage, Color tempColor, float rate, float max, float min)
	{
		myActive = true;
		cachedRate = rate;
		cachedMin = min;
		cachedMax = max;
		Timing.RunCoroutine(FadeLoopCoroutine(tempImage, tempColor), Segment.RealtimeUpdate);
	}

	public void StopLoop()
	{
		myActive = false;
	}

	public void ChangeLoopRate(float newRate)
	{
		cachedRate = newRate;
	}

	public void ChangeRange(float min, float max)
	{
		cachedMax = max;
		cachedMin = min;
	}

	private IEnumerator<float> FadeLoopCoroutine(Image tempImage, Color tempColor)
	{
		float alpha = 0f;
		while (myActive)
		{
			while (alpha < cachedMax && cachedMax != 0.001f)
			{
				alpha += 1f * cachedRate * Time.deltaTime;
				alpha = (tempColor.a = Mathf.Clamp01(alpha));
				tempImage.color = tempColor;
				yield return float.NegativeInfinity;
			}
			while (alpha > cachedMin && cachedMax != 0.001f)
			{
				alpha += -1f * cachedRate * Time.deltaTime;
				alpha = (tempColor.a = Mathf.Clamp01(alpha));
				tempImage.color = tempColor;
				yield return float.NegativeInfinity;
			}
			while (cachedMax == 0.001f)
			{
				alpha = (tempColor.a = 0f);
				tempImage.color = tempColor;
				yield return float.NegativeInfinity;
			}
			yield return float.NegativeInfinity;
		}
		tempColor.a = 0f;
		tempImage.color = tempColor;
	}
}
