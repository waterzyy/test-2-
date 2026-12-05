using UnityEngine;

public class AudioSourceRandom : MonoBehaviour
{
	public AudioSourceRandomClip Audio;

	private void Start()
	{
		if (Audio.AudioSource == null)
		{
			Audio.AudioSource = GetComponent<AudioSource>();
		}
	}

	public void PlayLoopRandom()
	{
		Audio.PlayLoopRandom();
	}

	public void PlayRandom()
	{
		Audio.PlayRandom();
	}

	public void PlayLoopRandom(float fadeTime)
	{
		Audio.PlayLoopRandomFade(fadeTime);
	}

	public void PlayRandom(float fadeTime)
	{
		Audio.PlayRandom(fadeTime);
	}

	public void Stop()
	{
		Audio.StopLoopRandom();
		Audio.Stop();
	}

	public void Stop(float fadeTime)
	{
		Audio.StopLoopRandom();
		Audio.StopFade(fadeTime);
	}
}
