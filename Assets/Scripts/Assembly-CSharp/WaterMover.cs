using UnityEngine;

public class WaterMover : MonoBehaviour
{
	public float scrollSpeed = 0.25f;

	private Renderer renderer;

	private void Start()
	{
		renderer = GetComponent<Renderer>();
	}

	private void Update()
	{
		float num = Time.time * scrollSpeed;
		renderer.material.mainTextureOffset = new Vector2(0f, 0f - num);
		renderer.material.SetTextureOffset("_BumpMap", new Vector2(0f, 0f - num));
	}
}
