using UnityEngine;

namespace MonsterLove.StateMachine
{
	public interface IStateMachine
	{
		MonoBehaviour Component { get; }

		StateMapping CurrentStateMap { get; }

		bool IsInTransition { get; }
	}
}
