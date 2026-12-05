using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Category("Movement")]
	public class Rotate : ActionTask<Transform>
	{
		public Vector3 rotation;

		[SerializeField]
		private bool local;

		protected override string info => $"Rotate: <b>{base.agentInfo}</b>";

		protected override void OnUpdate()
		{
			if (local)
			{
				base.agent.Rotate(rotation * Time.deltaTime, Space.Self);
			}
			else
			{
				base.agent.Rotate(rotation * Time.deltaTime);
			}
			base.OnUpdate();
		}
	}
}
