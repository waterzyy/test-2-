using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Name("Subtitle Choice", 0)]
	[Category("+ Scenario")]
	public class SubtitleChoice : ActionTask
	{
		public BBParameter<string> Choice0;

		public BBParameter<string> Choice1;

		protected override void OnExecute()
		{
			Message.ChoiceUiEvent(Choice0.value, Choice1.value);
		}
	}
}
