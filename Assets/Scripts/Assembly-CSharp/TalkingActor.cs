using System.Collections.Generic;
using MEC;
using UnityEngine;

public class TalkingActor : MonoBehaviour
{
	[SerializeField]
	private Renderer actorMesh;

	[SerializeField]
	private Material normalMat;

	[SerializeField]
	private Material openMouth;

	[SerializeField]
	private Vector2 rate = new Vector2(0.2f, 0.6f);

	private CoroutineHandle talkingHandle;

	private CoroutineHandle talkingAutoHandle;

	public void StartTalking()
	{
		talkingHandle = Timing.RunCoroutine(talking());
	}

	public void StopTalking()
	{
		Timing.KillCoroutines(talkingHandle);
		actorMesh.material = normalMat;
	}

	private IEnumerator<float> talking()
	{
		while (true)
		{
			actorMesh.material = openMouth;
			yield return Timing.WaitForSeconds(rate.Random());
			actorMesh.material = normalMat;
			yield return Timing.WaitForSeconds(rate.Random());
		}
	}

	public void StartAutoTalking(AudioSource audio)
	{
		talkingAutoHandle = Timing.RunCoroutine(autoTalking(audio));
	}

	public void StopAutoTalking()
	{
		Timing.KillCoroutines(talkingAutoHandle);
		actorMesh.material = normalMat;
	}

	private IEnumerator<float> autoTalking(AudioSource audio)
	{
		while (true)
		{
			if (audio.isPlaying)
			{
				actorMesh.material = openMouth;
				yield return Timing.WaitForSeconds(rate.Random());
				actorMesh.material = normalMat;
				yield return Timing.WaitForSeconds(rate.Random());
			}
			else
			{
				yield return float.NegativeInfinity;
			}
		}
	}
}
