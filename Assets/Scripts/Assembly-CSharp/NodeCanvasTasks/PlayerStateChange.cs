using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Name("_State Change Player", 0)]
	[Category("+ Player")]
	public class PlayerStateChange : ActionTask
	{
		public BBParameter<PlayerManager.StateType> State;

		protected override string info => $"Player State: <b>{State.ToString()}</b>";

		protected override void OnExecute()
		{
			if (Message.PlayerChangeStateEvent != null)
			{
				Message.PlayerChangeStateEvent(State.value);
			}
			EndAction();
		}
	}
}
