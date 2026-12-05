using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;

[Serializable]
public class AudioSourceRandomClip : AudioSourceVariable
{
	public Vector2 LoopPauseTime = new Vector2(0f, 0f);

	[SerializeField]
	private AudioClip[] clips;

	private CoroutineHandle loopCoroutine;

	public AudioSourceRandomClip(AudioSource source, Vector2 volume, Vector2 pitch)
		: base(source, volume, pitch)
	{
	}

	public void PlayLoopRandom()
	{
		loopCoroutine = Timing.RunCoroutine(loop(0f));
	}

	public void PlayLoopRandomFade(float duration)
	{
		loopCoroutine = Timing.RunCoroutine(loop(duration));
	}

	public void StopLoopRandom()
	{
		Timing.KillCoroutines(loopCoroutine);
	}

	private IEnumerator<float> loop(float fadeDuration)
	{
		if (fadeDuration > 0f)
		{
			PlayRandom(fadeDuration);
		}
		while (true)
		{
			if (!base.isPlaying)
			{
				yield return Timing.WaitForSeconds(UnityEngine.Random.Range(LoopPauseTime.x, LoopPauseTime.y));
				PlayRandom();
			}
			yield return float.NegativeInfinity;
		}
	}

	public void PlayRandom()
	{
		Play(clips[UnityEngine.Random.Range(0, clips.Length)]);
	}

	public void PlayRandom(float fadeDuration)
	{
		PlayFade(clips[UnityEngine.Random.Range(0, clips.Length)], fadeDuration);
	}
}
