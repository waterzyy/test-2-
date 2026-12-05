using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Category("+ Scenario")]
	public class HudMessage : ActionTask
	{
		public BBParameter<string> message;

		protected override string info => $"Hud Message: <b>{message.ToString()}</b>";

		protected override void OnExecute()
		{
			if (Message.HudMessageEvent != null)
			{
				Message.HudMessageEvent(message.value);
			}
			EndAction();
		}
	}
}
