using System.Collections.Generic;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Name("Activate GameObjects All List", 0)]
	[Category("GameObject")]
	public class ActivateGameObjectAll : ActionTask
	{
		public BBParameter<List<GameObject>> List;

		public BBParameter<bool> Activate = true;

		public BBParameter<float> Delay;

		protected override string info => $"<b>{List.ToString()}</b> Activate: {Activate.ToString()}";

		protected override void OnExecute()
		{
			Timing.CallDelayed(Delay.value, () =>
			{
				foreach (GameObject item in List.value)
				{
					item.SetActive(Activate.value);
				}
			});
			EndAction();
		}
	}
}
