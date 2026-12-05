using System.Collections;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Name("Fade", 0)]
	[Category("+ Scenario")]
	public class Fade : ActionTask
	{
		public BBParameter<bool> Toggle;

		public BBParameter<float> Time = 0.5f;

		public BBParameter<Color> color = Color.black;

		public BBParameter<bool> Wait = true;

		private Coroutine waitCoroutine;

		protected override string info => string.Format("<b>Fade</b> {0} {1} seconds. {2}", Toggle.value ? "On" : "Off", Time.value.ToString(), Wait.value ? "Wait" : "Don't wait");

		protected override void OnExecute()
		{
			if (Message.FadeColorEvent != null)
			{
				Message.FadeColorEvent(Toggle.value, Time.value, color.value);
			}
			if (Wait.value)
			{
				waitCoroutine = StartCoroutine(wait());
			}
			else
			{
				EndAction();
			}
		}

		private IEnumerator wait()
		{
			yield return new WaitForSecondsRealtime(Time.value);
			EndAction();
		}

		protected override void OnStop()
		{
			if (waitCoroutine != null)
			{
				StopCoroutine(waitCoroutine);
			}
		}
	}
}
