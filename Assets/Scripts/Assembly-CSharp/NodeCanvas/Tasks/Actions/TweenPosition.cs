using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Tween")]
	[Icon("DOTTween", true, "")]
	public class TweenPosition : ActionTask<Transform>
	{
		public BBParameter<Vector3> vector;

		public BBParameter<float> delay = 0f;

		public BBParameter<float> duration = 0.5f;

		public Ease easeType = Ease.Linear;

		public bool relative;

		public bool useSnapping;

		public bool waitActionFinish = true;

		private string id;

		protected override string info => string.Format("Tween {0} Position {1} {2}", base.agentInfo, relative ? "By" : "To", vector);

		protected override void OnExecute()
		{
			if (!relative && (base.agent.position - vector.value).sqrMagnitude <= 0.01f)
			{
				EndAction();
				return;
			}
			TweenerCore<Vector3, Vector3, VectorOptions> t = base.agent.DOMove(vector.value, duration.value, useSnapping);
			t.SetDelay(delay.value);
			t.SetEase(easeType);
			id = Guid.NewGuid().ToString();
			t.SetId(id);
			if (relative)
			{
				t.SetRelative();
			}
			if (!waitActionFinish)
			{
				EndAction();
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
