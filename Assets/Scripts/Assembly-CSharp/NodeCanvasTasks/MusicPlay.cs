using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Category("Audio")]
	public class MusicPlay : ActionTask
	{
		public enum StateType
		{
			Play = 0,
			Stop = 1
		}

		public BBParameter<AudioSource> MusicAudioSource;

		public BBParameter<float> TransitionTime = 10f;

		public BBParameter<StateType> State;

		protected override string info => $"<b>{State.ToString()}</b> Music <b>{MusicAudioSource.ToString()}</b>";

		protected override void OnExecute()
		{
			switch (State.value)
			{
			case StateType.Play:
				if (Message.PlayMusicEvent != null)
				{
					Message.PlayMusicEvent(MusicAudioSource.value);
				}
				if (Message.TransitionTimeMusicEvent != null)
				{
					Message.TransitionTimeMusicEvent(TransitionTime.value);
				}
				break;
			case StateType.Stop:
				if (Message.StopMusicEvent != null)
				{
					Message.StopMusicEvent(TransitionTime.value);
				}
				break;
			}
			EndAction();
		}
	}
}
