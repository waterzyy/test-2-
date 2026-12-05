using System;
using UnityEngine;
using UnityEngine.UI;

public class DocumentReader : MonoBehaviour
{
	public Text DocumentTextDisplay;

	public RawImage RawImageDisplay;

	public GameObject NextButton;

	public GameObject PreviousButton;

	public GameObject ExitButton;

	public AudioSourceVariable TurnPageAudio;

	private PlayerManager player;

	private GameObject canvas;

	private Document cachedDocument;

	[ReadOnly]
	[SerializeField]
	private int currentPage;

	private bool collectDocument;

	private void OnEnable()
	{
		Message.ReadDocumentEvent = (Action<Document, bool>)Delegate.Combine(Message.ReadDocumentEvent, new Action<Document, bool>(ReadDocument));
	}

	private void OnDisable()
	{
		Message.ReadDocumentEvent = (Action<Document, bool>)Delegate.Remove(Message.ReadDocumentEvent, new Action<Document, bool>(ReadDocument));
	}

	private void Awake()
	{
		canvas = GetComponentInChildren<Canvas>(includeInactive: true).gameObject;
		canvas.SetActive(value: false);
	}

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerManager>();
	}

	public void ReadDocument(Document document, bool collectDocument)
	{
		this.collectDocument = collectDocument;
		if (collectDocument)
		{
			Message.PlayerChangeStateEvent(PlayerManager.StateType.CantMove);
			player.DocumentsCollected.Add(document);
		}
		cachedDocument = document;
		currentPage = 0;
		canvas.SetActive(value: true);
		flipPage();
	}

	public void Exit()
	{
		if (collectDocument)
		{
			canvas.SetActive(value: false);
			Message.PlayerChangeStateEvent(PlayerManager.StateType.Gameplay);
		}
		else
		{
			player.DocumentReaderExitPressed(default);
		}
	}

	public void ExitToInventory()
	{
		canvas.SetActive(value: false);
	}

	public void NextButtonClick()
	{
		currentPage++;
		flipPage();
	}

	public void PreviousButtonClick()
	{
		currentPage--;
		flipPage();
	}

	public void ExitButtonClick()
	{
		Exit();
	}

	private void flipPage()
	{
		DocumentTextDisplay.text = cachedDocument.Pages[currentPage].Text;
		if (cachedDocument.Pages[currentPage].Image != null)
		{
			RawImageDisplay.texture = cachedDocument.Pages[currentPage].Image;
			RawImageDisplay.enabled = true;
		}
		else
		{
			RawImageDisplay.enabled = false;
		}
		TurnPageAudio.Play();
		refreshButtonDisplay();
	}

	private void refreshButtonDisplay()
	{
		if (cachedDocument.Pages.Length == 1)
		{
			NextButton.SetActive(value: false);
			PreviousButton.SetActive(value: false);
			ExitButton.SetActive(value: true);
			Message.UiOnSelectDefault(ExitButton);
		}
		else if (currentPage == 0)
		{
			NextButton.SetActive(value: true);
			PreviousButton.SetActive(value: false);
			ExitButton.SetActive(value: true);
			Message.UiOnSelectDefault(NextButton);
		}
		else if (currentPage == cachedDocument.Pages.Length - 1)
		{
			NextButton.SetActive(value: false);
			PreviousButton.SetActive(value: true);
			ExitButton.SetActive(value: true);
			Message.UiOnSelectDefault(ExitButton);
		}
		else
		{
			NextButton.SetActive(value: true);
			PreviousButton.SetActive(value: true);
			ExitButton.SetActive(value: true);
			Message.UiOnSelectDefault(NextButton);
		}
	}
}
