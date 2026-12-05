using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("✫ Utility")]
	public class SetAmbientScene : ActionTask
	{
		public BBParameter<Color> newColor;

		protected override string info => $"<b>Ambient Lighting Set</b>";

		protected override void OnUpdate()
		{
			RenderSettings.ambientLight = newColor.value;
			EndAction();
		}
	}
}
