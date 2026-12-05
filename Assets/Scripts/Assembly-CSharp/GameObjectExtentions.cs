using UnityEngine;

public static class GameObjectExtentions
{
	public static bool isPrefab(this GameObject a_Object)
	{
		return a_Object.scene.rootCount == 0;
	}
}
