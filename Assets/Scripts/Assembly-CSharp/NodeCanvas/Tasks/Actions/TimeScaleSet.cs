using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("✫ Utility")]
	public class TimeScaleSet : ActionTask
	{
		public BBParameter<float> timeScale;

		protected override string info => $"TimeScale: <b>{timeScale.ToString()}</b>";

		protected override void OnExecute()
		{
			Time.timeScale = timeScale.value;
			EndAction();
		}
	}
}
