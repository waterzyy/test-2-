using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvas.Tasks.Actions
{
	[Category("✫ Utility")]
	public class WaitRealtime : ActionTask
	{
		public BBParameter<float> waitTime = 1f;

		private CoroutineHandle waitRealtimeCoroutine;

		protected override string info => "Wait Realtime " + waitTime?.ToString() + " sec.";

		protected override void OnExecute()
		{
			Timing.KillCoroutines(waitRealtimeCoroutine);
			waitRealtimeCoroutine = Timing.CallDelayed(waitTime.value, Segment.RealtimeUpdate, () =>
			{
				EndAction(success: true);
			});
		}
	}
}
