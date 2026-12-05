using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Category("Input (Legacy System)")]
	public class CursorSettings : ActionTask
	{
		public BBParameter<CursorLockMode> CursorLockState;

		public BBParameter<bool> CursorVisible;

		protected override string info => $"Cursor <b>{CursorLockState.ToString()}</b>, Visible <b>{CursorVisible.ToString()}</b>";

		protected override void OnExecute()
		{
			Cursor.lockState = CursorLockState.value;
			Cursor.visible = CursorVisible.value;
			EndAction();
		}
	}
}
