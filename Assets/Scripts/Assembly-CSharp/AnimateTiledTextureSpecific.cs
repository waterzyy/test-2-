using System.Collections.Generic;
using MEC;
using UnityEngine;

internal class AnimateTiledTextureSpecific : MonoBehaviour
{
	public int columns = 2;

	public int rows = 2;

	public float framesPerSecond = 10f;

	public Material Material;

	private int index;

	private Renderer renderer;

	private CoroutineHandle playHandle;

	private void Start()
	{
		playHandle = Timing.RunCoroutine(updateTiling());
		Vector2 value = new Vector2(1f / (float)columns, 1f / (float)rows);
		Material.SetTextureScale("_MainTex", value);
	}

	public void ResetSize()
	{
		Vector2 value = new Vector2(1f / (float)columns, 1f / (float)rows);
		Material.SetTextureScale("_MainTex", value);
	}

	private IEnumerator<float> updateTiling()
	{
		while (true)
		{
			index++;
			if (index >= rows * columns)
			{
				index = 0;
			}
			Vector2 value = new Vector2((float)index / (float)columns - (float)(index / columns), 1f - 1f / (float)rows - (float)(index / columns) / (float)rows);
			Material.SetTextureOffset("_MainTex", value);
			yield return Timing.WaitForSeconds(1f / framesPerSecond);
		}
	}

	public void Stop()
	{
		Timing.KillCoroutines(playHandle);
	}
}
