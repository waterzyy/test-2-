using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeUi : MonoBehaviour
{
	private GameObject canvas;

	private Image image;

	private void OnEnable()
	{
		Message.FadeEvent = (Action<bool, float>)Delegate.Combine(Message.FadeEvent, new Action<bool, float>(Fade));
		Message.FadeColorEvent = (Action<bool, float, Color>)Delegate.Combine(Message.FadeColorEvent, new Action<bool, float, Color>(FadeColor));
	}

	private void OnDisable()
	{
		Message.FadeEvent = (Action<bool, float>)Delegate.Remove(Message.FadeEvent, new Action<bool, float>(Fade));
		Message.FadeColorEvent = (Action<bool, float, Color>)Delegate.Remove(Message.FadeColorEvent, new Action<bool, float, Color>(FadeColor));
	}

	private void Awake()
	{
		canvas = GetComponentInChildren<Canvas>(includeInactive: true).gameObject;
		image = GetComponentInChildren<Image>(includeInactive: true);
		canvas.SetActive(value: false);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			canvas.SetActive(value: false);
		}
	}

	public void FadeColor(bool toggle, float time, Color color)
	{
		Debug.Log(color);
		image.color = color;
		fade(toggle, time);
	}

	public void Fade(bool toggle, float time)
	{
		image.color = Color.black;
		fade(toggle, time);
	}

	private void fade(bool toggle, float time)
	{
		float num = 0f;
		if (toggle)
		{
			num = 1f;
			image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
		}
		canvas.SetActive(value: true);
		image.DOKill();
		if (time == 0f)
		{
			image.color = new Color(image.color.r, image.color.g, image.color.b, num);
			if (!toggle)
			{
				canvas.SetActive(value: false);
			}
			return;
		}
		image.DOFade(num, time).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			if (!toggle)
			{
				canvas.SetActive(value: false);
			}
		});
	}
}
