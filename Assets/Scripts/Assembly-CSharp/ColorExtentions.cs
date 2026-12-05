using UnityEngine;

public static class ColorExtentions
{
	public static string Hex(this Color color)
	{
		return ColorUtility.ToHtmlStringRGBA(color);
	}
}
