using DG.Tweening;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Tween")]
	[Icon("DOTTween", true, "")]
	public class TweenShake : ActionTask<Transform>
	{
		public BBParameter<float> PosStrength;

		public BBParameter<float> RotStrength;

		public BBParameter<int> Vibrato = 10;

		public BBParameter<float> Randomness = 90f;

		public BBParameter<bool> FadeOut;

		public BBParameter<float> delay = 0f;

		public BBParameter<float> duration = 0.5f;

		public bool waitActionFinish = true;

		public bool ignoreTimeScale = true;

		private string id;

		protected override string info => $"Tween Shake {base.agentInfo} Strength {PosStrength}";

		protected override void OnExecute()
		{
			Tween t = null;
			Tween t2 = null;
			if (PosStrength.value > 0f)
			{
				t = base.agent.DOShakePosition(duration.value, PosStrength.value, Vibrato.value, Randomness.value, FadeOut.value);
			}
			if (RotStrength.value > 0f)
			{
				t2 = base.agent.DOShakePosition(duration.value, RotStrength.value, Vibrato.value, Randomness.value, FadeOut.value);
			}
			if (ignoreTimeScale)
			{
				t.SetUpdate(isIndependentUpdate: true);
				t2.SetUpdate(isIndependentUpdate: true);
			}
			t.SetId(id);
			if (!waitActionFinish)
			{
				EndAction();
			}
			else if (ignoreTimeScale)
			{
				Timing.CallDelayed(duration.value + delay.value, Segment.RealtimeUpdate, () =>
				{
					EndAction();
				});
			}
		}

		protected override void OnUpdate()
		{
			if (base.elapsedTime >= duration.value + delay.value)
			{
				EndAction();
			}
		}

		protected override void OnStop()
		{
			if (waitActionFinish)
			{
				DOTween.Kill(id);
			}
		}
	}
}
