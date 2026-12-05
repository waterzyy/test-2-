using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class Photo
{
	public string Name;

	public GameObject CollectedCheckmarkUI;

	public List<Collider> CollidersInFrame = new List<Collider>();

	public BoxCollider FocusBoxCollider;

	public UnityEvent PhotoTakenEvent;
}
