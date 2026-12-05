using System;
using System.Collections.Generic;
using JetFistGames.RetroTVFX;
using MEC;
using MonsterLove.StateMachine;
using NodeCanvas.Framework;
using Rewired;
using UnityEngine;
using UnityStandardAssets.ImageEffects;
using UnityStandardAssets.Utility;

public class PlayerManagerOld : MonoBehaviour
{
	public enum CameraModes
	{
		Dolly = 0,
		Fixed = 1,
		Look = 2,
		FPS = 3,
		Override = 4
	}

	public enum States
	{
		Gameplay = 0,
		CantMove = 1,
		Inspected = 2,
		PhotographyMode = 3,
		PhotoMenu = 4,
		Menu = 5
	}

	[Header("Camera Rig")]
	[SerializeField]
	private Vector3 ThirdOffset = new Vector3(0f, 0f, -1f);

	[SerializeField]
	private Vector3 FirstOffset = new Vector3(0f, 0.3f, 0.1f);

	public Vector3 AimOffset = new Vector3(0.4f, 0f, -0.5f);

	public float TurnSpeed = 5f;

	[Range(0f, 10f)]
	public float TurnSmoothing = 0.1f;

	[SerializeField]
	private float TiltMax = 75f;

	[SerializeField]
	private float TiltMin = 45f;

	[SerializeField]
	private bool drawLineToPivot;

	[SerializeField]
	private Transform rig;

	[SerializeField]
	private Transform Pivot;

	[SerializeField]
	private Transform orbiter;

	public Transform PivotLockTarget;

	private OrbiterDontClip orbiterDontClip;

	private Vector3 pivotEulers;

	private float pivotTiltAngle;

	private float rigTurnAngle;

	private Quaternion pivotTargetRot;

	public CameraModes cameraMode;

	public CameraModes gameplayCameraMode;

	public static Transform FixedCamPtGameplay;

	public static Transform DollyCamPt;

	public static float CamFovGameplay = 60f;

	public static Transform CamLookAtPt;

	public Transform camLookAtPt;

	[Header("State")]
	public States AwakeState;

	public StateMachine<States> Fsm;

	[Header("Input")]
	[SerializeField]
	private bool canMove;

	[SerializeField]
	private bool canLook;

	private float LookHorizontal;

	private float LookVertical;

	private bool isWalking;

	private bool Crouch;

	private bool jump;

	private Player rewireInput;

	[Header("Movement")]
	[SerializeField]
	private float WalkSpeed;

	[SerializeField]
	private float RunSpeed;

	[SerializeField]
	[Range(0f, 1f)]
	private float RunstepLenghten;

	[SerializeField]
	private float JumpSpeed;

	[SerializeField]
	private float StickToGroundForce;

	[SerializeField]
	private float GravityMultiplier;

	[SerializeField]
	private bool UseHeadBob;

	[SerializeField]
	private CurveControlledBob HeadBob = new CurveControlledBob();

	[SerializeField]
	private LerpControlledBob JumpBob = new LerpControlledBob();

	[SerializeField]
	private float StepInterval;

	[Header("Camera Rotation")]
	public float XSensitivity = 2f;

	public float YSensitivity = 2f;

	public bool clampCameraVerticalRotation = true;

	public float LookMinimumX = -90f;

	public float LookMaximumX = 90f;

	public bool smoothCamera;

	public float smoothCameraTime = 5f;

	[HideInInspector]
	public Quaternion transformTargetRot;

	private Quaternion cameraTargetRot;

	[SerializeField]
	private float fovDefault = 60f;

	[Header("Inspect")]
	public float Fov = 0.2f;

	public float Range = 2f;

	public bool TestMe;

	[ReadOnly]
	public Transform Eyes;

	[ReadOnly]
	public LayerMask InspectLayers;

	[ReadOnly]
	[SerializeField]
	private List<Collider> inRange;

	[ReadOnly]
	[SerializeField]
	private List<Collider> canSee;

	[ReadOnly]
	[SerializeField]
	private Transform closestScenario;

	private DialogueInspectable inspectableDialogue;

	[Header("Audio")]
	[SerializeField]
	private AudioClip[] FootstepSounds;

	[SerializeField]
	private AudioClip JumpSound;

	[SerializeField]
	private AudioClip LandSound;

	[Header("Photography Mode")]
	[SerializeField]
	private GameObject photographyUiOverlay;

	[SerializeField]
	private GameObject flashToggleUi;

	[SerializeField]
	private GameObject photoShutterUi;

	[SerializeField]
	private GameObject photoFlashLight;

	[SerializeField]
	private AudioSource photoShutterAudio;

	[SerializeField]
	private float zoomSpeed = 1f;

	[SerializeField]
	private Vector2 zoomRange = new Vector2(10f, 80f);

	[SerializeField]
	private Transform focusPt;

	private float focusPercentage;

	[SerializeField]
	private float focusSens = 0.2f;

	[SerializeField]
	private DepthOfFieldDeprecated depthOfFieldDeprecated;

	[SerializeField]
	private DepthOfField depthOfField;

	[SerializeField]
	private GameObject vhsEffect;

	[SerializeField]
	private CRTEffect crtEffect;

	[Header("Menu")]
	[SerializeField]
	private GameObject Menu;

	[SerializeField]
	private GameObject PhotoMenu;

	private new Transform transform;

	private CharacterController characterController;

	private Camera camera;

	private Transform cameraTransform;

	private AudioSource audioSource;

	private float currentWalkSpeed;

	private Vector2 moveInput;

	private Vector3 moveDir = Vector3.zero;

	private CollisionFlags collisionFlags;

	private bool previouslyGrounded;

	private Vector3 originalCameraPosition;

	private float stepCycle;

	private float nextStep;

	private bool isJumping;

	private Vector3 cameraOrigin;

	private Quaternion cameraRotCached;

	private bool waitForChoice;

	private int index;

	private bool photoBusy;

	private void Awake()
	{
		Fsm = StateMachine<States>.Initialize(this);
	}

	private void Start()
	{
		transform = base.transform;
		cameraTransform = Camera.main.transform;
		characterController = GetComponent<CharacterController>();
		audioSource = GetComponent<AudioSource>();
		camera = Camera.main;
		originalCameraPosition = camera.transform.localPosition;
		rewireInput = ReInput.players.GetPlayer(0);
		HeadBob.Setup(camera, StepInterval);
		stepCycle = 0f;
		nextStep = stepCycle / 2f;
		isJumping = false;
		transformTargetRot = transform.localRotation;
		cameraTargetRot = camera.transform.localRotation;
		cameraOrigin = cameraTransform.localPosition;
		cameraRotCached = cameraTransform.localRotation;
		InspectLayers = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Door"));
		ChangeState(AwakeState);
	}

	private void Update()
	{
		inputUpdate();
		RotationUpdate(LookHorizontal, LookVertical);
		jumpUpdate();
	}

	private void FixedUpdate()
	{
		MovementGroundedUpdate();
		StepCycleUpdate();
		HeadbobUpdate();
	}

	private void inputUpdate()
	{
		if (canLook)
		{
			LookHorizontal = rewireInput.GetAxis("TurnHorizontal") * XSensitivity;
			LookVertical = rewireInput.GetAxis(InputNames.LookVertical) * YSensitivity;
		}
		else
		{
			LookHorizontal = 0f;
			LookVertical = 0f;
		}
		if (canMove)
		{
			moveInput = new Vector2(rewireInput.GetAxis("Strafe"), rewireInput.GetAxis("MoveForward"));
			moveInput.Normalize();
			isWalking = !rewireInput.GetButton("Run");
			if (!jump)
			{
				jump = rewireInput.GetButtonDown("Jump");
			}
		}
		else
		{
			moveInput = Vector2.zero;
		}
	}

	private void RotationUpdate(float yRot, float xRot)
	{
		if (canLook)
		{
			transformTargetRot *= Quaternion.Euler(0f, yRot, 0f);
			cameraTargetRot *= Quaternion.Euler(0f - xRot, 0f, 0f);
			if (clampCameraVerticalRotation)
			{
				cameraTargetRot.x /= cameraTargetRot.w;
				cameraTargetRot.y /= cameraTargetRot.w;
				cameraTargetRot.z /= cameraTargetRot.w;
				cameraTargetRot.w = 1f;
				float value = 114.59156f * Mathf.Atan(cameraTargetRot.x);
				value = Mathf.Clamp(value, LookMinimumX, LookMaximumX);
				cameraTargetRot.x = Mathf.Tan((float)Math.PI / 360f * value);
			}
			if (smoothCamera)
			{
				transform.localRotation = Quaternion.Slerp(transform.localRotation, transformTargetRot, smoothCameraTime * Time.deltaTime);
				cameraTransform.localRotation = Quaternion.Slerp(cameraTransform.localRotation, cameraTargetRot, smoothCameraTime * Time.deltaTime);
			}
			else
			{
				transform.localRotation = transformTargetRot;
				cameraTransform.localRotation = cameraTargetRot;
			}
		}
	}

	private void MovementGroundedUpdate()
	{
		Vector3 vector = transform.forward * moveInput.y + transform.right * moveInput.x;
		Physics.SphereCast(transform.position, characterController.radius, Vector3.down, out var hitInfo, characterController.height / 2f, -1, QueryTriggerInteraction.Ignore);
		vector = Vector3.ProjectOnPlane(vector, hitInfo.normal).normalized;
		currentWalkSpeed = (isWalking ? WalkSpeed : RunSpeed);
		moveDir.x = vector.x * currentWalkSpeed;
		moveDir.z = vector.z * currentWalkSpeed;
		if (characterController.isGrounded)
		{
			moveDir.y = 0f - StickToGroundForce;
			if (jump)
			{
				moveDir.y = JumpSpeed;
				audioSource.clip = JumpSound;
				audioSource.Play();
				jump = false;
				isJumping = true;
			}
		}
		else
		{
			moveDir += Physics.gravity * GravityMultiplier * Time.fixedDeltaTime;
		}
		collisionFlags = characterController.Move(moveDir * Time.fixedDeltaTime);
	}

	private void StepCycleUpdate()
	{
		if (characterController.velocity.sqrMagnitude > 0f && (moveInput.x != 0f || moveInput.y != 0f))
		{
			stepCycle += (characterController.velocity.magnitude + currentWalkSpeed * (isWalking ? 1f : RunstepLenghten)) * Time.fixedDeltaTime;
		}
		if (stepCycle > nextStep)
		{
			nextStep = stepCycle + StepInterval;
			if (characterController.isGrounded)
			{
				int num = UnityEngine.Random.Range(1, FootstepSounds.Length);
				audioSource.clip = FootstepSounds[num];
				audioSource.PlayOneShot(audioSource.clip);
				FootstepSounds[num] = FootstepSounds[0];
				FootstepSounds[0] = audioSource.clip;
			}
		}
	}

	private void HeadbobUpdate()
	{
		if (canMove && UseHeadBob)
		{
			Vector3 localPosition;
			if (characterController.velocity.magnitude > 0f && characterController.isGrounded)
			{
				camera.transform.localPosition = HeadBob.DoHeadBob(characterController.velocity.magnitude + currentWalkSpeed * (isWalking ? 1f : RunstepLenghten));
				localPosition = camera.transform.localPosition;
				localPosition.y = camera.transform.localPosition.y - JumpBob.Offset();
			}
			else
			{
				localPosition = camera.transform.localPosition;
				localPosition.y = originalCameraPosition.y - JumpBob.Offset();
			}
			camera.transform.localPosition = localPosition;
		}
	}

	private void jumpUpdate()
	{
		if (!previouslyGrounded && characterController.isGrounded)
		{
			StartCoroutine(JumpBob.DoBobCycle());
			audioSource.clip = LandSound;
			audioSource.Play();
			nextStep = stepCycle + 0.5f;
			moveDir.y = 0f;
			isJumping = false;
		}
		if (!characterController.isGrounded && !isJumping && previouslyGrounded)
		{
			moveDir.y = 0f;
		}
		previouslyGrounded = characterController.isGrounded;
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (collisionFlags != CollisionFlags.Below && !(attachedRigidbody == null) && !attachedRigidbody.isKinematic)
		{
			attachedRigidbody.AddForceAtPosition(characterController.velocity * 0.1f, hit.point, ForceMode.Impulse);
		}
	}

	public void ChangeState(States newState)
	{
		Fsm.ChangeState(newState);
	}

	public void ControllerMapState(string newMap)
	{
		rewireInput.controllers.maps.SetMapsEnabled(state: false, "Default");
		rewireInput.controllers.maps.SetMapsEnabled(state: false, "Photography");
		rewireInput.controllers.maps.SetMapsEnabled(state: false, "Menu");
		rewireInput.controllers.maps.SetMapsEnabled(state: true, newMap);
	}

	public void PhotographyModePressed(InputActionEventData data)
	{
		ChangeState(States.PhotographyMode);
	}

	public void GameplayModePressed(InputActionEventData data)
	{
		ChangeState(States.Gameplay);
	}

	public void MenuPressed(InputActionEventData data)
	{
		ChangeState(States.Menu);
	}

	public void PhotoMenuPressed(InputActionEventData data)
	{
		ChangeState(States.PhotoMenu);
	}

	private void Gameplay_Enter()
	{
		canMove = true;
		canLook = true;
		Time.timeScale = 1f;
		CameraReturnToPlayer();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		ControllerMapState("Default");
		rewireInput.AddInputEventDelegate(InspectPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
		rewireInput.AddInputEventDelegate(PhotographyModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotographyMode");
		rewireInput.AddInputEventDelegate(MenuPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.AddInputEventDelegate(PhotoMenuPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotoMenu");
	}

	private void Gameplay_Exit()
	{
		cameraRotCached = cameraTransform.rotation;
		rewireInput.RemoveInputEventDelegate(InspectPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
		rewireInput.RemoveInputEventDelegate(PhotographyModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotographyMode");
		rewireInput.RemoveInputEventDelegate(MenuPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(PhotoMenuPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotoMenu");
	}

	public void CameraReturnToPlayer()
	{
		cameraTransform.parent = transform;
		cameraTransform.localPosition = cameraOrigin;
		cameraTransform.localRotation = Quaternion.identity;
		camera.fieldOfView = fovDefault;
		RotationUpdate(0f, 0f);
	}

	public void InspectPressed(InputActionEventData data)
	{
		Transform transform = ReturnClosestScenario();
		if (!(transform == null))
		{
			switch (transform.tag)
			{
			case "Dialogue":
				inspectableDialogue = transform.GetComponent<DialogueInspectable>();
				ChangeState(States.Inspected);
				break;
			case "InspectableEvent":
				transform.GetComponent<IInspect>().Inspect();
				break;
			}
		}
	}

	public Transform ReturnClosestScenario()
	{
		inRange.Clear();
		canSee.Clear();
		closestScenario = null;
		Vector2 vector = new Vector2(Eyes.position.x, Eyes.position.z);
		Vector2 rhs = new Vector2(Eyes.forward.x, Eyes.forward.z);
		Collider[] array = Physics.OverlapSphere(Eyes.position, Range, InspectLayers);
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].CompareTag("Dialogue") && !array[i].CompareTag("InspectableEvent"))
			{
				continue;
			}
			float num = Vector2.Dot(new Vector2(array[i].bounds.center.x, array[i].bounds.center.z) - vector, rhs);
			if (!(Eyes.position.DistCheap(array[i].bounds.center) > array[i].GetComponent<IInspect>().MaxDistance))
			{
				float num2 = transform.position.DistCheap2d(array[i].bounds.center);
				float fov = Fov;
				fov = ((num2 < 0.25f) ? 0.1f : ((num2 < 0.5f) ? 0.2f : ((!(num2 < 1f)) ? 0.6f : 0.4f)));
				if (num > fov)
				{
					inRange.Add(array[i]);
				}
			}
		}
		for (int j = 0; j < inRange.Count; j++)
		{
			if (TestMe)
			{
				Debug.DrawLine(Eyes.position, inRange[j].bounds.center, Color.yellow);
			}
			if (Physics.Linecast(Eyes.position, inRange[j].bounds.center, out var hitInfo, InspectLayers))
			{
				if (TestMe)
				{
					Debug.Log(hitInfo.collider.name);
				}
				if (hitInfo.collider == inRange[j])
				{
					canSee.Add(inRange[j]);
				}
			}
		}
		if (canSee.Count > 0)
		{
			float num3 = 100f;
			for (int k = 0; k < canSee.Count; k++)
			{
				float num4 = Vector3.Distance(transform.position, canSee[k].bounds.center);
				if (num4 < num3)
				{
					closestScenario = canSee[k].transform;
					num3 = num4;
				}
			}
		}
		return closestScenario;
	}

	private void Inspected_Enter()
	{
		canMove = false;
		canLook = false;
		ControllerMapState("Menu");
		rewireInput.AddInputEventDelegate(nextLine, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
		index = 0;
		Time.timeScale = (inspectableDialogue.TimeFreeze ? 0f : 1f);
		if (inspectableDialogue.CameraPt != null)
		{
			cameraTransform.SetParent(null);
			cameraTransform.SetPositionAndRotation(inspectableDialogue.CameraPt.position, inspectableDialogue.CameraPt.rotation);
			Camera.main.fieldOfView = inspectableDialogue.FieldOfView;
		}
		inspectableDialogue.StartEvent.Invoke();
		if (Message.SubtitleToggleEvent != null)
		{
			Message.SubtitleToggleEvent(obj: true);
		}
		writeDialogue(0);
	}

	private void Inspected_Exit()
	{
		Message.SubtitleUiEvent(string.Empty);
		if (Message.SubtitleToggleEvent != null)
		{
			Message.SubtitleToggleEvent(obj: false);
		}
		waitForChoice = false;
		Message.ChoiceMadeEvent = (Action<int>)Delegate.Remove(Message.ChoiceMadeEvent, new Action<int>(choiceMade));
		rewireInput.RemoveInputEventDelegate(nextLine, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
	}

	private void nextLine(InputActionEventData data)
	{
		if (waitForChoice)
		{
			return;
		}
		if (Typewriter.isBusy)
		{
			Message.StopTypingDisplayFullEvent(inspectableDialogue.Character, inspectableDialogue.Subtitles[index]);
			return;
		}
		index++;
		if (index >= inspectableDialogue.Subtitles.Count)
		{
			inspectableDialogue.EndEvent.Invoke();
		}
		else
		{
			writeDialogue(index);
		}
	}

	private void choiceMade(int choice)
	{
		switch (choice)
		{
		case 0:
			inspectableDialogue.Choice.Choice0Event.Invoke();
			break;
		case 1:
			inspectableDialogue.Choice.Choice1Event.Invoke();
			break;
		}
	}

	private void writeDialogue(int index)
	{
		if (Message.SubtitleNameUiEvent != null)
		{
			Message.SubtitleNameUiEvent(inspectableDialogue.Character, inspectableDialogue.Subtitles[index]);
		}
		if (inspectableDialogue.Choice.MakeChoice && Message.ChoiceUiEvent != null)
		{
			waitForChoice = true;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			Message.ChoiceUiEvent(inspectableDialogue.Choice.Choice0, inspectableDialogue.Choice.Choice1);
			Message.ChoiceMadeEvent = (Action<int>)Delegate.Combine(Message.ChoiceMadeEvent, new Action<int>(choiceMade));
		}
	}

	private void CantMove_Enter()
	{
		canMove = false;
		canLook = false;
		ControllerMapState("Menu");
	}

	private void PhotographyMode_Enter()
	{
		canMove = false;
		canLook = true;
		LookMinimumX = -90f;
		LookMaximumX = 90f;
		focusPercentage = 0f;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		camera.fieldOfView = 30f;
		depthOfField.enabled = true;
		depthOfFieldDeprecated.enabled = true;
		vhsEffect.SetActive(value: false);
		crtEffect.VideoMode = VideoType.Composite;
		photographyUiOverlay.SetActive(value: true);
		ControllerMapState("Photography");
		photographyInputToggle(toggle: true);
	}

	private void PhotographyMode_Exit()
	{
		depthOfField.enabled = false;
		depthOfFieldDeprecated.enabled = false;
		vhsEffect.SetActive(value: true);
		crtEffect.VideoMode = VideoType.Component;
		photographyUiOverlay.SetActive(value: false);
		photoShutterUi.SetActive(value: false);
		photoFlashLight.SetActive(value: false);
		photographyInputToggle(toggle: false);
	}

	private void photographyInputToggle(bool toggle)
	{
		if (toggle)
		{
			rewireInput.AddInputEventDelegate(TakePhoto, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
			rewireInput.AddInputEventDelegate(FlashToggle, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotographyFlashToggle");
			rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotographyMode");
			rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		}
		else
		{
			rewireInput.RemoveInputEventDelegate(TakePhoto, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
			rewireInput.RemoveInputEventDelegate(FlashToggle, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotographyFlashToggle");
			rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotographyMode");
			rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		}
	}

	private void PhotographyMode_Update()
	{
		if (rewireInput.GetButton("PhotographyZoomIn"))
		{
			camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, zoomRange.x, zoomSpeed * Time.deltaTime);
		}
		else if (rewireInput.GetButton("PhotographyZoomOut"))
		{
			camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, zoomRange.y, zoomSpeed * Time.deltaTime);
		}
		focusPercentage += rewireInput.GetAxis("PhotographyFocus") * focusSens * Time.deltaTime;
		focusPercentage = Mathf.Clamp01(focusPercentage);
		focusPt.localPosition = Vector3.Lerp(Vector3.forward * 0.5f, Vector3.forward * 15f, focusPercentage);
	}

	public void TakePhoto(InputActionEventData data)
	{
		Timing.RunCoroutine(takePhoto(), Segment.RealtimeUpdate);
	}

	public void FlashToggle(InputActionEventData data)
	{
		flashToggleUi.SetActive(!flashToggleUi.activeSelf);
	}

	private IEnumerator<float> takePhoto()
	{
		photographyInputToggle(toggle: false);
		if (flashToggleUi.activeSelf)
		{
			photoFlashLight.SetActive(value: true);
		}
		photoShutterAudio.Play();
		yield return Timing.WaitForSeconds(0.2f);
		photoShutterUi.SetActive(value: true);
		yield return Timing.WaitForSeconds(0.2f);
		GetComponent<PhotoCollectionManager>().PhotoCollectionCheck(focusPt);
		photographyUiOverlay.SetActive(value: false);
		photoShutterUi.SetActive(value: false);
		Time.timeScale = 0f;
		canLook = false;
		yield return Timing.WaitForSeconds(2f);
		photographyUiOverlay.SetActive(value: true);
		photoFlashLight.SetActive(value: false);
		photographyInputToggle(toggle: true);
		Time.timeScale = 1f;
		canLook = true;
	}

	private void Menu_Enter()
	{
		canMove = false;
		canLook = false;
		Time.timeScale = 0f;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		ControllerMapState("Menu");
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		Menu.GetComponent<GraphOwner>().SendEvent("MenuOn");
	}

	private void Menu_Exit()
	{
		Menu.GetComponent<GraphOwner>().SendEvent("MenuOff");
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
	}

	private void PhotoMenu_Enter()
	{
		canMove = false;
		canLook = false;
		Time.timeScale = 0f;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		ControllerMapState("Menu");
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotoMenu");
		PhotoMenu.GetComponent<GraphOwner>().SendEvent("MenuOn");
	}

	private void PhotoMenu_Exit()
	{
		PhotoMenu.GetComponent<GraphOwner>().SendEvent("MenuOff");
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "PhotoMenu");
	}
}
