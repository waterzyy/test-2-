using System;
using UnityEngine;
using UnityEngine.Events;

namespace Humanoid
{
	public class Motor2dModular : MonoBehaviour
	{
		public enum RootMotionType
		{
			Override = 0,
			On = 1,
			Off = 2
		}

		public float GroundCheckDistance = 0.5f;

		public Vector3 JumpPower = new Vector3(1.5f, 8f, 1.5f);

		public float GravityMultiplier = 2f;

		public bool CantFall;

		public RootMotionType RootMotion;

		public float m_MovingTurnSpeed = 360f;

		public float m_StationaryTurnSpeed = 180f;

		public float MoveSpeedMultiplier = 1f;

		public float m_AnimSpeedMultiplier = 1f;

		public LayerMask CrouchingLayers;

		[ReadOnly]
		public bool isCrouching;

		[ReadOnly]
		public bool isGrounded;

		[ReadOnly]
		public float ForwardAmount;

		[ReadOnly]
		public string GroundTag;

		[ReadOnly]
		public bool isSliding;

		[ReadOnly]
		[SerializeField]
		protected Vector3 rigidbodyVelocity;

		protected int forwardFloat;

		protected int turnFloat;

		protected int crouchBool;

		protected int groundedBool;

		protected int jumpBool;

		protected float turnSpeed;

		protected float runCycleLegOffset = 0.2f;

		protected const float kHalf = 0.5f;

		protected float capsuleHeight;

		protected Vector3 capsuleCenter;

		protected Vector3 moveBlend;

		protected Vector3 velocity;

		public Vector3 moveInput;

		protected float OrigGroundCheckDistance;

		private Vector3 groundNormal;

		private float turnAmount;

		protected new GameObject gameObject;

		protected new Transform transform;

		protected Rigidbody rigidbody;

		protected Animator animator;

		protected CapsuleCollider capsuleCollider;

		[SerializeField]
		private UnityEvent jumpAudioEvent;

		[SerializeField]
		private UnityEvent landAudioEvent;

		[SerializeField]
		[ReadOnly]
		protected bool stationaryJump;

		public Vector3 takeOff;

		public void MoveSpeedMultiplierSet(float value)
		{
			MoveSpeedMultiplier = value;
		}

		protected virtual void Awake()
		{
			forwardFloat = Animator.StringToHash("Forward");
			turnFloat = Animator.StringToHash("Turn");
			crouchBool = Animator.StringToHash("Crouch");
			groundedBool = Animator.StringToHash("OnGround");
			jumpBool = Animator.StringToHash("Jump");
		}

		protected virtual void Start()
		{
			gameObject = base.gameObject;
			transform = base.transform;
			rigidbody = GetComponent<Rigidbody>();
			animator = GetComponent<Animator>();
			capsuleCollider = GetComponent<CapsuleCollider>();
			rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
			OrigGroundCheckDistance = GroundCheckDistance;
			capsuleHeight = capsuleCollider.height;
			capsuleCenter = capsuleCollider.center;
		}

		public void ResetAnimatorVariables()
		{
			animator.SetFloat(forwardFloat, 0f);
			animator.SetFloat(turnFloat, 0f);
			animator.SetBool(crouchBool, value: false);
			animator.SetBool(groundedBool, value: true);
		}

		public virtual void OnAnimatorMove()
		{
			switch (RootMotion)
			{
			case RootMotionType.Override:
				if (isGrounded && Time.deltaTime > 0f)
				{
					velocity = animator.deltaPosition * MoveSpeedMultiplier / Time.deltaTime;
					velocity.y = rigidbody.velocity.y;
					rigidbody.velocity = velocity;
				}
				break;
			case RootMotionType.On:
				animator.ApplyBuiltinRootMotion();
				break;
			case RootMotionType.Off:
				break;
			}
		}

		public void Move2d(Vector3 move, bool crouch, bool jump)
		{
			if (move.magnitude > 1f)
			{
				move.Normalize();
			}
			move = transform.InverseTransformDirection(move);
			move = Vector3.ProjectOnPlane(move, groundNormal);
			turnAmount = Mathf.Atan2(move.x, move.z);
			if (turnAmount == (float)Math.PI)
			{
				turnAmount = 0f;
			}
			ForwardAmount = move.z;
			if (ForwardAmount < 0f)
			{
				if (turnAmount > 1f)
				{
					turnAmount = 1f;
				}
				if (turnAmount < -1f)
				{
					turnAmount = -1f;
				}
			}
			turnSpeed = Mathf.Lerp(m_StationaryTurnSpeed, m_MovingTurnSpeed, ForwardAmount);
			transform.Rotate(0f, turnAmount * turnSpeed * Time.deltaTime, 0f);
			CheckGroundStatus();
			if (isGrounded)
			{
				HandleGroundedMovement(crouch, jump);
			}
			else
			{
				HandleAirborneMovement();
				if (stationaryJump)
				{
					rigidbody.AddRelativeForce(new Vector3(0f, 0f, moveInput.magnitude) * 8f);
				}
			}
			ScaleCapsuleForCrouching(crouch);
			PreventStandingInLowHeadroom();
			rigidbodyVelocity = rigidbody.velocity;
			animator.SetFloat(forwardFloat, ForwardAmount, 0.1f, Time.deltaTime);
			animator.SetFloat(turnFloat, turnAmount, 0.1f, Time.deltaTime);
			animator.SetBool(crouchBool, isCrouching);
			animator.SetBool(groundedBool, isGrounded);
			if (!isGrounded)
			{
				animator.SetFloat(jumpBool, rigidbody.velocity.y);
			}
			float value = (float)((Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime + runCycleLegOffset, 1f) < 0.5f) ? 1 : (-1)) * ForwardAmount;
			if (isGrounded)
			{
				animator.SetFloat("JumpLeg", value);
			}
			if (isGrounded && move.magnitude > 0f)
			{
				animator.speed = m_AnimSpeedMultiplier;
			}
			else
			{
				animator.speed = 1f;
			}
		}

		protected void CheckGroundStatus()
		{
			if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out var hitInfo, GroundCheckDistance))
			{
				if (hitInfo.collider.CompareTag("GroundStairs"))
				{
					groundNormal = Vector3.up;
					GroundCheckDistance = 0.9f;
				}
				else if (hitInfo.collider.CompareTag("Ground Grass"))
				{
					groundNormal = Vector3.up;
					GroundCheckDistance = 0.7f;
				}
				else
				{
					GroundCheckDistance = 0.5f;
					groundNormal = hitInfo.normal;
				}
				if (hitInfo.collider.CompareTag("GroundStairs"))
				{
					isSliding = true;
				}
				else
				{
					isSliding = false;
				}
				if (!isGrounded && jumpAudioEvent != null)
				{
					landAudioEvent.Invoke();
				}
				isGrounded = true;
				animator.applyRootMotion = true;
				GroundTag = hitInfo.collider.tag;
			}
			else if (!CantFall)
			{
				isGrounded = false;
				groundNormal = Vector3.up;
				animator.applyRootMotion = false;
			}
		}

		protected virtual void HandleAirborneMovement()
		{
			if (!CantFall)
			{
				Vector3 force = Physics.gravity * GravityMultiplier - Physics.gravity;
				if (stationaryJump)
				{
					Vector3 force2 = new Vector3(moveInput.x * 20f, 0f, moveInput.z * 20f);
					rigidbody.AddRelativeForce(force2);
					rigidbody.AddForce(force);
				}
				else
				{
					rigidbody.AddForce(force);
				}
				GroundCheckDistance = ((rigidbody.velocity.y < 0f) ? OrigGroundCheckDistance : 0.01f);
			}
		}

		protected void HandleGroundedMovement(bool crouch, bool jump)
		{
			if (!CantFall && jump && !crouch && animator.GetCurrentAnimatorStateInfo(0).IsName("Grounded"))
			{
				Vector3 vector = new Vector3(rigidbody.velocity.x, 0f, rigidbody.velocity.z);
				if (vector.magnitude < 1f && vector.magnitude > -1f && !isSliding)
				{
					stationaryJump = true;
				}
				else
				{
					stationaryJump = false;
				}
				rigidbody.velocity = new Vector3(rigidbody.velocity.x, JumpPower.y, rigidbody.velocity.z);
				takeOff = rigidbody.velocity;
				if (isSliding)
				{
					rigidbody.velocity = new Vector3(rigidbody.velocity.x * JumpPower.x, JumpPower.y, Mathf.Clamp(rigidbody.velocity.y, -3f, 3f) * JumpPower.z);
				}
				isGrounded = false;
				animator.applyRootMotion = false;
				GroundCheckDistance = 0.01f;
				if (jumpAudioEvent != null)
				{
					jumpAudioEvent.Invoke();
				}
			}
		}

		protected void ScaleCapsuleForCrouching(bool crouch)
		{
			if (isGrounded & crouch)
			{
				if (!isCrouching)
				{
					capsuleCollider.height = 0.4f;
					capsuleCollider.center = (capsuleCollider.center / 2f).SetY(0.2f);
					isCrouching = true;
				}
			}
			else if (Physics.SphereCast(new Ray(rigidbody.position + Vector3.up * capsuleCollider.radius * 0.5f, Vector3.up), maxDistance: capsuleHeight - capsuleCollider.radius * 0.5f, radius: capsuleCollider.radius * 0.5f, layerMask: CrouchingLayers))
			{
				isCrouching = true;
			}
			else
			{
				capsuleCollider.height = capsuleHeight;
				capsuleCollider.center = capsuleCenter;
				isCrouching = false;
			}
		}

		protected void PreventStandingInLowHeadroom()
		{
			if (!isCrouching && Physics.SphereCast(new Ray(rigidbody.position + Vector3.up * capsuleCollider.radius * 0.5f, Vector3.up), maxDistance: capsuleHeight - capsuleCollider.radius * 0.5f, radius: capsuleCollider.radius * 0.5f, layerMask: CrouchingLayers))
			{
				isCrouching = true;
			}
		}
	}
}
