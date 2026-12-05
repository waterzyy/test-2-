using System;
using MEC;
using UnityEngine;
using UnityEngine.UI;

public class HudMessage : MonoBehaviour
{
	[SerializeField]
	private Text messageText;

	private CoroutineHandle hudMessageHandle;

	private void OnEnable()
	{
		Message.HudMessageEvent = (Action<string>)Delegate.Combine(Message.HudMessageEvent, new Action<string>(MessageDisplay));
	}

	private void OnDisable()
	{
		Message.HudMessageEvent = (Action<string>)Delegate.Remove(Message.HudMessageEvent, new Action<string>(MessageDisplay));
	}

	public void MessageDisplay(string message)
	{
		Timing.KillCoroutines(hudMessageHandle);
		messageText.text = message;
		hudMessageHandle = Timing.CallDelayed(3f, Segment.RealtimeUpdate, () =>
		{
			messageText.text = string.Empty;
		});
	}
}
