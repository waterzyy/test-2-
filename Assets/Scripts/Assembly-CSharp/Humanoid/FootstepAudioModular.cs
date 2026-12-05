using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;

namespace Humanoid
{
	public class FootstepAudioModular : MonoBehaviour
	{
		[Serializable]
		public class SendAlertNoise : UnityEvent<float>
		{
		}

		[Serializable]
		public class StepCycleData
		{
			public GroundType Ground;

			public Vector2 VolumeRange;

			public float AlertRadius;

			public AudioClip[] CycleAudio = new AudioClip[2];

			private int indexCurent;

			public AudioClip GetNextClip()
			{
				indexCurent++;
				if (indexCurent >= CycleAudio.Length)
				{
					indexCurent = 0;
				}
				return CycleAudio[indexCurent];
			}
		}

		public enum GroundType
		{
			Carpet = 0,
			Cement = 1,
			Wood = 2,
			Tile = 3,
			Stairs = 4,
			Grass = 5,
			Dirt = 6,
			Metal = 7,
			Rubble = 8,
			Water = 9,
			Cement2 = 10,
			Water2 = 11
		}

		[SerializeField]
		[ReadOnly]
		private GroundType currentCycle;

		[SerializeField]
		private AudioSource AudioSource;

		[SerializeField]
		private StepCycleData[] StepCyclesData = new StepCycleData[1];

		private Dictionary<string, StepCycleData> StepCycles = new Dictionary<string, StepCycleData>();

		[SerializeField]
		[Range(0.1f, 2f)]
		private float walkRate = 1f;

		[SerializeField]
		[Range(0.1f, 2f)]
		private float runRate = 1f;

		[ReadOnly]
		[SerializeField]
		private float footstepSpeed;

		private StepCycleData cycle;

		private float timer;

		private bool isRunning;

		[SerializeField]
		private SendAlertNoise sendAlertNoiseOnStep;

		private Motor2dModular motor;

		public float AlertRadius { get; set; }

		private void Start()
		{
			motor = GetComponent<Motor2dModular>();
			addCycleIfFound("Ground Carpet", GroundType.Carpet);
			addCycleIfFound("Ground Cement", GroundType.Cement);
			addCycleIfFound("Ground Grass", GroundType.Grass);
			addCycleIfFound("GroundStairs", GroundType.Stairs);
			addCycleIfFound("Ground Tile", GroundType.Tile);
			addCycleIfFound("Ground Wood", GroundType.Wood);
			addCycleIfFound("Ground Metal", GroundType.Metal);
			addCycleIfFound("Ground Rubble", GroundType.Rubble);
			addCycleIfFound("Ground Water", GroundType.Water);
			addCycleIfFound("Ground Cement2", GroundType.Cement2);
			addCycleIfFound("Ground Water2", GroundType.Water2);
			cycle = StepCycles["Ground Carpet"];
			Timing.RunCoroutine(MecUtil.Update(mecUpdate, this));
		}

		private void addCycleIfFound(string tag, GroundType groundType)
		{
			StepCycleData stepCycleData = Array.Find(StepCyclesData, (StepCycleData x) => x.Ground == groundType);
			if (stepCycleData != null)
			{
				StepCycles.Add(tag, stepCycleData);
			}
		}

		public void mecUpdate()
		{
			if (!motor.isCrouching && motor.isGrounded && !(motor.ForwardAmount <= 0f))
			{
				if (motor.ForwardAmount < 0.7f)
				{
					footstepSpeed = (1f - motor.ForwardAmount) * walkRate;
					isRunning = false;
				}
				else
				{
					footstepSpeed = (1.3f - motor.ForwardAmount) * runRate;
					isRunning = true;
				}
				if (StepCycles.ContainsKey(motor.GroundTag))
				{
					cycle = StepCycles[motor.GroundTag];
					currentCycle = cycle.Ground;
				}
				playFootstep();
			}
		}

		private void playFootstep()
		{
			timer += 1f * Time.deltaTime;
			if (!(timer < footstepSpeed))
			{
				sendAlertNoiseOnStep.Invoke(isRunning ? cycle.AlertRadius : (cycle.AlertRadius / 4f));
				AudioSource.volume = (isRunning ? cycle.VolumeRange.Random() : (cycle.VolumeRange.Random() / 4f));
				AudioSource.pitch = new Vector2(0.8f, 1.1f).Random();
				AudioSource.clip = cycle.GetNextClip();
				AudioSource.Play();
				timer = 0f;
			}
		}
	}
}
