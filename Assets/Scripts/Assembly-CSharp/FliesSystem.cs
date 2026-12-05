using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FliesSystem : MonoBehaviour
{
	public enum ORIENTATION
	{
		Up = 0,
		Down = 1,
		UpDown = 2
	}

	public const byte FLY_COUNT_LIMIT = 20;

	public const float RADIUS_LIMIT = 10f;

	public const float DISABLE_LIMIT = 20f;

	public const float UPDATE_TIME_LIMIT = 1f;

	public const float FORWARD_SPEED_LIMIT = 10f;

	public const float ANGULAR_SPEED_LIMIT = 10f;

	public float radius = 3f;

	public float disableDistance = 5f;

	public float forwardSpeed = 1f;

	public float angularSpeed = 1f;

	public float updateTime = 0.5f;

	public byte count = 5;

	public bool useRandom;

	public bool useTrail = true;

	public bool debug;

	public bool optimize = true;

	public ORIENTATION orientation = ORIENTATION.UpDown;

	[MinMaxSlider(1f, 10f)]
	public Vector2 randomForward = new Vector2(1f, 2f);

	[MinMaxSlider(1f, 10f)]
	public Vector2 randomAngular = new Vector2(1f, 2f);

	private List<Fly> list;

	private Transform thisTransform;

	private bool run;

	private bool retarget;

	private Color gizmoColor = Color.white;

	private Transform cameraTransform;

	private bool tracking;

	private float Distance
	{
		get
		{
			if (thisTransform != null && cameraTransform != null)
			{
				return Vector3.Distance(thisTransform.position, cameraTransform.position);
			}
			return 0f;
		}
	}

	private void Start()
	{
		list = new List<Fly>();
		thisTransform = base.transform;
		cameraTransform = Camera.main.transform;
		Create();
	}

	public void Create()
	{
		for (byte b = 0; b < count; b++)
		{
			GameObject obj = (GameObject)Object.Instantiate(Resources.Load("Fly"));
			obj.transform.position = thisTransform.position + RandomInsideSphere();
			obj.transform.rotation = Quaternion.Euler(new Vector3(RandomInside360(), RandomInside360(), RandomInside360()));
			Fly component = obj.GetComponent<Fly>();
			component.forwardSpeed = (useRandom ? Random.Range(randomForward.x, randomForward.y) : forwardSpeed);
			component.angularSpeed = (useRandom ? Random.Range(randomAngular.x, randomAngular.y) : angularSpeed);
			component.targetPosition = thisTransform.position + RandomInsideSphere();
			component.transform.parent = thisTransform;
			component.debug = debug;
			if (!useTrail)
			{
				Object.Destroy(component.GetComponent<TrailRenderer>());
			}
			list.Add(component);
		}
		run = true;
		StartCoroutine("Retarget");
	}

	private void Update()
	{
		if (!run)
		{
			return;
		}
		if (retarget)
		{
			retarget = false;
			{
				foreach (Fly item in list)
				{
					Vector3 vector = thisTransform.position + RandomInsideSphere();
					if (orientation != ORIENTATION.UpDown)
					{
						Vector3 vector2 = vector - thisTransform.position;
						vector.y = ((orientation == ORIENTATION.Up) ? (thisTransform.position.y + Mathf.Abs(vector2.y)) : (thisTransform.position.y - Mathf.Abs(vector2.y)));
					}
					item.targetPosition = vector;
					item.UpdateMove();
					if (debug)
					{
						Debug.DrawLine(base.transform.position, vector, Color.red, updateTime);
					}
				}
				return;
			}
		}
		foreach (Fly item2 in list)
		{
			item2.UpdateMove();
		}
	}

	public void Disable()
	{
		base.enabled = false;
	}

	public void Enable()
	{
		base.enabled = true;
	}

	private void OnBecameInvisible()
	{
		if (optimize)
		{
			if (Distance >= disableDistance)
			{
				Disable();
			}
			else
			{
				tracking = true;
			}
		}
	}

	private void OnBecameVisible()
	{
		if (optimize)
		{
			tracking = false;
			Enable();
		}
	}

	private void OnDrawGizmos()
	{
		if (debug)
		{
			gizmoColor.a = 0.2f;
			Gizmos.color = gizmoColor;
			Gizmos.DrawWireSphere(base.transform.position, radius);
		}
	}

	private float RandomInside360()
	{
		return Random.Range(0, 360);
	}

	private Vector3 RandomInsideSphere()
	{
		return Random.insideUnitSphere * Random.Range(0.1f, radius);
	}

	private IEnumerator Retarget()
	{
		while (run)
		{
			retarget = true;
			if (tracking && Distance >= disableDistance)
			{
				tracking = false;
				Disable();
			}
			yield return new WaitForSeconds(updateTime);
		}
	}
}
