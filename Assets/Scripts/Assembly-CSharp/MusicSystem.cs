using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class MusicSystem : MonoBehaviour
{
	[SerializeField]
	private List<AudioSource> audioTracks = new List<AudioSource>();

	[SerializeField]
	private float transitionTime = 3f;

	[ReadOnly]
	[SerializeField]
	private AudioSource currentlyPlaying;

	private Dictionary<AudioSource, float> maxVolumeLevels;

	private void OnEnable()
	{
		Message.PlayMusicEvent = (Action<AudioSource>)Delegate.Combine(Message.PlayMusicEvent, new Action<AudioSource>(Play));
		Message.StopMusicEvent = (Action<float>)Delegate.Combine(Message.StopMusicEvent, new Action<float>(Stop));
		Message.TransitionTimeMusicEvent = (Action<float>)Delegate.Combine(Message.TransitionTimeMusicEvent, new Action<float>(TransitionTimeSet));
	}

	private void OnDisable()
	{
		Message.PlayMusicEvent = (Action<AudioSource>)Delegate.Remove(Message.PlayMusicEvent, new Action<AudioSource>(Play));
		Message.StopMusicEvent = (Action<float>)Delegate.Remove(Message.StopMusicEvent, new Action<float>(Stop));
		Message.TransitionTimeMusicEvent = (Action<float>)Delegate.Remove(Message.TransitionTimeMusicEvent, new Action<float>(TransitionTimeSet));
	}

	private void Start()
	{
		maxVolumeLevels = new Dictionary<AudioSource, float>();
		foreach (AudioSource audioTrack in audioTracks)
		{
			maxVolumeLevels.Add(audioTrack, audioTrack.volume);
		}
	}

	public void Play(AudioSource newAudio)
	{
		Debug.Log(newAudio?.ToString() + " new music");
		if (!(newAudio == null) && maxVolumeLevels.ContainsKey(newAudio) && !(newAudio == currentlyPlaying))
		{
			Stop(transitionTime);
			newAudio.DOKill();
			currentlyPlaying = newAudio;
			currentlyPlaying.Play();
			currentlyPlaying.volume = 0f;
			currentlyPlaying.DOFade(maxVolumeLevels[currentlyPlaying], transitionTime);
		}
	}

	public void Stop(float fadeTime)
	{
		if (!(currentlyPlaying == null))
		{
			currentlyPlaying.DOKill();
			if (fadeTime > 0f)
			{
				currentlyPlaying.DOFade(0f, fadeTime);
			}
			else
			{
				currentlyPlaying.Stop();
			}
			currentlyPlaying = null;
		}
	}

	public void TransitionTimeSet(float newTransitionTime)
	{
		transitionTime = newTransitionTime;
	}
}
