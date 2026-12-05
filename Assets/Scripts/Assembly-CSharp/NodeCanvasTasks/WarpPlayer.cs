using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Category("+ Player")]
	public class WarpPlayer : ActionTask
	{
		public BBParameter<Transform> Target;

		public BBParameter<bool> MatchRotation;

		public BBParameter<Vector3> Offset;

		private Transform player;

		protected override string info => $"Warp Player to <b>{Target.ToString()}</b>";

		protected override void OnExecute()
		{
			player = GameObject.FindGameObjectWithTag("Player").transform;
			player.gameObject.SetActive(value: false);
			player.position = Target.value.position + Offset.value;
			if (MatchRotation.value)
			{
				player.rotation = Target.value.rotation;
			}
			player.gameObject.SetActive(value: true);
			EndAction();
		}
	}
}
