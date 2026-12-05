using UnityEngine;

public class DrawColliders : MonoBehaviour
{
	public string tagName;

	public bool draw;

	private void OnDrawGizmos()
	{
		if (draw)
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(tagName);
			Gizmos.color = Color.cyan;
			for (int i = 0; i < array.Length; i++)
			{
				Gizmos.DrawWireCube(array[i].transform.position, array[i].transform.GetComponent<Collider>().bounds.size);
			}
		}
	}
}
