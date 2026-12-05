using UnityEngine;

public class NodecanvasTasksUnsubscribe : MonoBehaviour
{
	private void OnDestroy()
	{
		if (Message.TasksUnsubscribe != null)
		{
			Message.TasksUnsubscribe();
		}
	}
}
