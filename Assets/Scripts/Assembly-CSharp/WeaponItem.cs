using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;

public class WeaponItem : Item
{
	public enum DamageTypes
	{
		Cone = 0,
		Ray = 1,
		Projectile = 2
	}

	[Header("Weapon Stuff")]
	public float RateOfAttack = 0.5f;

	public GameObject WeaponModel;

	public bool CanMove;

	[Header("Damage")]
	public DamageTypes DamageType;

	public float AmountDamage = 20f;

	public float DistDamage = 20f;

	public float ConeAngleDamage = 70f;

	public Transform OriginDamage;

	public Vector3 EnemyOffset;

	public int RayAmount;

	public Vector2 RaySpreadFactor;

	[Header("Animation")]
	[ES3NonSerializable]
	public bool fadeAnimation;

	public float TransitionTime = 0.5f;

	public int CarryLayer;

	public int AimAttackLayer;

	public string carryAnim;

	public string AimAnim;

	public List<string> AttackAnim;

	public bool AdjustWeapon;

	public Vector3 WeaponCarryPos;

	public Quaternion WeaponCarryRot;

	public Vector3 WeaponAimShootPos;

	public Quaternion WeaponAimShootRot;

	[Header("Effects")]
	[ES3NonSerializable]
	public GameObject BloodSplatterDecal;

	[ES3NonSerializable]
	public GameObject BloodSpatterParticles;

	[ES3NonSerializable]
	public GameObject WallDamageDecal;

	[ES3NonSerializable]
	public GameObject WallDamageParticles;

	[ES3NonSerializable]
	public GameObject SmokeParticlesPrefab;

	[Header("Audio")]
	[ES3NonSerializable]
	public AudioSourceRandom AttackAudio;

	[ES3NonSerializable]
	public AudioSourceRandom EnemyHitAudio;

	[ES3NonSerializable]
	public AudioSourceRandom ObjectHitAudio;

	[Header("Gun Stuff")]
	public int AmmoLoaded;

	public int ClipSize = -1;

	public Item AmmoItem;

	public string EmptyAnim;

	public string ReloadAnim;

	public float ReloadTime;

	public GameObject MagazineModel;

	public AudioSourceRandom EmptyAudio;

	public AudioSourceRandom ReloadAudio;

	[Header("Events")]
	[ES3NonSerializable]
	public UnityEvent OnAttackEvent;

	public override void Start()
	{
		if (ClipSize > 0)
		{
			AmountUi = $"{AmmoLoaded}/{ClipSize}";
		}
	}

	public void SmokeSpawnPool(Transform spawnPt)
	{
		Pool.SpawnParticles(SmokeParticlesPrefab, spawnPt.position, spawnPt.rotation);
	}

	public void Flash(GameObject light)
	{
		light.SetActive(value: true);
		Timing.CallDelayed(0.05f, () =>
		{
			light.SetActive(value: false);
		});
	}
}
