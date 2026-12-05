using UnityEngine;
using UnityEngine.Video;

public static class WebGLRuntimeFixes
{
#if UNITY_WEBGL && !UNITY_EDITOR
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void OnSceneLoaded()
	{
		UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) => FixVideoPlayers();
		FixVideoPlayers();
	}

	private static void FixVideoPlayers()
	{
		VideoPlayer[] players = Object.FindObjectsOfType<VideoPlayer>(includeInactive: true);
		foreach (VideoPlayer vp in players)
		{
			if (vp != null && vp.source == VideoSource.VideoClip)
			{
				vp.source = VideoSource.Url;
				vp.url = Application.streamingAssetsPath + "/PuppetComboLogo.mp4";
				vp.waitForFirstFrame = false;
			}
		}
	}
#endif
}
