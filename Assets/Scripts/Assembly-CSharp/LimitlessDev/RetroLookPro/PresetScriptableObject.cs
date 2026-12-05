using UnityEngine;

namespace LimitlessDev.RetroLookPro
{
	[CreateAssetMenu(fileName = "RetroLookProPreset", menuName = "RetroLookPro/New Preset", order = 1)]
	public class PresetScriptableObject : ScriptableObject
	{
		public Preset currPreset;
	}
}
