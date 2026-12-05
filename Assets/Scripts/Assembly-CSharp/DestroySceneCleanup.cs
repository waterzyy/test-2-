using MEC;
using UnityEngine;

public class DestroySceneCleanup : MonoBehaviour
{
	private void OnDestroy()
	{
		if (Message.TasksUnsubscribe != null)
		{
			Message.TasksUnsubscribe();
		}
		Timing.KillCoroutines();
	}
}
