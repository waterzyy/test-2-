using NodeCanvas.Framework;
using ParadoxNotion.Design;
using RootMotion.FinalIK;
using UnityEngine;

namespace Humanoid
{
	[Name("IK New Target FFBIK Set", 0)]
	[Category("+ Humanoid")]
	public class FullBodyIKSetTarget : ActionTask<FullBodyBipedIK>
	{
		public BBParameter<Transform> Target;

		public BBParameter<FullBodyBipedEffector> EffectorType;

		protected override string info => $"{base.agentInfo} IK <b>{EffectorType.ToString()}</b> Target: <b>{Target.ToString()}</b>";

		protected override void OnExecute()
		{
			base.agent.solver.GetEffector(EffectorType.value).target = Target.value;
			EndAction();
		}
	}
}
