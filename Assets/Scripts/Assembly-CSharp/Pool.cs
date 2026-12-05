using System.Collections.Generic;
using UnityEngine;
using ch.sycoforge.Decal;

public class Pool : MonoBehaviour
{
	public static Pool i;

	[SerializeField]
	private List<SimplePool> pools = new List<SimplePool>();

	[SerializeField]
	private Dictionary<GameObject, SimplePool> prefabPoolDictionary = new Dictionary<GameObject, SimplePool>();

	private void Awake()
	{
		i = this;
	}

	private void Start()
	{
		foreach (SimplePool pool in pools)
		{
			pool.Init(base.transform);
			prefabPoolDictionary.Add(pool.Prefab, pool);
		}
	}

	public static GameObject Spawn(GameObject spawnThis, Vector3 pos, Quaternion rot)
	{
		if (i.prefabPoolDictionary.ContainsKey(spawnThis))
		{
			return i.prefabPoolDictionary[spawnThis].Spawn(pos, rot);
		}
		SimplePool simplePool = new SimplePool(spawnThis, 5, i.transform);
		i.pools.Add(simplePool);
		i.prefabPoolDictionary.Add(spawnThis, simplePool);
		GameObject gameObject = simplePool.Spawn(pos, rot);
		simplePool.Recycle(gameObject);
		return gameObject;
	}

	public static GameObject Spawn(GameObject prefab, Transform parent)
	{
		GameObject obj = Spawn(prefab, parent.position, parent.rotation);
		obj.transform.parent = parent;
		return obj;
	}

	public static GameObject SpawnParticles(GameObject prefab, Vector3 pos, Quaternion rot)
	{
		GameObject obj = Spawn(prefab, pos, rot);
		obj.GetComponentInChildren<ParticleSystem>(includeInactive: true).Play();
		return obj;
	}

	public static GameObject SpawnDecal(GameObject decalPrefab, Transform parent, Vector3 pos, Vector3 normal)
	{
		Quaternion rot = Quaternion.AngleAxis(Random.Range(0f, 180f), normal) * Quaternion.FromToRotation(Vector3.up, normal);
		EasyDecal component = Spawn(decalPrefab, pos, rot).GetComponent<EasyDecal>();
		component.transform.parent = parent;
		component.Reset(unbake: true);
		component.LateBake();
		return component.gameObject;
	}

	public static void Recycle(GameObject obj)
	{
		i.pools.Find((SimplePool x) => x == obj.GetComponent<PoolMember>().SimplePool).Recycle(obj);
	}
}
