using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Room : MonoBehaviour
{
	public List<GameObject> ActivateInRoom;

	public List<Transform> SearchPts;

	public UnityEvent OnEnterEvent;

	public UnityEvent OnExitEvent;

	private Room lastRoom;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
