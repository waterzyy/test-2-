using System;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Name("Dialogue Choice", 0)]
	[Category("+ Scenario")]
	public class DialogueChoice : ConditionTask<Transform>
	{
		public BBParameter<int> choiceNumber;

		private bool result;

		protected override string info => $"Choice <b>{choiceNumber.ToString()}</b>";

		protected override void OnEnable()
		{
			Message.TasksUnsubscribe = (Action)Delegate.Combine(Message.TasksUnsubscribe, new Action(unsubscribe));
			Message.ChoiceMadeEvent = (Action<int>)Delegate.Combine(Message.ChoiceMadeEvent, new Action<int>(choiceMade));
		}

		private void unsubscribe()
		{
			Message.TasksUnsubscribe = (Action)Delegate.Remove(Message.TasksUnsubscribe, new Action(unsubscribe));
			Message.ChoiceMadeEvent = (Action<int>)Delegate.Remove(Message.ChoiceMadeEvent, new Action<int>(choiceMade));
		}

		private void choiceMade(int choice)
		{
			Message.ChoiceMadeEvent = (Action<int>)Delegate.Remove(Message.ChoiceMadeEvent, new Action<int>(choiceMade));
			result = ((choice == choiceNumber.value) ? true : false);
		}

		protected override bool OnCheck()
		{
			if (result)
			{
				result = false;
				return true;
			}
			return false;
		}
	}
}
