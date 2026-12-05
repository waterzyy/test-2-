using System;
using DG.Tweening;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Tween")]
	[Icon("DOTTween", true, "")]
	public class TweenTransform : ActionTask<Transform>
	{
		public BBParameter<Transform> Target;

		public BBParameter<bool> Pos;

		public BBParameter<bool> Rot;

		public BBParameter<bool> Scale;

		public BBParameter<float> delay = 0f;

		public BBParameter<float> duration = 0.5f;

		public Ease easeType = Ease.Linear;

		public bool useSnapping;

		public bool local;

		public bool waitActionFinish = true;

		public bool ignoreTimeScale = true;

		private string idPos;

		private string idRot;

		protected override string info => string.Format("Tween {0} Transform {1}", base.agentInfo, (Target.value == null) ? "null" : Target.value.name);

		protected override void OnExecute()
		{
			base.agent.DOKill();
			Tween t = null;
			Tween t2 = null;
			if (local)
			{
				if (Pos.value)
				{
					t = base.agent.DOLocalMove(Target.value.localPosition, duration.value, useSnapping);
				}
				if (Rot.value)
				{
					t2 = base.agent.DOLocalRotate(Target.value.localEulerAngles, duration.value);
				}
			}
			else
			{
				if (Pos.value)
				{
					t = base.agent.DOMove(Target.value.position, duration.value, useSnapping);
				}
				if (Rot.value)
				{
					t2 = base.agent.DORotate(Target.value.eulerAngles, duration.value);
				}
			}
			if (Scale.value)
			{
				t2 = base.agent.DOScale(Target.value.localScale, duration.value);
			}
			t.SetDelay(delay.value);
			t.SetEase(easeType);
			if (ignoreTimeScale)
			{
				t.SetUpdate(isIndependentUpdate: true);
			}
			idPos = Guid.NewGuid().ToString();
			t.SetId(idPos);
			t2.SetDelay(delay.value);
			t2.SetEase(easeType);
			if (ignoreTimeScale)
			{
				t2.SetUpdate(isIndependentUpdate: true);
			}
			idRot = Guid.NewGuid().ToString();
			t2.SetId(idPos);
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
				DOTween.Kill(idPos);
				DOTween.Kill(idRot);
			}
		}
	}
}
