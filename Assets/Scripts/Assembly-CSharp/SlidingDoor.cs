using System.Collections;
using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
	public bool LevelDoor;

	private Transform myTransform;

	private Renderer myRenderer;

	private AudioSource myAudio;

	private void Start()
	{
		myTransform = base.transform;
		myRenderer = GetComponent<Renderer>();
		myAudio = GetComponent<AudioSource>();
	}

	public void OpenDoor()
	{
		StartCoroutine(SlideDoor(-1));
	}

	public IEnumerator SlideDoor(int direction)
	{
		Vector3 tempVector3 = myTransform.localScale;
		float slide = 1f;
		myAudio.Play();
		while ((double)slide > 0.1)
		{
			slide = (tempVector3.x = slide + (float)(direction * 3) * Time.deltaTime);
			myTransform.localScale = tempVector3;
			yield return 0;
		}
		yield return new WaitForSeconds(0.5f);
		slide = 0f;
		direction = 1;
		while (slide < 1f)
		{
			slide = (tempVector3.x = slide + (float)(direction * 3) * Time.deltaTime);
			myTransform.localScale = tempVector3;
			yield return 0;
		}
		tempVector3.x = 1f;
		myTransform.localScale = tempVector3;
	}

	public IEnumerator DisappearDoor()
	{
		myRenderer.enabled = false;
		yield return new WaitForSeconds(0.5f);
		myRenderer.enabled = true;
	}
}
