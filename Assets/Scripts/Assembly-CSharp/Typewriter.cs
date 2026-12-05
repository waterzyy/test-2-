using System.Collections;
using MEC;
using UnityEngine;
using UnityEngine.UI;

public class Typewriter : MonoBehaviour
{
	public static bool isBusy;

	[SerializeField]
	private Color nameColor;

	[SerializeField]
	private Text uiText;

	private float typeRate = 0.01f;

	private CoroutineHandle typeHandle;

	private CoroutineHandle typeCallbackHandle;

	private Coroutine typeCoroutine;

	public void TypeIgnoreTimeScale(string input, Text output)
	{
		StopTyping();
		typeCoroutine = StartCoroutine(typeRoutineIgnoreTimeScale(input, output));
	}

	private IEnumerator typeRoutineIgnoreTimeScale(string input, Text output)
	{
		isBusy = true;
		string displayString = string.Empty;
		for (int i = 0; i < input.Length; i++)
		{
			displayString = (output.text = displayString + input[i]);
			yield return new WaitForSecondsRealtime(typeRate);
		}
		output.text = input;
		isBusy = false;
	}

	public void TypeDialogue(string name, string input, Text output)
	{
		StopTyping();
		typeCoroutine = StartCoroutine(typeDialogue(name, input, output));
	}

	private IEnumerator typeDialogue(string name, string input, Text output)
	{
		isBusy = true;
		if (name != string.Empty)
		{
			name = "<color=yellow>" + name + "</color>\n ";
		}
		string displayString = name;
		for (int i = 0; i < input.Length; i++)
		{
			displayString = (output.text = displayString + input[i]);
			yield return new WaitForSecondsRealtime(typeRate);
		}
		output.text = name + input;
		isBusy = false;
	}

	public void StopTyping()
	{
		Timing.KillCoroutines(typeHandle);
		Timing.KillCoroutines(typeCallbackHandle);
		if (typeCoroutine != null)
		{
			StopCoroutine(typeCoroutine);
		}
		isBusy = false;
	}
}
