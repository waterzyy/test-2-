using UnityEngine;

public class VideoTexture_Lite : MonoBehaviour
{
	public enum digitsLocation
	{
		Prefix = 0,
		Postfix = 1
	}

	public float FPS = 30f;

	public int firstFrame;

	public int lastFrame;

	public string FileName = "VidTex";

	public string digitsFormat = "0000";

	public digitsLocation DigitsLocation = digitsLocation.Postfix;

	public float aspectRatio = 1.78f;

	public bool enableAudio;

	public bool enableReplay = true;

	public bool showInstructions = true;

	private bool audioAttached;

	private bool firstPlay = true;

	private string indexStr = "";

	private Texture newTex;

	private Texture lastTex;

	private float index;

	private int intIndex;

	private int lastIndex = -1;

	private AttachedAudio myAudio = new AttachedAudio();

	private void Awake()
	{
		audioAttached = GetComponent("AudioSource");
		GetComponent<Camera>().farClipPlane = 0.2f;
		GetComponent<Camera>().nearClipPlane = 0.1f;
	}

	private void Start()
	{
		index = firstFrame;
		if (audioAttached)
		{
			myAudio.attachedAudioSource = GetComponent<AudioSource>();
			myAudio.fps = FPS;
			myAudio.frameIndex = firstFrame;
		}
	}

	private void Update()
	{
		if (firstPlay && index < (float)(firstFrame + 1) && enableAudio)
		{
			myAudio.frameIndex = index;
			myAudio.Sync();
			myAudio.Play();
		}
		if (Input.GetMouseButtonDown(0) && enableReplay)
		{
			index = firstFrame;
			if (audioAttached && enableAudio)
			{
				myAudio.frameIndex = index;
				myAudio.Sync();
				myAudio.Play();
			}
		}
		index += FPS * Time.deltaTime;
		intIndex = (int)index;
		if (index >= (float)lastFrame)
		{
			index = lastFrame;
		}
		if (intIndex != lastIndex)
		{
			indexStr = string.Format("{0:" + digitsFormat + "}", intIndex);
			if (DigitsLocation == digitsLocation.Postfix)
			{
				newTex = Resources.Load(FileName + indexStr) as Texture;
			}
			else
			{
				newTex = Resources.Load(indexStr + FileName) as Texture;
			}
			lastIndex = intIndex;
		}
	}

	private void OnGUI()
	{
		if (enableReplay && showInstructions)
		{
			GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), "Click the left mouse button or touch the screen to rewind & replay");
		}
		if (intIndex <= lastFrame)
		{
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), newTex, ScaleMode.ScaleToFit, alphaBlend: true, aspectRatio);
		}
	}
}
