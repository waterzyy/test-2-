using UnityEngine;

public class JoystickToEvents : MonoBehaviour
{
	public static void Do(Transform root, Transform camera, ref float speed, ref float direction)
	{
		Vector3 forward = root.forward;
		float axis = Input.GetAxis("Horizontal");
		float axis2 = Input.GetAxis("Vertical");
		Vector3 vector = new Vector3(axis, 0f, axis2);
		Vector3 forward2 = camera.forward;
		forward2.y = 0f;
		Vector3 vector2 = Quaternion.FromToRotation(Vector3.forward, forward2) * vector;
		speed = Mathf.Clamp(new Vector2(axis, axis2).magnitude, 0f, 1f);
		if (speed > 0.01f)
		{
			Vector3 vector3 = Vector3.Cross(forward, vector2);
			direction = Vector3.Angle(forward, vector2) / 180f * (float)((!(vector3.y < 0f)) ? 1 : (-1));
		}
		else
		{
			direction = 0f;
		}
	}
}
