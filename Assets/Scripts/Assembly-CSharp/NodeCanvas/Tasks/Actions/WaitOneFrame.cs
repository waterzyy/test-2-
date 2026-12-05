using System.Collections.Generic;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvas.Tasks.Actions
{
	[Category("✫ Utility")]
	public class WaitOneFrame : ActionTask
	{
		protected override void OnExecute()
		{
			Timing.RunCoroutine(waitOneFrame());
		}

		private IEnumerator<float> waitOneFrame()
		{
			yield return float.NegativeInfinity;
			EndAction();
		}
	}
}
