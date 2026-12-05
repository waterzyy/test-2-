using UnityEngine;

public class InstanceParent : MonoBehaviour
{
	public static InstanceParent i;

	[HideInInspector]
	public Transform Transform;

	private void Awake()
	{
		if (i == null)
		{
			i = this;
		}
		else
		{
			Debug.Log(base.gameObject?.ToString() + " Destroyed");
			Object.Destroy(base.gameObject);
		}
		Transform = base.transform;
	}
}
