using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationEvents : MonoBehaviour
{
	[HelpBox("Can use up to 8 events in the animation", HelpBoxMessageType.None)]
	[NonReorderable]
	public List<UnityEvent> Events = new List<UnityEvent>();

	public void Event00()
	{
		Events[0].Invoke();
	}

	public void Event01()
	{
		Events[1].Invoke();
	}

	public void Event02()
	{
		Events[2].Invoke();
	}

	public void Event03()
	{
		Events[3].Invoke();
	}

	public void Event04()
	{
		Events[4].Invoke();
	}

	public void Event05()
	{
		Events[5].Invoke();
	}

	public void Event06()
	{
		Events[6].Invoke();
	}

	public void Event07()
	{
		Events[7].Invoke();
	}
}
