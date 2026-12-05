using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Audio")]
	public class AudioSourceRandomPlay : ActionTask
	{
		public enum StateType
		{
			Play = 0,
			Stop = 1
		}

		public BBParameter<AudioSourceRandom> AudioSourceRandom;

		public BBParameter<StateType> State;

		public BBParameter<bool> Loop;

		protected override string info => $"<b>{State.ToString()}</b> Random <b>{AudioSourceRandom.ToString()}</b>";

		protected override void OnExecute()
		{
			if (AudioSourceRandom.value == null)
			{
				EndAction();
				return;
			}
			switch (State.value)
			{
			case StateType.Play:
				if (!Loop.value)
				{
					AudioSourceRandom.value.PlayRandom();
				}
				else
				{
					AudioSourceRandom.value.PlayLoopRandom();
				}
				break;
			case StateType.Stop:
				AudioSourceRandom.value.Stop();
				break;
			}
			EndAction();
		}
	}
}
