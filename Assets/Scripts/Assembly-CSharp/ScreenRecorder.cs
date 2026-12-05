using System.IO;
using UnityEngine;

public class ScreenRecorder : MonoBehaviour
{
	public int framerate = 30;

	public int superSize;

	public bool autoRecord;

	private int frameCount;

	private bool recording;

	private void Start()
	{
		if (autoRecord)
		{
			StartRecording();
		}
	}

	private void StartRecording()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		return;
#else
		Directory.CreateDirectory("Capture");
		Time.captureFramerate = framerate;
		frameCount = -1;
		recording = true;
#endif
	}

	private void Update()
	{
		if (!recording)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0))
		{
			recording = false;
			base.enabled = false;
			return;
		}
		if (frameCount > 0)
		{
			ScreenCapture.CaptureScreenshot("Capture/frame" + frameCount.ToString("0000") + ".png", superSize);
		}
		frameCount++;
		if (frameCount > 0 && frameCount % 60 == 0)
		{
			Debug.Log(frameCount / 60 + " seconds elapsed.");
		}
	}

	private void OnGUI()
	{
		if (!recording && GUI.Button(new Rect(0f, 0f, 200f, 50f), "Start Recording"))
		{
			StartRecording();
			Debug.Log("Click Game View to stop recording.");
		}
	}
}
