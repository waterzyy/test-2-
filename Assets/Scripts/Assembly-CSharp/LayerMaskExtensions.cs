using UnityEngine;

public static class LayerMaskExtensions
{
	public static bool HasLayer(this LayerMask layerMask, int layer)
	{
		if ((int)layerMask == ((int)layerMask | (1 << layer)))
		{
			return true;
		}
		return false;
	}

	public static bool[] HasLayers(this LayerMask layerMask)
	{
		bool[] array = new bool[32];
		for (int i = 0; i < 32; i++)
		{
			if ((int)layerMask == ((int)layerMask | (1 << i)))
			{
				array[i] = true;
			}
		}
		return array;
	}
}
