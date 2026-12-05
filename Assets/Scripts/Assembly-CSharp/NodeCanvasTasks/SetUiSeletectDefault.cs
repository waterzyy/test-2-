using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NodeCanvasTasks
{
	[Name("Set UI Select Default", 0)]
	[Category("+ Scenario")]
	public class SetUiSeletectDefault : ActionTask
	{
		public BBParameter<GameObject> UiButton;

		protected override string info => $"Select Default UI: {UiButton.ToString()}";

		protected override void OnExecute()
		{
			EventSystem.current.SetSelectedGameObject(UiButton.value);
			EndAction();
		}
	}
}
