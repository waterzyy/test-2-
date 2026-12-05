using System.Collections.Generic;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Name("Activate GameObject At Index List", 0)]
	[Category("GameObject")]
	public class ActivateGameObjectList : ActionTask
	{
		public BBParameter<List<GameObject>> List;

		public BBParameter<int> ActivateAtIndex;

		public BBParameter<bool> IsActive = true;

		public BBParameter<float> Delay;

		protected override string info => $"<b>{List.ToString()}</b> Activate: {ActivateAtIndex.ToString()}";

		protected override void OnExecute()
		{
			Timing.CallDelayed(Delay.value, () =>
			{
				toogle();
			});
			EndAction();
		}

		private void toogle()
		{
			List.value[ActivateAtIndex.value].gameObject.SetActive(IsActive.value);
		}
	}
}
