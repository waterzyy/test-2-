using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SimplePool
{
	public GameObject Prefab;

	[SerializeField]
	private int size = 5;

	[SerializeField]
	private bool recycle;

	private Queue<GameObject> queue;

	private int nextId = 1;

	private Transform poolParent;

	public SimplePool(GameObject prefab, int size, Transform parent)
	{
		Prefab = prefab;
		this.size = size;
		Init(parent);
	}

	public void Init(Transform parent)
	{
		queue = new Queue<GameObject>();
		poolParent = new GameObject($"{Prefab.name} pool").transform;
		poolParent.transform.SetParent(parent);
		for (int i = 0; i < size; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Prefab, poolParent);
			gameObject.name = Prefab.name + " (" + nextId++ + ")";
			gameObject.AddComponent<PoolMember>().SimplePool = this;
			queue.Enqueue(gameObject);
			gameObject.SetActive(value: false);
		}
	}

	public GameObject Spawn(Vector3 pos, Quaternion rot)
	{
		GameObject gameObject = null;
		if (!recycle & (queue.Count == 0))
		{
			gameObject = UnityEngine.Object.Instantiate(Prefab, poolParent);
			gameObject.name = Prefab.name + " (" + nextId++ + ")";
			gameObject.AddComponent<PoolMember>().SimplePool = this;
		}
		else
		{
			gameObject = queue.Dequeue();
		}
		gameObject.transform.SetPositionAndRotation(pos, rot);
		gameObject.SetActive(value: true);
		if (recycle)
		{
			queue.Enqueue(gameObject);
		}
		return gameObject;
	}

	public void Recycle(GameObject obj)
	{
		queue.Enqueue(obj);
	}
}
