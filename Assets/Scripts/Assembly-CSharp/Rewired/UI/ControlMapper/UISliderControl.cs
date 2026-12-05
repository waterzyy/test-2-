using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rewired.UI.ControlMapper
{
	[AddComponentMenu("")]
	public class UISliderControl : UIControl
	{
		public Image iconImage;

		public Slider slider;

		private bool _showIcon;

		private bool _showSlider;

		public bool showIcon
		{
			get
			{
				return _showIcon;
			}
			set
			{
				if (!(iconImage == null))
				{
					iconImage.gameObject.SetActive(value);
					_showIcon = value;
				}
			}
		}

		public bool showSlider
		{
			get
			{
				return _showSlider;
			}
			set
			{
				if (!(slider == null))
				{
					slider.gameObject.SetActive(value);
					_showSlider = value;
				}
			}
		}

		public override void SetCancelCallback(Action cancelCallback)
		{
			base.SetCancelCallback(cancelCallback);
			if (cancelCallback == null || slider == null)
			{
				return;
			}
			if (slider is ICustomSelectable)
			{
				(slider as ICustomSelectable).CancelEvent += () =>
				{
					cancelCallback();
				};
				return;
			}
			UnityEngine.EventSystems.EventTrigger eventTrigger = slider.GetComponent<UnityEngine.EventSystems.EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = slider.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
			}
			UnityEngine.EventSystems.EventTrigger.Entry entry = new UnityEngine.EventSystems.EventTrigger.Entry();
			entry.callback = new UnityEngine.EventSystems.EventTrigger.TriggerEvent();
			entry.eventID = EventTriggerType.Cancel;
			entry.callback.AddListener((BaseEventData data) =>
			{
				cancelCallback();
			});
			if (eventTrigger.triggers == null)
			{
				eventTrigger.triggers = new List<UnityEngine.EventSystems.EventTrigger.Entry>();
			}
			eventTrigger.triggers.Add(entry);
		}
	}
}
