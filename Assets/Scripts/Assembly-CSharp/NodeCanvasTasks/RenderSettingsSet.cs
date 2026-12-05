using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace NodeCanvasTasks
{
	[Category("Camera")]
	public class RenderSettingsSet : ActionTask
	{
		public BBParameter<bool> Fog;

		public BBParameter<Color> FogColor;

		public BBParameter<FogMode> FogMode;

		public BBParameter<float> FogDensity;

		public BBParameter<Vector2> FogDistance;

		public BBParameter<CameraClearFlags> CameraClearFlags;

		public BBParameter<Material> SkyBox;

		public BBParameter<Color> SkyColor;

		public BBParameter<Color> AmbientColor;

		public BBParameter<float> ClippingDistance;

		protected override void OnExecute()
		{
			RenderSettings.fog = Fog.value;
			Camera.main.GetComponent<PostEffectsBase>().enabled = Fog.value;
			RenderSettings.fogColor = FogColor.value;
			RenderSettings.fogMode = FogMode.value;
			RenderSettings.fogStartDistance = FogDistance.value.x;
			RenderSettings.fogEndDistance = FogDistance.value.y;
			RenderSettings.fogDensity = FogDensity.value;
			Camera.main.clearFlags = CameraClearFlags.value;
			RenderSettings.skybox = SkyBox.value;
			RenderSettings.ambientSkyColor = SkyColor.value;
			RenderSettings.ambientLight = AmbientColor.value;
			Camera.main.farClipPlane = ClippingDistance.value;
			EndAction();
		}
	}
}
