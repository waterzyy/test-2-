using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Name("Subtitle Clear", 0)]
	[Category("+ Scenario")]
	public class SubtitleClear : ActionTask
	{
		protected override void OnExecute()
		{
			Message.SubtitleToggleEvent(obj: false);
			EndAction();
		}
	}
}
