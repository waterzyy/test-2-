using System;
using MEC;
using Rewired;
using Rewired.Integration.UnityUI;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControllerState : MonoBehaviour
{
	public static ControllerState i;

	[ReadOnly]
	[SerializeField]
	private bool uiToggle;

	[ReadOnly]
	[SerializeField]
	private GameObject selectDefault;

	[Header("Ui Stuff")]
	[SerializeField]
	private GameObject gamepadControls;

	[SerializeField]
	private GameObject keyboardControls;

	private RewiredStandaloneInputModule inputModule;

	private ControllerType controller;

	public static ControllerType ControllerTypeCurrent => i.ControllerCurrent;

	public ControllerType ControllerCurrent
	{
		get
		{
			return controller;
		}
		set
		{
			controller = value;
			if (gamepadControls != null && keyboardControls != null)
			{
				gamepadControls.SetActive(value: false);
				keyboardControls.SetActive(value: false);
				if (value == ControllerType.Joystick)
				{
					gamepadControls.SetActive(value: true);
				}
				else
				{
					keyboardControls.SetActive(value: true);
				}
			}
			if (uiToggle)
			{
				Cursor.lockState = ((value == ControllerType.Joystick) ? CursorLockMode.Locked : CursorLockMode.None);
				Cursor.visible = ((value != ControllerType.Joystick) ? true : false);
				if (value == ControllerType.Joystick)
				{
					EventSystem.current.SetSelectedGameObject(selectDefault);
				}
				else
				{
					EventSystem.current.SetSelectedGameObject(null);
				}
				if (value == ControllerType.Joystick)
				{
					inputModule.submitButton = "Action";
				}
				else
				{
					inputModule.submitButton = string.Empty;
				}
			}
		}
	}

	private void OnEnable()
	{
		Message.UiOnSelectDefault = (Action<GameObject>)Delegate.Combine(Message.UiOnSelectDefault, new Action<GameObject>(UiOn));
		Message.PlayerStateChangedEvent = (Action<PlayerManager.StateType>)Delegate.Combine(Message.PlayerStateChangedEvent, new Action<PlayerManager.StateType>(UiOffCheck));
	}

	private void OnDisable()
	{
		Message.UiOnSelectDefault = (Action<GameObject>)Delegate.Remove(Message.UiOnSelectDefault, new Action<GameObject>(UiOn));
		Message.PlayerStateChangedEvent = (Action<PlayerManager.StateType>)Delegate.Remove(Message.PlayerStateChangedEvent, new Action<PlayerManager.StateType>(UiOffCheck));
	}

	private void Start()
	{
		if (i == null)
		{
			i = this;
		}
		else
		{
			Debug.Log(base.gameObject?.ToString() + " Destroyed");
			UnityEngine.Object.Destroy(base.gameObject);
		}
		inputModule = GetComponent<RewiredStandaloneInputModule>();
	}

	private void Update()
	{
		ControllerType type = ReInput.controllers.GetLastActiveController().type;
		if (type != ControllerCurrent)
		{
			ControllerCurrent = type;
		}
	}

	public void UiOn(GameObject selected)
	{
		uiToggle = true;
		selectDefault = selected;
		Timing.CallDelayed(float.NegativeInfinity, () =>
		{
			ControllerCurrent = ControllerCurrent;
		});
	}

	public void UiOffCheck(PlayerManager.StateType newPlayerState)
	{
		if (uiToggle && newPlayerState == PlayerManager.StateType.Gameplay)
		{
			uiToggle = false;
		}
		EventSystem.current.SetSelectedGameObject(null);
	}
}
