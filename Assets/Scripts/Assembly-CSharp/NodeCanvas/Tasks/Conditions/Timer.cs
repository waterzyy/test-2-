using System.Collections;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Conditions
{
	[Category("✫ Utility")]
	[Description("Will return true after a specific amount of time has passed and false while still counting down")]
	public class Timer : ConditionTask
	{
		public BBParameter<Vector2> TimeRange = Vector2.one;

		public BBParameter<float> CurrentTime;

		public BBParameter<bool> ResetCurrentTimeOnEnable;

		private Coroutine coroutine;

		private float timer;

		protected override string info => string.Format("Timeout {0}/{1}", CurrentTime.value.ToString("0.00"), timer.ToString());

		protected override void OnEnable()
		{
			if (ResetCurrentTimeOnEnable.value)
			{
				CurrentTime = 0f;
			}
			timer = Random.Range(TimeRange.value.x, TimeRange.value.y);
			coroutine = StartCoroutine(Do());
		}

		protected override void OnDisable()
		{
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				coroutine = null;
			}
		}

		protected override bool OnCheck()
		{
			if (CurrentTime.value >= timer)
			{
				if (coroutine != null)
				{
					StopCoroutine(coroutine);
					coroutine = null;
				}
				return true;
			}
			return false;
		}

		private IEnumerator Do()
		{
			while (true)
			{
				CurrentTime.value += Time.deltaTime;
				yield return null;
			}
		}
	}
}
