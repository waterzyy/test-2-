using System;
using UnityEngine;

internal class WaitWhile : CustomYieldInstruction
{
	private Func<bool> m_Predicate;

	public override bool keepWaiting => m_Predicate();

	public WaitWhile(Func<bool> predicate)
	{
		m_Predicate = predicate;
	}
}
