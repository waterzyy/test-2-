using UnityEngine;

[CreateAssetMenu(fileName = "RetroLookPreset", menuName = "RetroLook/New Preset", order = 1)]
public class PresetScriptableObject : ScriptableObject
{
	public Preset currPreset;
}
