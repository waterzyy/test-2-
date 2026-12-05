using UnityEngine;

[RequireComponent(typeof(Animator))]
public class LocomotionPlayer : MonoBehaviour
{
	protected Animator animator;

	private float speed;

	private float direction;

	private Locomotion locomotion;

	private void Start()
	{
		animator = GetComponent<Animator>();
		locomotion = new Locomotion(animator);
	}

	private void Update()
	{
		if ((bool)animator && (bool)Camera.main)
		{
			JoystickToEvents.Do(base.transform, Camera.main.transform, ref speed, ref direction);
			locomotion.Do(speed * 6f, direction * 180f);
		}
	}
}
