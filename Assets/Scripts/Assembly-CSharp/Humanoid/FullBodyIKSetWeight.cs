using DG.Tweening;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using RootMotion.FinalIK;

namespace Humanoid
{
	[Name("IK Weight FBBIK Set", 0)]
	[Category("+ Humanoid")]
	public class FullBodyIKSetWeight : ActionTask<FullBodyBipedIK>
	{
		public BBParameter<float> Weight;

		public BBParameter<float> duration = 0.5f;

		public BBParameter<bool> Wait;

		protected override string info => $"{base.agentInfo} IK Weight: <b>{Weight.ToString()}</b>";

		protected override void OnExecute()
		{
			if (duration.value == 0f)
			{
				base.agent.solver.IKPositionWeight = Weight.value;
			}
			else
			{
				DOTween.To(() => base.agent.solver.IKPositionWeight, (float x) =>
				{
					base.agent.solver.IKPositionWeight = x;
				}, Weight.value, duration.value);
			}
			if (Wait.value)
			{
				Timing.CallDelayed(duration.value, () =>
				{
					EndAction();
				});
			}
			else
			{
				EndAction();
			}
		}
	}
}
