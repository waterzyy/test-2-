using UnityEngine;

namespace Humanoid
{
	public class HandAnimation : MonoBehaviour
	{
		public enum StateType
		{
			Bypass = 0,
			HoldBoth = 1,
			HoldRight = 2,
			HoldLeft = 3
		}

		private int handLayer;

		private Animator animator;

		[ReadOnly]
		[SerializeField]
		private StateType state;

		public StateType State
		{
			get
			{
				return state;
			}
			set
			{
				animator.CrossFadeInFixedTime(value.ToString(), 0.5f);
				state = value;
			}
		}

		private void Awake()
		{
			animator = GetComponent<Animator>();
			handLayer = animator.GetLayerIndex("Hand");
		}

		public void StateSet(StateType state)
		{
			State = state;
		}
	}
}
