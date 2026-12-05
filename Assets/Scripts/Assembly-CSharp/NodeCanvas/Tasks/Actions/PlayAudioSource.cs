using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Audio")]
	public class PlayAudioSource : ActionTask<AudioSource>
	{
		public enum Mode
		{
			Play = 0,
			Stop = 1,
			Pause = 2
		}

		public Mode Option;

		public BBParameter<float> Delay;

		protected override string info => $"<b>{Option.ToString()} Audio</b> {base.agentInfo}. <b>Delay:</b> {Delay.value}";

		protected override void OnExecute()
		{
			Timing.CallDelayed(Delay.value, Segment.RealtimeUpdate, () =>
			{
				handleAudio();
			});
			EndAction();
		}

		private void handleAudio()
		{
			switch (Option)
			{
			case Mode.Play:
				base.agent.Play();
				break;
			case Mode.Pause:
				base.agent.Pause();
				break;
			case Mode.Stop:
				base.agent.Stop();
				break;
			}
		}
	}
}
