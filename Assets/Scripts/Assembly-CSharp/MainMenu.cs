using System.Collections.Generic;
using System.Text.RegularExpressions;
using MEC;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	private enum ConfirmState
	{
		NewGame = 0,
		Quit = 1
	}

	[Header("Menus")]
	public GameObject MenuCanvas;

	[SerializeField]
	private GameObject mainMenu;

	[SerializeField]
	private GameObject loadMenu;

	[SerializeField]
	private GameObject optionsMenu;

	[SerializeField]
	private GameObject videoMenu;

	[SerializeField]
	private GameObject confirmMenu;

	[SerializeField]
	private GameObject loadingScreen;

	private ConfirmState confirmState;

	[SerializeField]
	private Text confirmQuestion;

	[Header("Buttons Default")]
	private Dictionary<GameObject, GameObject> menuDefaultButtons;

	[SerializeField]
	private GameObject mainMenuDefaultButton;

	[SerializeField]
	private GameObject loadMenuDefaultButton;

	[SerializeField]
	private GameObject optionsDefaultButton;

	[SerializeField]
	private GameObject videoSettingsDefaultButton;

	[SerializeField]
	private GameObject confirmDefaultButton;

	[Header("Camera Settings")]
	[SerializeField]
	private Text CameraMode;

	[SerializeField]
	private Text InputMode;

	[SerializeField]
	private Slider TurnSpeedSlider;

	[SerializeField]
	private Text TurnSpeedText;

	[SerializeField]
	private Text InvertY;

	[SerializeField]
	private Text ResolutionText;

	[SerializeField]
	private Text FullScreenText;

	[SerializeField]
	private Text QualityText;

	[Header("Video Effects")]
	[SerializeField]
	private Text VideoEffectsText;

	[SerializeField]
	private List<GameObject> VideoEffects;

	private PlayerManager player;

	private Player rewireInput;

	private List<Vector2> resolutions = new List<Vector2>
	{
		new Vector2(640f, 480f),
		new Vector2(960f, 480f),
		new Vector2(1024f, 768f),
		new Vector2(1536f, 768f),
		new Vector2(960f, 720f),
		new Vector2(1280f, 720f),
		new Vector2(1440f, 1080f),
		new Vector2(1920f, 1080f)
	};

	private int defaultRes = 5;

	private List<string> qualitySettings = new List<string> { "Potato", "Bad", "Good" };

	private float version = 0.54f;

	public List<bool> CameraModesEnabled = new List<bool> { true, true, true };

	private int camIndex;

	private void Start()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		player = ((gameObject != null) ? gameObject.GetComponent<PlayerManager>() : null);
		rewireInput = ReInput.players.GetPlayer(0);
		menuDefaultButtons = new Dictionary<GameObject, GameObject>
		{
			{ mainMenu, mainMenuDefaultButton },
			{ loadMenu, loadMenuDefaultButton },
			{ optionsMenu, optionsDefaultButton },
			{ videoMenu, videoSettingsDefaultButton },
			{ confirmMenu, confirmDefaultButton }
		};
		if (!ES3.KeyExists("Version", "Config") || ES3.Load("Version", "Config", 0f) != version)
		{
			ES3.DeleteFile("Config");
			ES3.Save("Version", version, "Config");
		}
		Screen.SetResolution((int)resolutions[defaultRes].x, (int)resolutions[defaultRes].y, fullscreen: true, 30);
		LoadSettings();
		RefreshUi();
	}

	public void MenuOn()
	{
		Debug.Log("ON");
		RefreshUi();
		MenuChange(mainMenu);
		MenuCanvas.SetActive(value: true);
		Time.timeScale = 0f;
	}

	public void MenuOff()
	{
		Time.timeScale = 1f;
		MenuCanvas.SetActive(value: false);
	}

	public void MenuChange(GameObject menu)
	{
		foreach (KeyValuePair<GameObject, GameObject> menuDefaultButton in menuDefaultButtons)
		{
			menuDefaultButton.Key.SetActive(value: false);
		}
		menu.SetActive(value: true);
		Message.UiOnSelectDefault(menuDefaultButtons[menu]);
	}

	public void RefreshUi()
	{
		CameraMode.text = string.Join(" ", Regex.Split(ES3.Load("CameraMode", "Config", PlayerManager.CameraMode.Orbital).ToString(), "(?<!^)(?=[A-Z])")).ToUpper();
		VideoEffectsText.text = VideoEffects[ES3.Load("VideoEffects", "Config", 0)].name;
		InputMode.text = ES3.Load("InputMode", "Config", PlayerManager.InputModeGameplay.Analog).ToString().ToUpper();
		TurnSpeedSlider.value = ES3.Load("TurnSpeed", "Config", 0.5f);
		TurnSpeedText.text = TurnSpeedSlider.value.ToString("#.##");
		InvertY.text = ES3.Load("InvertY", "Config", defaultValue: false).ToString().ToUpper();
		int index = ES3.Load("Resolution", "Config", defaultRes);
		ResolutionText.text = $"{resolutions[index].x.ToString()} x {resolutions[index].y.ToString()}";
		FullScreenText.text = (ES3.Load("FullScreen", "Config", defaultValue: true) ? "FULL" : "WINDOW");
		QualityText.text = qualitySettings[ES3.Load("Quality", "Config", 2)].ToUpper();
	}

	public void LoadSettings()
	{
		VideoEffects[ES3.Load("VideoEffects", "Config", 0)].SetActive(value: true);
		ActionElementMap firstAxisMapWithAction = rewireInput.controllers.maps.GetFirstAxisMapWithAction(ControllerType.Joystick, InputNames.LookVertical, skipDisabledMaps: false);
		ActionElementMap firstAxisMapWithAction2 = rewireInput.controllers.maps.GetFirstAxisMapWithAction(ControllerType.Mouse, InputNames.LookVertical, skipDisabledMaps: false);
		if (firstAxisMapWithAction != null)
		{
			firstAxisMapWithAction.invert = ES3.Load("InvertY", "Config", defaultValue: false);
		}
		if (firstAxisMapWithAction2 != null)
		{
			firstAxisMapWithAction2.invert = ES3.Load("InvertY", "Config", defaultValue: false);
		}
		int index = ES3.Load("Resolution", "Config", defaultRes);
#if UNITY_WEBGL && !UNITY_EDITOR
		Screen.fullScreen = ES3.Load("FullScreen", "Config", defaultValue: false);
#else
		Screen.SetResolution((int)resolutions[index].x, (int)resolutions[index].y, ES3.Load("FullScreen", "Config", defaultValue: true), 30);
#endif
		QualitySettings.SetQualityLevel(ES3.Load("Quality", "Config", 2), applyExpensiveChanges: true);
	}

	public void NewGame()
	{
		confirmState = ConfirmState.NewGame;
		confirmMenu.SetActive(value: true);
		confirmQuestion.text = "Start a new game?".ToUpper();
		Message.UiOnSelectDefault(menuDefaultButtons[confirmMenu]);
	}

	public void Quit()
	{
		confirmState = ConfirmState.Quit;
		confirmQuestion.text = "Quit to desktop?".ToUpper();
		confirmMenu.SetActive(value: true);
		Message.UiOnSelectDefault(menuDefaultButtons[confirmMenu]);
	}

	public void ConfirmYes()
	{
		switch (confirmState)
		{
		case ConfirmState.NewGame:
			loadingScreen.SetActive(value: true);
			Timing.CallDelayed(1f, Segment.RealtimeUpdate, () =>
			{
				Application.LoadLevel(1);
			});
			break;
		case ConfirmState.Quit:
			Application.Quit();
			break;
		}
	}

	public void VideoEffectsToggle()
	{
		foreach (GameObject videoEffect in VideoEffects)
		{
			videoEffect.SetActive(value: false);
		}
		int num = 1 + ES3.Load("VideoEffects", "Config", 0);
		if (num >= VideoEffects.Count)
		{
			num = 0;
		}
		ES3.Save("VideoEffects", num, "Config");
		LoadSettings();
		RefreshUi();
	}

	public void InvertAxis()
	{
		bool flag = ES3.Load("InvertY", "Config", defaultValue: false);
		ES3.Save("InvertY", !flag, "Config");
		LoadSettings();
		RefreshUi();
	}

	public void SetCameraModeToggle()
	{
		do
		{
			camIndex++;
			if (camIndex >= CameraModesEnabled.Count)
			{
				camIndex = 0;
			}
		}
		while (!CameraModesEnabled[camIndex]);
		SwitchCamera(camIndex);
	}

	public void SwitchCamera(int nextCamera)
	{
		switch (nextCamera)
		{
		case 0:
			ES3.Save("CameraMode", PlayerManager.CameraMode.Orbital, "Config");
			break;
		case 1:
			ES3.Save("CameraMode", PlayerManager.CameraMode.FirstPerson, "Config");
			break;
		case 2:
			ES3.Save("CameraMode", PlayerManager.CameraMode.Cinematic, "Config");
			break;
		}
		camIndex = nextCamera;
		loadPlayerConfig();
		RefreshUi();
	}

	public void SetInputModeToggle()
	{
		PlayerManager.InputModeGameplay value = ((ES3.Load("InputMode", "Config", PlayerManager.InputModeGameplay.Analog) == PlayerManager.InputModeGameplay.Analog) ? PlayerManager.InputModeGameplay.Tank : PlayerManager.InputModeGameplay.Analog);
		switch (ES3.Load("CameraMode", "Config", PlayerManager.CameraMode.Orbital))
		{
		case PlayerManager.CameraMode.Orbital:
			ES3.Save("GameplayInputModeOrbital", value, "Config");
			break;
		case PlayerManager.CameraMode.FirstPerson:
			ES3.Save("GameplayInputModeFirst", value, "Config");
			break;
		case PlayerManager.CameraMode.Cinematic:
			ES3.Save("GameplayInputModeCinematic", value, "Config");
			break;
		}
		ES3.Save("InputMode", value, "Config");
		loadPlayerConfig();
		RefreshUi();
	}

	public void SetTurnSpeed()
	{
		PlayerManager.InputModeGameplay inputModeGameplay = ES3.Load("InputMode", "Config", PlayerManager.InputModeGameplay.Analog);
		string key = string.Empty;
		switch (ES3.Load("CameraMode", "Config", PlayerManager.CameraMode.Orbital))
		{
		case PlayerManager.CameraMode.Orbital:
			key = ((inputModeGameplay == PlayerManager.InputModeGameplay.Analog) ? "TurnSpeedOrbitalAnalog" : "TurnSpeedOrbitalTank");
			break;
		case PlayerManager.CameraMode.FirstPerson:
			key = ((inputModeGameplay == PlayerManager.InputModeGameplay.Analog) ? "TurnSpeedFirstAnalog" : "TurnSpeedFirstTank");
			break;
		case PlayerManager.CameraMode.Cinematic:
			key = ((inputModeGameplay == PlayerManager.InputModeGameplay.Analog) ? "TurnSpeedCinematicAnalog" : "TurnSpeedCinematicTank");
			break;
		}
		ES3.Save(key, TurnSpeedSlider.value, "Config");
		ES3.Save("TurnSpeed", TurnSpeedSlider.value, "Config");
		RefreshUi();
	}

	private void loadPlayerConfig()
	{
		PlayerManager.InputModeGameplay inputModeGameplay = PlayerManager.InputModeGameplay.Analog;
		float value = 0.5f;
		switch (ES3.Load("CameraMode", "Config", PlayerManager.CameraMode.Orbital))
		{
		case PlayerManager.CameraMode.Orbital:
			inputModeGameplay = ES3.Load("GameplayInputModeOrbital", "Config", PlayerManager.InputModeGameplay.Analog);
			value = ((inputModeGameplay == PlayerManager.InputModeGameplay.Analog) ? ES3.Load("TurnSpeedOrbitalAnalog", "Config", 0.5f) : ES3.Load("TurnSpeedOrbitalTank", "Config", 0.2f));
			break;
		case PlayerManager.CameraMode.FirstPerson:
			inputModeGameplay = ES3.Load("GameplayInputModeFirst", "Config", PlayerManager.InputModeGameplay.Analog);
			value = ((inputModeGameplay == PlayerManager.InputModeGameplay.Analog) ? ES3.Load("TurnSpeedFirstAnalog", "Config", 0.5f) : ES3.Load("TurnSpeedFirstTank", "Config", 0.5f));
			break;
		case PlayerManager.CameraMode.Cinematic:
			inputModeGameplay = ES3.Load("GameplayInputModeCinematic", "Config", PlayerManager.InputModeGameplay.Analog);
			value = ((inputModeGameplay == PlayerManager.InputModeGameplay.Analog) ? ES3.Load("TurnSpeedCinematicAnalog", "Config", 0.15f) : ES3.Load("TurnSpeedCinematicTank", "Config", 0.6f));
			break;
		}
		ES3.Save("InputMode", inputModeGameplay, "Config");
		ES3.Save("TurnSpeed", value, "Config");
	}

	public void ResolutionNext(int direction)
	{
		int num = direction + ES3.Load("Resolution", "Config", 0);
		if (num >= resolutions.Count)
		{
			num = 0;
		}
		if (num < 0)
		{
			num = resolutions.Count - 1;
		}
		ES3.Save("Resolution", num, "Config");
		LoadSettings();
		RefreshUi();
	}

	public void FullScreenToggle()
	{
		bool flag = ES3.Load("FullScreen", "Config", defaultValue: true);
		ES3.Save("FullScreen", !flag, "Config");
		LoadSettings();
		RefreshUi();
	}

	public void QualityNext()
	{
		int num = 1 + ES3.Load("Quality", "Config", 2);
		if (num >= qualitySettings.Count)
		{
			num = 0;
		}
		if (num < 0)
		{
			num = qualitySettings.Count - 1;
		}
		ES3.Save("Quality", num, "Config");
		LoadSettings();
		RefreshUi();
	}
}
