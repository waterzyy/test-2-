using System;
using UnityEngine;
using UnityEngine.UI;

public class SubtitleManager : MonoBehaviour
{
	private GameObject canvas;

	[Header("Subtitles")]
	[SerializeField]
	private GameObject choices;

	[SerializeField]
	private Text subtitle;

	[SerializeField]
	private Text choice0;

	[SerializeField]
	private Text choice1;

	[SerializeField]
	private GameObject defaultSelectButtonForGamepad;

	[Header("SubtitlesInventory")]
	[SerializeField]
	private GameObject choicesInventory;

	[SerializeField]
	private Text subtitleInventory;

	[SerializeField]
	private Text choice0Inventory;

	[SerializeField]
	private Text choice1Inventory;

	[SerializeField]
	private GameObject defaultSelectButtonForGamepadInventory;

	private Typewriter typewriter;

	private void OnEnable()
	{
		Message.SubtitleToggleEvent = (Action<bool>)Delegate.Combine(Message.SubtitleToggleEvent, new Action<bool>(Toggle));
		Message.SubtitleUiEvent = (Action<string>)Delegate.Combine(Message.SubtitleUiEvent, new Action<string>(WriteSubtitle));
		Message.SubtitleNameUiEvent = (Action<string, string>)Delegate.Combine(Message.SubtitleNameUiEvent, new Action<string, string>(WriteSubtitleWithName));
		Message.StopTypingDisplayFullEvent = (Action<string, string>)Delegate.Combine(Message.StopTypingDisplayFullEvent, new Action<string, string>(StopTypeDisplayFull));
		Message.ChoiceUiEvent = (Action<string, string>)Delegate.Combine(Message.ChoiceUiEvent, new Action<string, string>(DisplayChoices));
		Message.SubtitleUiInventoryEvent = (Action<string>)Delegate.Combine(Message.SubtitleUiInventoryEvent, new Action<string>(WriteSubtitleInventory));
		Message.StopTypingDisplayFullInventoryEvent = (Action<string>)Delegate.Combine(Message.StopTypingDisplayFullInventoryEvent, new Action<string>(StopTypeDisplayFullInventory));
		Message.ChoiceUiInventoryEvent = (Action<string, string>)Delegate.Combine(Message.ChoiceUiInventoryEvent, new Action<string, string>(DisplayChoicesInventory));
	}

	private void OnDisable()
	{
		Message.SubtitleToggleEvent = (Action<bool>)Delegate.Remove(Message.SubtitleToggleEvent, new Action<bool>(Toggle));
		Message.SubtitleUiEvent = (Action<string>)Delegate.Remove(Message.SubtitleUiEvent, new Action<string>(WriteSubtitle));
		Message.SubtitleNameUiEvent = (Action<string, string>)Delegate.Remove(Message.SubtitleNameUiEvent, new Action<string, string>(WriteSubtitleWithName));
		Message.StopTypingDisplayFullEvent = (Action<string, string>)Delegate.Remove(Message.StopTypingDisplayFullEvent, new Action<string, string>(StopTypeDisplayFull));
		Message.ChoiceUiEvent = (Action<string, string>)Delegate.Remove(Message.ChoiceUiEvent, new Action<string, string>(DisplayChoices));
		Message.SubtitleUiInventoryEvent = (Action<string>)Delegate.Remove(Message.SubtitleUiInventoryEvent, new Action<string>(WriteSubtitleInventory));
		Message.StopTypingDisplayFullInventoryEvent = (Action<string>)Delegate.Remove(Message.StopTypingDisplayFullInventoryEvent, new Action<string>(StopTypeDisplayFullInventory));
		Message.ChoiceUiInventoryEvent = (Action<string, string>)Delegate.Remove(Message.ChoiceUiInventoryEvent, new Action<string, string>(DisplayChoicesInventory));
	}

	private void Start()
	{
		canvas = GetComponentInChildren<Canvas>(includeInactive: true).gameObject;
		typewriter = base.gameObject.AddComponent<Typewriter>();
	}

	public void Toggle(bool toggle)
	{
		subtitle.text = string.Empty;
		canvas.SetActive(toggle);
		choices.SetActive(value: false);
	}

	public void WriteSubtitle(string subtitle)
	{
		WriteSubtitleWithName(string.Empty, subtitle);
	}

	public void WriteSubtitleWithName(string name, string subtitle)
	{
		typewriter.TypeDialogue(name, subtitle, this.subtitle);
	}

	public void StopTypeDisplayFull(string name, string subtitle)
	{
		typewriter.StopTyping();
		if (name != string.Empty)
		{
			name = "<color=yellow>" + name + "</color>\n ";
		}
		this.subtitle.text = name + subtitle;
	}

	public void DisplayChoices(string choice0, string choice1)
	{
		this.choice0.text = choice0;
		this.choice1.text = choice1;
		choices.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		if (Message.UiOnSelectDefault != null)
		{
			Message.UiOnSelectDefault(defaultSelectButtonForGamepad);
		}
	}

	public void ChoiceSelect(int choice)
	{
		if (Message.ChoiceMadeEvent != null)
		{
			Message.ChoiceMadeEvent(choice);
		}
	}

	public void WriteSubtitleInventory(string subtitle)
	{
		typewriter.TypeDialogue(string.Empty, subtitle, subtitleInventory);
	}

	public void StopTypeDisplayFullInventory(string subtitle)
	{
		typewriter.StopTyping();
		subtitleInventory.text = subtitle;
	}

	public void DisplayChoicesInventory(string choice0, string choice1)
	{
		choice0Inventory.text = choice0;
		choice1Inventory.text = choice1;
		choicesInventory.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		Message.UiOnSelectDefault(defaultSelectButtonForGamepadInventory);
	}

	public void ChoiceSelectInventory(int choice)
	{
		choicesInventory.SetActive(value: false);
		if (Message.ChoiceMadeInventoryEvent != null)
		{
			Message.ChoiceMadeInventoryEvent(choice);
		}
	}
}
