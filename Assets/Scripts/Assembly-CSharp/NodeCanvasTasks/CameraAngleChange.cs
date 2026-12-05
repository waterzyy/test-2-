using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Name("Camera Angle Change", 0)]
	[Category("+ Player")]
	public class CameraAngleChange : ActionTask
	{
		public BBParameter<Transform> CameraAngle;

		public BBParameter<float> FieldOfView = 60f;

		protected override string info => $"Camera Angle: <b>{CameraAngle.ToString()}</b>, FOV <b>{FieldOfView.ToString()}</b>";

		protected override void OnExecute()
		{
			Camera.main.transform.SetParent(null);
			Camera.main.transform.SetPositionAndRotation(CameraAngle.value.position, CameraAngle.value.rotation);
			Camera.main.fieldOfView = FieldOfView.value;
			GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>().HeadBone.localScale = Vector3.one;
			EndAction();
		}
	}
}
