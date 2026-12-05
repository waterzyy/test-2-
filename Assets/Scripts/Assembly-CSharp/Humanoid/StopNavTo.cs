using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace Humanoid
{
	[Name("Stop Nav", 0)]
	[Category("+ Humanoid")]
	public class StopNavTo : ActionTask<Transform>
	{
		private NavigationControllerModular navigationController;

		protected override string info => $"{base.agentInfo} Stop Nav";

		protected override void OnExecute()
		{
			if (navigationController == null)
			{
				navigationController = base.agent.GetComponent<NavigationControllerModular>();
			}
			navigationController.StopNav();
			EndAction();
		}
	}
}
