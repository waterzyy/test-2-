using System;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Name("Conversation", 0)]
	[Category("+ Scenario")]
	public class ConversationStart : ActionTask<GraphOwner>
	{
		public BBParameter<int> Scene;

		public BBParameter<int> Line;

		public string Notes;

		private Action callback;

		protected override string info => $"Conversation Scene {Scene.ToString()}, Line {Line.ToString()}\n<i>{Notes}</i>";

		protected override string OnInit()
		{
			Message.TasksUnsubscribe = (Action)Delegate.Combine(Message.TasksUnsubscribe, new Action(Unsubscribe));
			return base.OnInit();
		}

		private void Unsubscribe()
		{
			callback = null;
			Message.TasksUnsubscribe = (Action)Delegate.Remove(Message.TasksUnsubscribe, new Action(Unsubscribe));
		}

		protected override void OnExecute()
		{
			callback = EndConversation;
			Message.StartConversationEvent(Scene.value, Line.value, base.agent.gameObject, callback);
		}

		public void EndConversation()
		{
			EndAction();
		}
	}
}
