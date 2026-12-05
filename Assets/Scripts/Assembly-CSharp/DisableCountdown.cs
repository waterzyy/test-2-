using MEC;
using UnityEngine;

public class DisableCountdown : MonoBehaviour
{
	[SerializeField]
	private float delay = 10f;

	private CoroutineHandle countdownHandle;

	private void OnEnable()
	{
		countdownHandle = Timing.CallDelayed(delay, () =>
		{
			base.gameObject.SetActive(value: false);
		});
	}

	private void OnDisable()
	{
		Timing.KillCoroutines(countdownHandle);
	}
}
