using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Category("Movement")]
	public class WarpTo : ActionTask<Transform>
	{
		public BBParameter<Transform> Target;

		public BBParameter<bool> MatchRotation;

		public BBParameter<Vector3> Offset;

		protected override string info => $"Warp: <b>{base.agentInfo}</b> to <b>{Target.ToString()}</b>";

		protected override void OnExecute()
		{
			base.agent.gameObject.SetActive(value: false);
			base.agent.position = Target.value.position + Offset.value;
			if (MatchRotation.value)
			{
				base.agent.rotation = Target.value.rotation;
			}
			base.agent.gameObject.SetActive(value: true);
			EndAction();
		}
	}
}
