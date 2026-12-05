using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.AI;

namespace Humanoid
{
	[Name("Warp NavAgent", 0)]
	[Category("+ Humanoid")]
	public class WarpNavAgent : ActionTask<Transform>
	{
		public BBParameter<Transform> WarpTo;

		protected override string info => $"{base.agentInfo} Warp To: <b>{WarpTo.ToString()}</b>";

		protected override void OnExecute()
		{
			base.agent.GetComponent<NavMeshAgent>().enabled = false;
			Timing.CallDelayed(float.NegativeInfinity, () =>
			{
				base.agent.SetPositionAndRotation(WarpTo.value.position, WarpTo.value.rotation);
				base.agent.GetComponent<NavMeshAgent>().enabled = true;
				EndAction();
			});
		}
	}
}
