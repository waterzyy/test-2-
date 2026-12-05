using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Category("Movement")]
	public class ParentTo : ActionTask<Transform>
	{
		public BBParameter<Transform> Target;

		protected override string info => $"Parent: <b>{base.agentInfo}</b> to <b>{Target.ToString()}</b>";

		protected override void OnExecute()
		{
			base.agent.SetParent(Target.value);
			EndAction();
		}
	}
}
