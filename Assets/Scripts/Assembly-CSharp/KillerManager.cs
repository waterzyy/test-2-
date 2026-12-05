using System.Collections.Generic;
using MEC;
using NodeCanvas.Framework;
using UnityEngine;

public class KillerManager : MonoBehaviour
{
	[Header("Spawning")]
	public bool Spawned;

	[SerializeField]
	private List<GameObject> deactivateOnSpawn;

	private List<EventTrigger> attackTriggers = new List<EventTrigger>();

	private GraphOwner killer;

	private Dictionary<Probability.Type, int> highAttackTriggerProbs;

	private Dictionary<Probability.Type, int> medAttackTriggerProbs;

	private CoroutineHandle resetHandle;

	[Header("Damage")]
	[SerializeField]
	private float damageCaused;

	[SerializeField]
	private float damageDist;

	[SerializeField]
	private LayerMask damageLayers;

	private void Start()
	{
		killer = GetComponent<GraphOwner>();
		foreach (GameObject item in deactivateOnSpawn)
		{
			if (item.CompareTag("Attack Trigger"))
			{
				attackTriggers.AddRange(item.GetComponentsInChildren<EventTrigger>());
			}
		}
		highAttackTriggerProbs = new Dictionary<Probability.Type, int>
		{
			{
				Probability.Type.Always100,
				100
			},
			{
				Probability.Type.High25,
				40
			},
			{
				Probability.Type.Mid10,
				25
			},
			{
				Probability.Type.Low5,
				15
			}
		};
		medAttackTriggerProbs = new Dictionary<Probability.Type, int>
		{
			{
				Probability.Type.Always100,
				100
			},
			{
				Probability.Type.High25,
				40
			},
			{
				Probability.Type.Mid10,
				20
			},
			{
				Probability.Type.Low5,
				10
			}
		};
	}

	public void SpawnKiller(Transform spawnPt)
	{
		Timing.KillCoroutines(resetHandle);
		killer.SendEvent("Spawn", spawnPt, this);
		foreach (GameObject item in deactivateOnSpawn)
		{
			item.SetActive(value: false);
		}
	}

	public void Despawn()
	{
		if (Spawned)
		{
			killer.SendEvent("Despawn");
		}
	}

	public void ChaseToNextRoom(Transform spawnPt)
	{
		if (Spawned)
		{
			killer.SendEvent("Despawn");
			Timing.CallDelayed(4f, () =>
			{
				SpawnKiller(spawnPt);
			});
		}
	}

	public void ResetSpawn()
	{
		resetHandle = Timing.RunCoroutine(resetSpawn());
	}

	private IEnumerator<float> resetSpawn()
	{
		yield return Timing.WaitForSeconds(8f);
		foreach (GameObject item in deactivateOnSpawn)
		{
			item.SetActive(value: true);
		}
		foreach (EventTrigger attackTrigger in attackTriggers)
		{
			attackTrigger.ProbabilityActual = highAttackTriggerProbs[attackTrigger.Probability];
		}
		yield return Timing.WaitForSeconds(13f);
		foreach (EventTrigger attackTrigger2 in attackTriggers)
		{
			attackTrigger2.ProbabilityActual = medAttackTriggerProbs[attackTrigger2.Probability];
		}
		yield return Timing.WaitForSeconds(15f);
		foreach (EventTrigger attackTrigger3 in attackTriggers)
		{
			attackTrigger3.ProbabilityActual = Probability.Value[attackTrigger3.Probability];
		}
	}

	public void AttackTriggersNotBusy()
	{
		foreach (EventTrigger attackTrigger in attackTriggers)
		{
			attackTrigger.isBusy = false;
		}
	}

	public void Damage()
	{
		Ray ray = new Ray(base.transform.position + Vector3.up, base.transform.forward);
		Debug.DrawRay(ray.origin, ray.direction * damageDist);
		if (Physics.Raycast(ray, out var hitInfo, damageDist, damageLayers) && hitInfo.collider.CompareTag("Player") && Message.DamageEvent != null)
		{
			Message.DamageEvent(new TransformToFrom(hitInfo.collider.transform, base.transform), new Vector6(hitInfo.point, hitInfo.normal), damageCaused, string.Empty);
		}
	}
}
