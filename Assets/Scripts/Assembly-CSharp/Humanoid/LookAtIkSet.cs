using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using RootMotion.FinalIK;
using UnityEngine;

namespace Humanoid
{
	[Name("IK LookAtIK Set all", 0)]
	[Category("+ Humanoid")]
	public class LookAtIkSet : ActionTask<LookAtIK>
	{
		public BBParameter<Transform> Target;

		public BBParameter<float> Weight;

		public BBParameter<float> BodyWeight;

		public BBParameter<float> HeadWeight;

		public BBParameter<float> EyesWeight;

		public BBParameter<float> ClampWeight;

		public BBParameter<float> ClampWeightHead;

		public BBParameter<float> ClampWeightEyes;

		public BBParameter<int> ClampSmoothing;

		public BBParameter<float> duration = 0.5f;

		public BBParameter<bool> fromZero;

		protected override void OnExecute()
		{
			if (fromZero.value)
			{
				Weight.value = 0f;
			}
			base.agent.solver.target = Target.value;
			base.agent.solver.bodyWeight = BodyWeight.value;
			base.agent.solver.headWeight = HeadWeight.value;
			base.agent.solver.eyesWeight = EyesWeight.value;
			base.agent.solver.clampWeight = ClampWeight.value;
			base.agent.solver.clampWeightHead = ClampWeightHead.value;
			base.agent.solver.clampWeightEyes = ClampWeightEyes.value;
			base.agent.solver.clampSmoothing = ClampSmoothing.value;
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
			EndAction();
		}
	}
}
