using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Camera")]
	[Icon("DOTTween", true, "")]
	public class TweenFov : ActionTask<Camera>
	{
		public BBParameter<float> targetFov;

		public BBParameter<float> delay = 0f;

		public BBParameter<float> duration = 0.5f;

		public Ease easeType = Ease.Linear;

		public bool waitActionFinish = true;

		private string id;

		protected override string info => $"Tween {base.agentInfo} fov to {targetFov.ToString()}";

		protected override void OnExecute()
		{
			base.agent.DOFieldOfView(targetFov.value, duration.value);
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
	}
}
