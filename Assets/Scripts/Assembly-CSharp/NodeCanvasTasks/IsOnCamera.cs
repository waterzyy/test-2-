using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvasTasks
{
	[Name("Check On Camera", 0)]
	[Category("+ Ai")]
	public class IsOnCamera : ConditionTask<Transform>
	{
		public BBParameter<Collider> Collider;

		public BBParameter<Vector3> Offset;

		public BBParameter<float> Delay;

		public LayerMask layers;

		public bool testMe;

		private Plane[] planes;

		private bool result;

		private float counter;

		protected override bool OnCheck()
		{
			result = checkPlanes(base.agent.position + Offset.value, Collider.value);
			if (result)
			{
				counter += 1f * Time.deltaTime;
				if (counter > Delay.value)
				{
					counter = 0f;
					return true;
				}
				return false;
			}
			counter = 0f;
			return false;
		}

		private bool checkPlanes(Vector3 checkPosition, Collider checkCollider)
		{
			if (Camera.main == null)
			{
				return false;
			}
			planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
			if (GeometryUtility.TestPlanesAABB(planes, checkCollider.bounds))
			{
				return checkLineCast(checkPosition, checkCollider);
			}
			return false;
		}

		private bool checkLineCast(Vector3 checkPosition, Collider checkCollider)
		{
			bool flag = false;
			if (testMe)
			{
				Debug.DrawLine(Camera.main.transform.position, checkPosition, Color.blue);
			}
			if (Physics.Linecast(Camera.main.transform.position, checkPosition, out var hitInfo, layers))
			{
				if (testMe)
				{
					Debug.Log(hitInfo.collider.gameObject);
				}
				flag = ((hitInfo.collider == checkCollider) ? true : false);
			}
			return flag;
		}
	}
}
