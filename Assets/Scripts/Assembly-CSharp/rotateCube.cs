using UnityEngine;

public class rotateCube : MonoBehaviour
{
	public Vector3 speed;

	private void Update()
	{
		base.transform.Rotate(speed);
	}
}
