using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("GameObject")]
	public class ActivateGameObject : ActionTask<Transform>
	{
		public BBParameter<bool> Active;

		public BBParameter<float> Delay;

		protected override string info => $"<b>Activate:</b> {base.agentInfo} is {Active.value}";

		protected override void OnExecute()
		{
			Timing.CallDelayed(Delay.value, () =>
			{
				toogle();
			});
			EndAction();
		}

		private void toogle()
		{
			base.agent.gameObject.SetActive(Active.value);
		}
	}
}
