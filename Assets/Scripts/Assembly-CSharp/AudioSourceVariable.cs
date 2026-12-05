using System;
using DG.Tweening;
using UnityEngine;

[Serializable]
public class AudioSourceVariable
{
	public AudioSource AudioSource;

	public Vector2 Pitch = new Vector2(1f, 1f);

	public Vector2 Volume = new Vector2(1f, 1f);

	public float volumeExplicit
	{
		get
		{
			return AudioSource.volume;
		}
		set
		{
			AudioSource.volume = value;
			Volume.x = value;
			Volume.y = value;
		}
	}

	public float pitchexplicit
	{
		get
		{
			return AudioSource.pitch;
		}
		set
		{
			AudioSource.pitch = value;
			Pitch.x = value;
			Pitch.y = value;
		}
	}

	public AudioClip clip
	{
		get
		{
			return AudioSource.clip;
		}
		set
		{
			AudioSource.clip = value;
		}
	}

	public bool isPlaying => AudioSource.isPlaying;

	public bool mute
	{
		get
		{
			return AudioSource.mute;
		}
		set
		{
			AudioSource.mute = value;
		}
	}

	public AudioSourceVariable(AudioSource source, Vector2 volume, Vector2 pitch)
	{
		AudioSource = source;
		Volume = volume;
		Pitch = pitch;
	}

	public void Play()
	{
		AudioSource.pitch = UnityEngine.Random.Range(Pitch.x, Pitch.y);
		AudioSource.volume = UnityEngine.Random.Range(Volume.x, Volume.y);
		AudioSource.Play();
	}

	public void Play(AudioClip clip)
	{
		AudioSource.clip = clip;
		Play();
	}

	public void Play(AudioClip clip, float volume)
	{
		volumeExplicit = volume;
		Play(clip);
	}

	public void PlayBypass(AudioClip clip)
	{
		AudioSource.clip = clip;
		AudioSource.Play();
	}

	public void PlayFade(AudioClip clip, float duration)
	{
		AudioSource.clip = clip;
		AudioSource.volume = 0f;
		AudioSource.pitch = UnityEngine.Random.Range(Pitch.x, Pitch.y);
		float endValue = UnityEngine.Random.Range(Volume.x, Volume.y);
		AudioSource.Play();
		AudioSource.DOKill();
		AudioSource.DOFade(endValue, duration);
	}

	public void Stop()
	{
		AudioSource.Stop();
	}

	public void StopFade(float duration)
	{
		AudioSource.DOKill();
		AudioSource.DOFade(0f, duration).OnComplete(() =>
		{
			AudioSource.Stop();
		});
	}
}
