using UnityEngine;

public class AttachedAudio
{
	public AudioSource attachedAudioSource;

	public float frameIndex;

	public float fps;

	public bool togglePlay = true;

	public void Play()
	{
		if ((bool)attachedAudioSource && !attachedAudioSource.isPlaying)
		{
			attachedAudioSource.Play();
		}
	}

	public void Sync()
	{
		if ((bool)attachedAudioSource)
		{
			attachedAudioSource.time = frameIndex / fps;
		}
	}
}
