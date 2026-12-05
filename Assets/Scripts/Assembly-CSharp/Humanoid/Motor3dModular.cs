using UnityEngine;

namespace Humanoid
{
	public class Motor3dModular : Motor2dModular
	{
		public enum RotationMode
		{
			CameraForward = 0,
			TurnInput = 1
		}

		[Header("3d Movement")]
		public float blendSpeed = 10f;

		public float moveSpeed = 1.5f;

		public Transform AimTarget;

		public RotationMode RotationModeCurrent;

		public float RotationInput;

		public float RotationSpeed = 0.2f;

		private int Control3dBool;

		[ReadOnly]
		[SerializeField]
		private bool control3d;

		public float factor = 1f;

		public bool Control3d
		{
			get
			{
				return control3d;
			}
			set
			{
				animator.SetBool(Control3dBool, value);
				control3d = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Control3dBool = Animator.StringToHash("Control 3d");
		}

		protected override void Start()
		{
			base.Start();
		}

		public void Move3d(Vector3 moveInput, bool crouch, bool jump)
		{
			base.moveInput = moveInput;
			ForwardAmount = base.moveInput.z;
			CheckGroundStatus();
			if (isGrounded)
			{
				HandleGroundedMovement(crouch, jump);
			}
			else
			{
				HandleAirborneMovement();
			}
			ScaleCapsuleForCrouching(crouch);
			PreventStandingInLowHeadroom();
			rigidbodyVelocity = rigidbody.velocity;
			moveBlend = Vector3.Lerp(moveBlend, moveInput, Time.deltaTime * blendSpeed);
			animator.SetFloat(turnFloat, moveBlend.x);
			animator.SetFloat(forwardFloat, moveBlend.z);
			animator.SetBool(crouchBool, isCrouching);
			animator.SetBool(groundedBool, isGrounded);
			if (!isGrounded)
			{
				animator.SetFloat(jumpBool, rigidbody.velocity.y);
			}
			float value = (float)((Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime + runCycleLegOffset, 1f) < 0.5f) ? 1 : (-1)) * moveInput.z;
			if (isGrounded)
			{
				animator.SetFloat("JumpLeg", value);
			}
			if (isGrounded)
			{
				animator.speed = m_AnimSpeedMultiplier;
			}
			else
			{
				animator.speed = 1f;
			}
		}

		public override void OnAnimatorMove()
		{
			if (!isGrounded || !(Time.deltaTime > 0f))
			{
				return;
			}
			if (!Control3d)
			{
				velocity = animator.deltaPosition * MoveSpeedMultiplier / Time.deltaTime;
			}
			else
			{
				velocity = Vector3.Lerp(velocity, transform.rotation * Vector3.ClampMagnitude(moveInput, 1f) * moveSpeed, Time.deltaTime * blendSpeed);
				if (RotationModeCurrent == RotationMode.CameraForward)
				{
					Vector3 forward = AimTarget.position - transform.position;
					forward.y = 0f;
					rigidbody.MoveRotation(Quaternion.LookRotation(forward));
				}
				else
				{
					transform.Rotate(0f, RotationInput * (RotationSpeed * 1000f * Time.deltaTime), 0f);
				}
			}
			if (isSliding && ForwardAmount == 0f)
			{
				rigidbody.isKinematic = true;
			}
			else
			{
				rigidbody.isKinematic = false;
				velocity.y = rigidbody.velocity.y;
			}
			rigidbody.velocity = velocity;
		}

		protected override void HandleAirborneMovement()
		{
			Vector3 force = Physics.gravity * GravityMultiplier - Physics.gravity;
			rigidbody.AddForce(force);
			Vector3 vector;
			if (rigidbody.velocity.magnitude < 1.5f)
			{
				vector = moveInput * 2f;
				factor = 8f;
			}
			else
			{
				vector = moveInput;
				factor = 1f;
			}
			velocity = Vector3.Lerp(velocity, transform.rotation * Vector3.ClampMagnitude(vector, 1f) * moveSpeed, Time.deltaTime * blendSpeed);
			rigidbody.AddForce(velocity * factor);
			GroundCheckDistance = ((rigidbody.velocity.y < 0f) ? OrigGroundCheckDistance : 0.1f);
		}
	}
}
