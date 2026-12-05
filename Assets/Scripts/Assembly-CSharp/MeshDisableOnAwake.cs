using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class MeshDisableOnAwake : MonoBehaviour
{
	private void Awake()
	{
		GetComponent<MeshRenderer>().enabled = false;
	}
}
