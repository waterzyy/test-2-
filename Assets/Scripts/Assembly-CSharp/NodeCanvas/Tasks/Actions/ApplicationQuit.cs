using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("✫ Utility")]
	public class ApplicationQuit : ActionTask
	{
		protected override string info => $"<b>Quit game</b>";

		protected override void OnUpdate()
		{
			Application.Quit();
			EndAction();
		}
	}
}
