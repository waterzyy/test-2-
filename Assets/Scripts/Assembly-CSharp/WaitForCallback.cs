using System;
using UnityEngine;

public class WaitForCallback<TResult> : CustomYieldInstruction
{
	private bool done;

	public override bool keepWaiting => !done;

	public TResult Result { get; private set; }

	public WaitForCallback(Action<Action<TResult>> callCallback)
	{
		callCallback((TResult r) =>
		{
			Result = r;
			done = true;
		});
	}
}
public class WaitForCallback : CustomYieldInstruction
{
	private bool done;

	public override bool keepWaiting => !done;

	public WaitForCallback(Action<Action> callCallback)
	{
		callCallback(() =>
		{
			done = true;
		});
	}
}
