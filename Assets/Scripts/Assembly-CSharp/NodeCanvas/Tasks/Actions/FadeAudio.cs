using DG.Tweening;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Audio")]
	public class FadeAudio : ActionTask<AudioSource>
	{
		public BBParameter<float> EndVolume;

		public BBParameter<float> Speed = 1f;

		public BBParameter<bool> WaitUntilComplete;

		public BBParameter<bool> Play;

		public BBParameter<bool> Stop;

		public BBParameter<float> ResetVolume = -1f;

		protected override string info => string.Format("Fade Audio:<b>{0}</b> to <b>{1}</b>", (base.agent == null) ? "NULL" : base.agent.name, EndVolume.value);

		protected override void OnExecute()
		{
			if (Play.value)
			{
				base.agent.Play();
			}
			base.agent.DOFade(EndVolume.value, Speed.value).OnComplete(() =>
			{
				if (Stop.value)
				{
					base.agent.Stop();
				}
				if (ResetVolume.value >= 0f)
				{
					base.agent.volume = ResetVolume.value;
				}
				if (WaitUntilComplete.value)
				{
					EndAction();
				}
			}).SetUpdate(isIndependentUpdate: true);
			if (!WaitUntilComplete.value)
			{
				EndAction();
				return;
			}
			Timing.CallDelayed(Speed.value, Segment.RealtimeUpdate, () =>
			{
				EndAction();
			});
		}
	}
}
