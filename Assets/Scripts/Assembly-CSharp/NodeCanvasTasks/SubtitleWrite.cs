using System;
using System.Collections.Generic;
using MEC;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using Rewired;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Name("Subtitle Write", 0)]
	[Category("+ Scenario")]
	public class SubtitleWrite : ActionTask
	{
		public BBParameter<string> Character;

		public BBParameter<string> Subtitle;

		public BBParameter<AudioClip> AudioClip;

		public BBParameter<AudioSource> AudioSource;

		public BBParameter<Transform> TalkingActor;

		public BBParameter<bool> Audio3d;

		public BBParameter<bool> ClearAtEnd = true;

		public BBParameter<bool> WaitInput = true;

		public BBParameter<bool> AutoStepByAudio;

		public BBParameter<bool> ShowSubtitle = true;

		public BBParameter<string> VariableString;

		private Player rewireInput;

		private string message;

		private TalkingActor talkingActor;

		private CoroutineHandle waitForAudioToStop;

		protected override string info => string.Format("<b>{0}</b>: <i>{1}</i>", Character.ToString(), (Subtitle.value != null) ? (Subtitle.value.Truncate(15) + "...") : Subtitle.ToString());

		protected override string OnInit()
		{
			Message.TasksUnsubscribe = (Action)Delegate.Combine(Message.TasksUnsubscribe, new Action(Unsubscribe));
			return base.OnInit();
		}

		private void Unsubscribe()
		{
			rewireInput.RemoveInputEventDelegate(endInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
			Message.TasksUnsubscribe = (Action)Delegate.Remove(Message.TasksUnsubscribe, new Action(Unsubscribe));
		}

		protected override void OnExecute()
		{
			rewireInput = ReInput.players.GetPlayer(0);
			if (ShowSubtitle.value)
			{
				Message.SubtitleToggleEvent(obj: true);
				Message.SubtitleNameUiEvent(Character.value, string.Format(Subtitle.value, VariableString.value));
			}
			if (AudioClip.value != null && AudioSource.value != null)
			{
				if (Audio3d.value && TalkingActor.value != null)
				{
					AudioSource.value.transform.position = TalkingActor.value.position + Vector3.up * 2f;
				}
				AudioSource.value.clip = AudioClip.value;
				AudioSource.value.Play();
			}
			if (TalkingActor.value != null)
			{
				talkingActor = TalkingActor.value.GetComponent<TalkingActor>();
			}
			if (talkingActor != null)
			{
				talkingActor.StartTalking();
				waitForAudioToStop = Timing.RunCoroutine(WaitForAudioToStop());
			}
			if (!AutoStepByAudio.value)
			{
				if (WaitInput.value)
				{
					rewireInput.AddInputEventDelegate(endInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
				}
				else
				{
					EndAction();
				}
			}
		}

		private IEnumerator<float> WaitForAudioToStop()
		{
			while (AudioSource.value.isPlaying)
			{
				yield return float.NegativeInfinity;
			}
			talkingActor.StopTalking();
			if (AutoStepByAudio.value)
			{
				EndAction();
			}
		}

		protected override void OnStop()
		{
			if (talkingActor != null)
			{
				talkingActor.StopTalking();
			}
			if (AudioSource.value != null && AudioSource.value.isPlaying)
			{
				AudioSource.value.Stop();
			}
			Timing.KillCoroutines(waitForAudioToStop);
			rewireInput.RemoveInputEventDelegate(endInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
			if (ClearAtEnd.value)
			{
				Message.SubtitleToggleEvent(obj: false);
			}
		}

		private void endInput(InputActionEventData data)
		{
			Timing.KillCoroutines(waitForAudioToStop);
			if (AudioClip.value != null && AudioSource.value != null)
			{
				AudioSource.value.Stop();
			}
			if (talkingActor != null)
			{
				talkingActor.StopTalking();
			}
			if (Typewriter.isBusy)
			{
				Message.StopTypingDisplayFullEvent(Character.value, string.Format(Subtitle.value, VariableString.value));
			}
			else
			{
				EndAction();
			}
		}
	}
}
