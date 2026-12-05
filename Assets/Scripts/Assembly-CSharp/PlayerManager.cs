using System;
using System.Collections.Generic;
using DG.Tweening;
using Humanoid;
using MEC;
using MonsterLove.StateMachine;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
	public enum StateType
	{
		Gameplay = 0,
		Inspected = 1,
		CantMove = 2,
		CantMoveLook = 3,
		InventoryMenu = 4,
		Menu = 5
	}

	public enum InputModeGameplay
	{
		Analog = 0,
		Tank = 1
	}

	public enum CameraMode
	{
		Orbital = 0,
		FirstPerson = 1,
		Cinematic = 2,
		Fixed = 3,
		Look = 4,
		Override = 5
	}

	[Serializable]
	private class ItemSlot
	{
		public Image icon;

		public Text amountText;

		public Text equippedText;

		public Image isSelectedSprite;

		public Item itemStoredHere;

		public Button button;
	}

	[Serializable]
	public class CharacterModel
	{
		public CharacterName Name;

		public GameObject GameObject;

		public Avatar Avatar;

		public Renderer[] Renderers;

		public Material[] MatsFirst;

		public Material[] MatsThird;

		public Material[] MatsTransparent;

		public Dictionary<BoneName, Transform> Armature = new Dictionary<BoneName, Transform>();

		[HideInInspector]
		public Transform MirrorModel;

		public Dictionary<Transform, Transform> CloneBones = new Dictionary<Transform, Transform>();

		public void Start()
		{
			string[] names = Enum.GetNames(typeof(BoneName));
			Transform[] children = GameObject.GetComponentsInChildren<Transform>(includeInactive: true);
			int j;
			for (j = 0; j < children.Length; j++)
			{
				if (!string.IsNullOrEmpty(Array.Find(names, (string x) => x == children[j].name)))
				{
					Armature.Add((BoneName)Enum.Parse(typeof(BoneName), children[j].name), children[j]);
				}
			}
			MirrorModel = UnityEngine.Object.Instantiate(GameObject, InstanceParent.i.Transform).transform;
			MirrorModel.name = Name.ToString() + " - Mirror Clone";
			Transform[] componentsInChildren = MirrorModel.GetComponentsInChildren<Transform>();
			foreach (Transform k in componentsInChildren)
			{
				Transform transform = Array.Find(children, (Transform x) => k.name == x.name);
				if (!(transform == null))
				{
					CloneBones.Add(k, transform);
				}
			}
			MirrorModel.gameObject.SetActive(value: false);
		}
	}

	private enum MatType
	{
		ThirdPerson = 0,
		FirstPerson = 1,
		Transparent = 2
	}

	[Header("States")]
	public StateType AwakeState;

	public StateMachine<StateType> Fsm;

	public GameObject PlayerModel;

	[Header("Move Controller")]
	[SerializeField]
	private float SpeedFactor = 1f;

	[ReadOnly]
	public bool CanJump;

	public bool CantMoveStateStart;

	public Transform HeadBone;

	private Motor3dModular motor;

	private new Transform transform;

	private Animator animator;

	private Rigidbody rigidbody;

	[ReadOnly]
	public bool isAiming;

	[Header("Input")]
	[SerializeField]
	[ReadOnly]
	private InputModeGameplay inputModeCurrent;

	private float turnSpeedCurrent = 0.5f;

	[SerializeField]
	private bool canMove;

	[SerializeField]
	private bool canLook;

	private Player rewireInput;

	private float MoveHorizontal;

	private float MoveVertical;

	private float LookHorizontal;

	private float LookVertical;

	private bool Run;

	private bool Crouch;

	private bool Jump;

	private bool RightPeek;

	private bool LeftPeek;

	public bool useRumble;

	private Vector3 camForwardDirCache;

	private Vector3 camRightDirCache;

	private float moveHorizontalLastFrame;

	private float moveVerticalLastFrame;

	private float analogMoveDeadzone = 0.1f;

	[Header("Camera Rig")]
	public CameraMode defaultGameplayCameraMode;

	[SerializeField]
	private Vector3 ThirdOffset = new Vector3(0f, 0f, -1f);

	[SerializeField]
	private Vector3 FirstOffset = new Vector3(0f, 0.3f, 0.1f);

	public Vector3 AimOffset = new Vector3(0.4f, 0f, -0.5f);

	public Vector3 LeftPeekThirdOffset = new Vector3(-0.6f, 0f, -0.5f);

	public Vector3 RightPeekThirdOffset = new Vector3(0.6f, 0f, -0.5f);

	public Vector3 LeftPeekFirstOffset = new Vector3(-0.6f, 0.2f, 0.1f);

	public Vector3 RightPeekFirstOffset = new Vector3(0.6f, 0.2f, 0.1f);

	public float RigTurnSpeed = 1.5f;

	[Range(0f, 10f)]
	public float TurnSmoothing = 0.1f;

	[SerializeField]
	private float TiltMax = 75f;

	[SerializeField]
	private float TiltMin = 45f;

	[SerializeField]
	private bool drawLineToPivot;

	public static Transform FixedCamPtGameplay;

	public static Transform DollyCamPt;

	public static float CamFovGameplay = 60f;

	public static Transform CamLookAtPt;

	public Transform camLookAtPt;

	[SerializeField]
	private Transform rig;

	[SerializeField]
	private Transform Pivot;

	[SerializeField]
	private Transform orbiter;

	public Transform PivotLockTarget;

	private OrbiterDontClip orbiterDontClip;

	private Transform cameraTransform;

	private Vector3 pivotEulers;

	private float pivotTiltAngle;

	private float rigTurnAngle;

	private Quaternion transformTargetRot;

	private Quaternion pivotTargetRot;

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

	[Header("Characters Models and Mat")]
	public List<CharacterModel> CharacterModels;

	[HideInInspector]
	public Renderer[] renderers;

	[HideInInspector]
	public Material[] MatsThird;

	[HideInInspector]
	public Material[] MatsFirst;

	[HideInInspector]
	public Material[] MatsTransparent;

	[SerializeField]
	private Renderer[] renderersExtra;

	[SerializeField]
	private Material[] matsThirdExtra;

	[SerializeField]
	private Material[] matsFirstExtra;

	[SerializeField]
	private Material[] matsTransparentExtra;

	[SerializeField]
	private Texture[] healthTextures;

	[Header("Health")]
	[SerializeField]
	[ReadOnly]
	private float health = 100f;

	[SerializeField]
	private ParticleSystem bloodParticles;

	[SerializeField]
	private Image BloodImageUi;

	[SerializeField]
	private Image RedImageUi;

	[SerializeField]
	private AudioSourceRandom damagedAudio;

	[SerializeField]
	private AudioSourceRandom splatterAudio;

	[SerializeField]
	private AudioSourceRandom healAudio;

	[SerializeField]
	private List<GameObject> DeathCutscenes;

	[Header("Inventory")]
	public List<Item> items = new List<Item>();

	[SerializeField]
	private List<ItemSlot> itemSlots = new List<ItemSlot>();

	[SerializeField]
	private GameObject InventoryCanvas;

	[SerializeField]
	private GameObject inventoryBlockInteractionsPanel;

	[SerializeField]
	private GameObject useItemButtons;

	[SerializeField]
	private GameObject bounceArrow;

	[SerializeField]
	private Text subtitleInventory;

	[SerializeField]
	private Text choice0Inventory;

	[SerializeField]
	private Text choice1Inventory;

	[SerializeField]
	private Image examImage;

	[SerializeField]
	private Text useButtonText;

	[SerializeField]
	private AudioSource slotHoverAudio;

	[SerializeField]
	private AudioSource itemSelectAudio;

	[SerializeField]
	private AudioSource itemEquipAudio;

	[SerializeField]
	private AudioSource itemUnequipAudio;

	[SerializeField]
	private AudioSource itemCombineAudio;

	[SerializeField]
	private AudioSource itemPickup;

	private int itemSelected = -1;

	private string inventoryCorotineTag = "inventoryCorotineTag";

	private Typewriter typewriter;

	[SerializeField]
	private GameObject slot0Button;

	[SerializeField]
	private GameObject itemsButton;

	[SerializeField]
	private GameObject useButton;

	[SerializeField]
	private GameObject documentButton;

	[Header("Documents")]
	public List<Document> DocumentsCollected;

	[SerializeField]
	private DocumentReader documentReader;

	[SerializeField]
	private GameObject documentPanel;

	[SerializeField]
	private Image documentIcon;

	private int documentIndex;

	[Header("Flashlight")]
	[SerializeField]
	private GameObject flashlightHand;

	[SerializeField]
	private GameObject flashlightHandBeam;

	[SerializeField]
	private Material flashlightMatOn;

	[SerializeField]
	private Material flashlightMatOff;

	[SerializeField]
	private GameObject flashlightPocket;

	[SerializeField]
	private AudioSource flashlightClickAudio;

	[Header("Menus")]
	[SerializeField]
	private MainMenu mainMenu;

	private bool flashlightToggle;

	private CameraMode cameraModeGameplay;

	[SerializeField]
	private float turnSpeed;

	private bool takingDamageBusy;

	private bool waitForChoice;

	private int index;

	private int choiceMadeInventory;

	private Action<int> waitingForChoice;

	private CoroutineHandle examineDialogueHandle;

	[Header("Demo Ending Stuff")]
	[SerializeField]
	private Camera psychedelicCamera;

	private Tween timeTween;

	private bool blockMenu;

	public bool FlashlightToggle
	{
		get
		{
			return flashlightToggle;
		}
		set
		{
			if (value)
			{
				animator.CrossFade("Flashlight", 0.4f, 1);
				flashlightHandBeam.SetActive(value: true);
				flashlightHand.GetComponent<Renderer>().material = flashlightMatOn;
			}
			else
			{
				animator.CrossFade("Arm None", 0.4f, 1);
				flashlightHandBeam.SetActive(value: false);
				flashlightHand.GetComponent<Renderer>().material = flashlightMatOff;
			}
			flashlightToggle = value;
		}
	}

	public CameraMode CameraModeGameplay
	{
		get
		{
			return cameraModeGameplay;
		}
		set
		{
			if (value == CameraMode.Override)
			{
				return;
			}
			HeadBone.localScale = Vector3.one;
			cameraTransform.DOKill();
			cameraTransform.SetParentZero(orbiterDontClip.CameraPosition);
			cameraModeGameplay = value;
			switch (value)
			{
			case CameraMode.Orbital:
				cameraTransform.SetParentZero(orbiterDontClip.CameraPosition);
				Camera.main.fieldOfView = 60f;
				Camera.main.fieldOfView = ES3.Load("FovOrbital", "Config", 60f);
				matTypeChange(MatType.ThirdPerson);
				if (inputModeCurrent == InputModeGameplay.Analog)
				{
					ControllerMapState("Default");
					motor.RotationModeCurrent = Motor3dModular.RotationMode.CameraForward;
					TurnSpeed = ES3.Load("TurnSpeedOrbitalAnalog", "Config", 0.5f);
				}
				else
				{
					ControllerMapState("TankMouse");
					RigTurnSpeed = ES3.Load("TurnSpeedOrbitalAnalog", "Config", 0.5f);
					TurnSpeed = ES3.Load("TurnSpeedOrbitalTank", "Config", 0.2f);
					motor.RotationModeCurrent = Motor3dModular.RotationMode.TurnInput;
				}
				break;
			case CameraMode.FirstPerson:
				motor.Control3d = true;
				orbiterDontClip.OrbitalCam = false;
				HeadBone.localScale = 0.01f * Vector3.one;
				cameraTransform.SetParentZero(orbiterDontClip.CameraPosition);
				Camera.main.fieldOfView = 85f;
				Camera.main.fieldOfView = ES3.Load("FovFirst", "Config", 85f);
				matTypeChange(MatType.FirstPerson);
				if (inputModeCurrent == InputModeGameplay.Analog)
				{
					ControllerMapState("Default");
					motor.RotationModeCurrent = Motor3dModular.RotationMode.CameraForward;
					TurnSpeed = ES3.Load("TurnSpeedFirstAnalog", "Config", 0.5f);
				}
				else
				{
					ControllerMapState("Tank");
					motor.RotationModeCurrent = Motor3dModular.RotationMode.CameraForward;
					TurnSpeed = ES3.Load("TurnSpeedFirstTank", "Config", 0.5f);
				}
				break;
			case CameraMode.Cinematic:
				cameraTransform.SetParentZero(DollyCamPt);
				matTypeChange(MatType.ThirdPerson);
				if (inputModeCurrent == InputModeGameplay.Analog)
				{
					ControllerMapState("Default");
					motor.RotationModeCurrent = Motor3dModular.RotationMode.CameraForward;
					TurnSpeed = ES3.Load("TurnSpeedCinematicAnalog", "Config", 0.5f);
					camForwardDirCache = Camera.main.transform.forward;
					camRightDirCache = Camera.main.transform.right;
				}
				else
				{
					ControllerMapState("Tank");
					motor.RotationModeCurrent = Motor3dModular.RotationMode.CameraForward;
					TurnSpeed = ES3.Load("TurnSpeedCinematicTank", "Config", 0.5f);
				}
				break;
			}
		}
	}

	public float TurnSpeed
	{
		get
		{
			return turnSpeed;
		}
		set
		{
			if (CameraModeGameplay == CameraMode.Orbital && inputModeCurrent == InputModeGameplay.Tank)
			{
				motor.RotationModeCurrent = Motor3dModular.RotationMode.TurnInput;
				motor.RotationSpeed = value;
			}
			else if (CameraModeGameplay == CameraMode.Cinematic && inputModeCurrent == InputModeGameplay.Tank)
			{
				if (Mathf.Abs(rigidbody.velocity.sqrMagnitude) > 0.1f && Run)
				{
					RigTurnSpeed = value * 6f;
				}
				else
				{
					RigTurnSpeed = value * 16f;
				}
			}
			else
			{
				motor.RotationModeCurrent = Motor3dModular.RotationMode.CameraForward;
				RigTurnSpeed = value;
			}
			turnSpeed = value;
		}
	}

	public float Health
	{
		get
		{
			return health;
		}
		set
		{
			if (!blockMenu)
			{
				Texture mainTexture = ((value >= 100f) ? healthTextures[0] : ((value >= 80f) ? healthTextures[1] : ((!(value >= 40f)) ? healthTextures[3] : healthTextures[2])));
				Material[] matsThird = MatsThird;
				for (int i = 0; i < matsThird.Length; i++)
				{
					matsThird[i].mainTexture = mainTexture;
				}
				matsThird = MatsFirst;
				for (int i = 0; i < matsThird.Length; i++)
				{
					matsThird[i].mainTexture = mainTexture;
				}
				matsThird = MatsTransparent;
				for (int i = 0; i < matsThird.Length; i++)
				{
					matsThird[i].mainTexture = mainTexture;
				}
			}
			health = value;
		}
	}

	private void OnEnable()
	{
		Message.PlayerChangeStateEvent = (Action<StateType>)Delegate.Combine(Message.PlayerChangeStateEvent, new Action<StateType>(ChangeState));
		Message.ItemPickupEvent = (Action<Item, GameObject>)Delegate.Combine(Message.ItemPickupEvent, new Action<Item, GameObject>(ItemPickup));
		Message.DamageEvent = (Action<TransformToFrom, Vector6, float, string>)Delegate.Combine(Message.DamageEvent, new Action<TransformToFrom, Vector6, float, string>(TakeDamage));
		if (FlashlightToggle && animator != null)
		{
			animator.Play("Flashlight", 1);
		}
	}

	private void OnDisable()
	{
		Message.PlayerChangeStateEvent = (Action<StateType>)Delegate.Remove(Message.PlayerChangeStateEvent, new Action<StateType>(ChangeState));
		Message.ItemPickupEvent = (Action<Item, GameObject>)Delegate.Remove(Message.ItemPickupEvent, new Action<Item, GameObject>(ItemPickup));
		Message.DamageEvent = (Action<TransformToFrom, Vector6, float, string>)Delegate.Remove(Message.DamageEvent, new Action<TransformToFrom, Vector6, float, string>(TakeDamage));
	}

	private void Awake()
	{
		transform = base.transform;
		motor = GetComponent<Motor3dModular>();
		animator = GetComponent<Animator>();
		rigidbody = GetComponent<Rigidbody>();
		typewriter = base.gameObject.AddComponent<Typewriter>();
		orbiterDontClip = rig.GetComponent<OrbiterDontClip>();
		CamLookAtPt = camLookAtPt;
		rewireInput = ReInput.players.GetPlayer(0);
		Fsm = StateMachine<StateType>.Initialize(this);
	}

	private void Start()
	{
		cameraTransform = Camera.main.transform;
		PlayerPrefs.GetInt("CameraState", 0);
		foreach (CharacterModel characterModel in CharacterModels)
		{
			characterModel.Start();
		}
		ChangeCharacterModel(CharacterName.Megan);
		Health = 100f;
		CameraModeGameplay = ES3.Load("CameraMode", "Config", CameraMode.Orbital);
		ChangeState(AwakeState);
	}

	public void ChangeStateDefault()
	{
	}

	private void Update()
	{
		inputUpdate();
		cameraUpdate();
	}

	private void FixedUpdate()
	{
		moveFixedUpdate();
	}

	private void LateUpdate()
	{
		cameraRigPositionLateUpdate();
		cameraRigRotateLateUpdate(LookHorizontal, LookVertical);
		orbiterDontClip.ManualUpdate();
	}

	private void inputUpdate()
	{
		if (canLook)
		{
			LookHorizontal = rewireInput.GetAxis(InputNames.LookHorizontal);
			LookVertical = rewireInput.GetAxis(InputNames.LookVertical);
			CamDollyGameplay.SnapBehindPlayer = rewireInput.GetButton("SearchView");
		}
		else
		{
			LookHorizontal = 0f;
			LookVertical = 0f;
		}
		if (canMove)
		{
			MoveHorizontal = rewireInput.GetAxis("Strafe");
			MoveVertical = rewireInput.GetAxis("MoveForward");
			motor.RotationInput = rewireInput.GetAxis("TurnHorizontal");
			Run = rewireInput.GetButton("Run");
		}
		else
		{
			MoveHorizontal = 0f;
			MoveVertical = 0f;
			Run = false;
		}
		if (CameraModeGameplay == CameraMode.Cinematic && inputModeCurrent == InputModeGameplay.Analog)
		{
			if ((Math.Abs(moveVerticalLastFrame) > analogMoveDeadzone && Math.Abs(MoveVertical) < analogMoveDeadzone) || (Math.Abs(moveVerticalLastFrame) < analogMoveDeadzone && Math.Abs(MoveVertical) > analogMoveDeadzone) || (Math.Abs(moveHorizontalLastFrame) > analogMoveDeadzone && Math.Abs(MoveHorizontal) < analogMoveDeadzone) || (Math.Abs(moveHorizontalLastFrame) < analogMoveDeadzone && Math.Abs(MoveHorizontal) > analogMoveDeadzone))
			{
				camForwardDirCache = Camera.main.transform.forward;
				camRightDirCache = Camera.main.transform.right;
			}
			moveHorizontalLastFrame = MoveHorizontal;
			moveVerticalLastFrame = MoveVertical;
		}
		else
		{
			camForwardDirCache = orbiter.forward;
			camRightDirCache = orbiter.right;
		}
		if (CameraModeGameplay == CameraMode.Orbital && !isAiming && !LeftPeek && !RightPeek && inputModeCurrent == InputModeGameplay.Analog)
		{
			motor.Control3d = false;
		}
		else if (CameraModeGameplay == CameraMode.Cinematic && inputModeCurrent == InputModeGameplay.Analog)
		{
			motor.Control3d = false;
		}
		else
		{
			motor.Control3d = true;
		}
	}

	private void moveFixedUpdate()
	{
		if (motor.Control3d)
		{
			Vector3 moveInput = new Vector3(MoveHorizontal, 0f, MoveVertical);
			if (!Run)
			{
				moveInput *= 0.5f;
			}
			if (Run && MoveVertical < 0f)
			{
				moveInput *= 0.5f;
			}
			else
			{
				moveInput *= 1f;
			}
			motor.moveInput = new Vector3(MoveHorizontal, 0f, MoveVertical);
			motor.Move3d(moveInput, Crouch, Jump);
			return;
		}
		Vector3 normalized = Vector3.Scale(camForwardDirCache, new Vector3(1f, 0f, 1f)).normalized;
		Vector3 move = MoveVertical * normalized + MoveHorizontal * camRightDirCache;
		if (Crouch)
		{
			move *= SpeedFactor * 1.5f;
		}
		if (!Run && !Crouch)
		{
			move *= SpeedFactor / 2f;
		}
		else
		{
			move *= SpeedFactor;
		}
		motor.moveInput = new Vector3(MoveHorizontal, 0f, MoveVertical);
		motor.Move2d(move, Crouch, Jump);
	}

	private void cameraUpdate()
	{
		if (!canLook)
		{
			return;
		}
		float num = 1f;
		switch (CameraModeGameplay)
		{
		case CameraMode.Orbital:
			orbiterDontClip.OrbitalCam = false;
			if (LeftPeek)
			{
				orbiterDontClip.desiredOffset = LeftPeekThirdOffset;
				num = 0.25f;
			}
			else if (RightPeek)
			{
				orbiterDontClip.desiredOffset = RightPeekThirdOffset;
				num = 0.25f;
			}
			else if (isAiming)
			{
				orbiterDontClip.desiredOffset = AimOffset;
				num = 0.25f;
			}
			else
			{
				orbiterDontClip.desiredOffset = ThirdOffset;
				orbiterDontClip.OrbitalCam = true;
				num = 0.5f;
			}
			break;
		case CameraMode.FirstPerson:
			if (LeftPeek)
			{
				orbiterDontClip.desiredOffset = LeftPeekFirstOffset;
			}
			else if (RightPeek)
			{
				orbiterDontClip.desiredOffset = RightPeekFirstOffset;
			}
			else
			{
				orbiterDontClip.desiredOffset = FirstOffset;
			}
			break;
		case CameraMode.Cinematic:
			Camera.main.fieldOfView = CamFovGameplay;
			break;
		case CameraMode.Fixed:
			Camera.main.fieldOfView = CamFovGameplay;
			cameraTransform.SetParentZero(FixedCamPtGameplay);
			break;
		}
		if (cameraModeGameplay == CameraMode.Orbital)
		{
			if (Pivot.position.DistCheap(cameraTransform.position) < num)
			{
				matTypeChange(MatType.Transparent);
			}
			else
			{
				matTypeChange(MatType.ThirdPerson);
			}
		}
	}

	private void cameraRigRotateLateUpdate(float x, float y)
	{
		if (!(Time.timeScale < float.Epsilon))
		{
			rigTurnAngle += x * RigTurnSpeed;
			transformTargetRot = Quaternion.Euler(0f, rigTurnAngle, 0f);
			pivotTiltAngle -= y * RigTurnSpeed;
			pivotTiltAngle = Mathf.Clamp(pivotTiltAngle, 0f - TiltMin, TiltMax);
			pivotTargetRot = Quaternion.Euler(pivotTiltAngle, pivotEulers.y, pivotEulers.z);
			if (TurnSmoothing > 0f)
			{
				Pivot.localRotation = Quaternion.Lerp(Pivot.localRotation, pivotTargetRot, TurnSmoothing * Time.deltaTime);
				rig.localRotation = Quaternion.Lerp(rig.localRotation, transformTargetRot, TurnSmoothing * Time.deltaTime);
			}
			else
			{
				Pivot.localRotation = pivotTargetRot;
				rig.localRotation = transformTargetRot;
			}
		}
	}

	private void cameraRigPositionLateUpdate()
	{
		rig.position = transform.position;
		Pivot.position = new Vector3(PivotLockTarget.position.x, PivotLockTarget.position.y, PivotLockTarget.position.z);
		if (drawLineToPivot)
		{
			Debug.DrawLine(orbiter.position, Pivot.position, Color.red);
		}
	}

	public void ChangeState(StateType newState)
	{
		if (Message.PlayerStateChangedEvent != null)
		{
			Message.PlayerStateChangedEvent(newState);
		}
		Fsm.ChangeState(newState);
	}

	public void ControllerMapState(string newMap)
	{
		rewireInput.controllers.maps.SetAllMapsEnabled(state: false);
		rewireInput.controllers.maps.SetMapsEnabled(state: true, newMap);
	}

	public void GameplayModePressed(InputActionEventData data)
	{
		ChangeState(StateType.Gameplay);
	}

	public void MenuPressed(InputActionEventData data)
	{
		if (!blockMenu)
		{
			ChangeState(StateType.Menu);
		}
	}

	private void Gameplay_Enter()
	{
		inputModeCurrent = ES3.Load("InputMode", "Config", InputModeGameplay.Analog);
		CameraModeGameplay = ES3.Load("CameraMode", "Config", CameraMode.Orbital);
		Time.timeScale = 1f;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		canMove = true;
		canLook = true;
		rewireInput.AddInputEventDelegate(InspectPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
		rewireInput.AddInputEventDelegate(FlashlightPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Flashlight");
		rewireInput.AddInputEventDelegate(InventoryPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.AddInputEventDelegate(camQuickToggleInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "CameraQuickToggle");
		rewireInput.AddInputEventDelegate(camQuickToggleInput, UpdateLoopType.Update, InputActionEventType.ButtonJustReleased, "CameraQuickToggle");
		rewireInput.AddInputEventDelegate(CameraModeGameplayNextInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "CameraModeChange");
		rewireInput.AddInputEventDelegate(InputModeToggle, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InputModeChange");
	}

	private void Gameplay_Exit()
	{
		canMove = false;
		canLook = false;
		rewireInput.RemoveInputEventDelegate(InspectPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
		rewireInput.RemoveInputEventDelegate(FlashlightPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Flashlight");
		rewireInput.RemoveInputEventDelegate(InventoryPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(camQuickToggleInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "CameraQuickToggle");
		rewireInput.RemoveInputEventDelegate(camQuickToggleInput, UpdateLoopType.Update, InputActionEventType.ButtonJustReleased, "CameraQuickToggle");
		rewireInput.RemoveInputEventDelegate(CameraModeGameplayNextInput, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "CameraModeChange");
		rewireInput.RemoveInputEventDelegate(InputModeToggle, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InputModeChange");
	}

	public void CameraReturnToPlayer()
	{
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
				ChangeState(StateType.Inspected);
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

	public void FlashlightPressed(InputActionEventData data)
	{
		if ((bool)items.Find((Item x) => x.ItemData.isType == ItemData.Type.Flashlight && x.isEquipped))
		{
			FlashlightToggle = !FlashlightToggle;
			flashlightClickAudio.Play();
		}
	}

	private void camQuickToggleInput(InputActionEventData data)
	{
		if (Fsm.State != StateType.CantMove && Fsm.State != StateType.CantMoveLook)
		{
			switch (CameraModeGameplay)
			{
			case CameraMode.Orbital:
				CameraModeGameplay = CameraMode.FirstPerson;
				break;
			case CameraMode.FirstPerson:
				CameraModeGameplay = CameraMode.Orbital;
				break;
			}
		}
	}

	public void InputModeToggle(InputActionEventData data)
	{
		if (!blockMenu)
		{
			mainMenu.SetInputModeToggle();
			inputModeCurrent = ES3.Load("InputMode", "Config", InputModeGameplay.Analog);
			CameraModeGameplay = CameraModeGameplay;
		}
	}

	public void CameraModeGameplayNextInput(InputActionEventData data)
	{
		if (!blockMenu)
		{
			mainMenu.SetCameraModeToggle();
			inputModeCurrent = ES3.Load("InputMode", "Config", InputModeGameplay.Analog);
			CameraModeGameplay = ES3.Load("CameraMode", "Config", CameraMode.Orbital);
		}
	}

	public void InventoryPressed(InputActionEventData data)
	{
		if (!blockMenu)
		{
			ChangeState(StateType.InventoryMenu);
		}
	}

	public void ChangeCharacterModel(CharacterName nextCharacterName)
	{
		foreach (CharacterModel characterModel2 in CharacterModels)
		{
			characterModel2.GameObject.SetActive(value: false);
		}
		CharacterModel characterModel = CharacterModels.Find((CharacterModel x) => x.Name == nextCharacterName);
		characterModel.GameObject.transform.SetAsFirstSibling();
		characterModel.GameObject.SetActive(value: true);
		animator.avatar = characterModel.Avatar;
		animator.Rebind();
		renderers = characterModel.Renderers;
		MatsThird = characterModel.MatsThird;
		MatsFirst = characterModel.MatsFirst;
		MatsTransparent = characterModel.MatsTransparent;
		PivotLockTarget = characterModel.Armature[BoneName.neck];
		CameraModeGameplay = CameraModeGameplay;
	}

	private void matTypeChange(MatType type)
	{
		switch (type)
		{
		case MatType.FirstPerson:
		{
			for (int k = 0; k < renderers.Length; k++)
			{
				renderers[k].material = MatsFirst[k];
			}
			for (int l = 0; l < renderersExtra.Length; l++)
			{
				renderersExtra[l].material = matsFirstExtra[l];
			}
			break;
		}
		case MatType.ThirdPerson:
		{
			for (int m = 0; m < renderers.Length; m++)
			{
				renderers[m].material = MatsThird[m];
			}
			for (int n = 0; n < renderersExtra.Length; n++)
			{
				renderersExtra[n].material = matsThirdExtra[n];
			}
			break;
		}
		case MatType.Transparent:
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].material = MatsTransparent[i];
			}
			for (int j = 0; j < renderersExtra.Length; j++)
			{
				renderersExtra[j].material = matsTransparentExtra[j];
			}
			break;
		}
		}
	}

	public void HealthSet(float value)
	{
		Health = value;
	}

	public void TakeDamage(TransformToFrom transformToFrom, Vector6 ignore, float damage, string attackAnimation)
	{
		if (transformToFrom.to != transform)
		{
			return;
		}
		transform.TransformDirection(Vector3.forward);
		_ = transformToFrom.from.position - transform.position;
		if (useRumble && ControllerState.ControllerTypeCurrent == ControllerType.Joystick)
		{
			rewireInput.SetVibration(0, 1f, 0.25f);
			Timing.CallDelayed(0.25f, () =>
			{
				rewireInput.SetVibration(0, 0.25f, 1f);
			});
		}
		damagedAudio.PlayRandom();
		splatterAudio.PlayRandom();
		RedImageUi.DOKill();
		BloodImageUi.DOKill();
		RedImageUi.color = RedImageUi.color.SetAlpha(1f);
		RedImageUi.DOFade(0f, 1f);
		BloodImageUi.color = BloodImageUi.color.SetAlpha(1f);
		BloodImageUi.DOFade(0f, 0.7f);
		Health -= damage;
		if (!(health > 0f))
		{
			ChangeState(StateType.CantMove);
			Timing.CallDelayed(0.5f, () =>
			{
				Camera.main.DOKill();
				Camera.main.fieldOfView = 60f;
				DeathCutscenes.Random().SetActive(value: true);
				RenderSettings.fog = false;
				RenderSettings.ambientLight = Color.black;
			});
		}
	}

	public void DamagedAnimationComplete(Animator animator, AnimatorStateInfo info)
	{
		if (!(this.animator != animator) && info.IsTag("Damaged"))
		{
			animator.SetLayerWeight(3, 0f);
			takingDamageBusy = false;
		}
	}

	private void Inspected_Enter()
	{
		canMove = false;
		canLook = false;
		rewireInput.AddInputEventDelegate(nextLine, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Action");
		index = 0;
		Time.timeScale = (inspectableDialogue.TimeFreeze ? 0f : 1f);
		if (inspectableDialogue.CameraPt != null)
		{
			cameraTransform.SetParent(null);
			cameraTransform.SetPositionAndRotation(inspectableDialogue.CameraPt.position, inspectableDialogue.CameraPt.rotation);
			Camera.main.fieldOfView = inspectableDialogue.FieldOfView;
			HeadBone.localScale = Vector3.one;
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
			ChangeState(inspectableDialogue.EndStatePlayer);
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

	private void InventoryMenu_Enter()
	{
		canMove = false;
		canLook = false;
		Time.timeScale = 0f;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		itemSelected = -1;
		subtitleInventory.text = string.Empty;
		inventoryBlockInteractionsPanel.SetActive(value: false);
		useItemButtons.SetActive(value: false);
		bounceArrow.SetActive(value: false);
		documentPanel.SetActive(value: false);
		refreshInventoryUi();
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryMenu");
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		Message.UiOnSelectDefault(itemsButton);
		InventoryCanvas.SetActive(value: true);
	}

	private void InventoryMenu_Exit()
	{
		Timing.KillCoroutines(inventoryCorotineTag);
		if (waitingForChoice != null)
		{
			Message.ChoiceMadeInventoryEvent = (Action<int>)Delegate.Remove(Message.ChoiceMadeInventoryEvent, waitingForChoice);
		}
		InventoryCanvas.SetActive(value: false);
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryMenu");
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(InventoryCancelPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryCancel");
	}

	private void refreshInventoryUi()
	{
		for (int i = 0; i < itemSlots.Count; i++)
		{
			if (i < items.Count)
			{
				itemSlots[i].icon.sprite = items[i].ItemData.Icon;
				itemSlots[i].icon.color = Color.white;
				itemSlots[i].amountText.text = items[i].AmountUi;
				itemSlots[i].equippedText.enabled = (items[i].isEquipped ? true : false);
				itemSlots[i].isSelectedSprite.color = Color.clear;
			}
			else
			{
				itemSlots[i].icon.color = Color.clear;
				itemSlots[i].amountText.text = string.Empty;
				itemSlots[i].equippedText.enabled = false;
			}
		}
		if (itemSelected > -1)
		{
			itemSlots[itemSelected].isSelectedSprite.color = Color.white;
		}
	}

	private IEnumerator<float> inventorySubtitleSequence(List<string> subtitles)
	{
		Message.UiOnSelectDefault(null);
		inventoryBlockInteractionsPanel.SetActive(value: true);
		bounceArrow.SetActive(value: true);
		foreach (string subtitle in subtitles)
		{
			yield return Timing.WaitUntilDone(inventorySubtitleWrite(subtitle), inventoryCorotineTag);
		}
		bounceArrow.SetActive(value: false);
		inventoryBlockInteractionsPanel.SetActive(value: false);
	}

	private IEnumerator<float> inventorySubtitleWrite(string fullSubtitle)
	{
		Message.SubtitleUiInventoryEvent(fullSubtitle);
		while (true)
		{
			if (rewireInput.GetButtonDown("Action"))
			{
				if (!Typewriter.isBusy || Message.StopTypingDisplayFullInventoryEvent == null)
				{
					break;
				}
				Message.StopTypingDisplayFullInventoryEvent(fullSubtitle);
			}
			yield return float.NegativeInfinity;
		}
	}

	private IEnumerator<float> inventoryChoiceWait()
	{
		bool breakLoop = true;
		waitingForChoice = (int answer) =>
		{
			Debug.Log(answer);
			choiceMadeInventory = answer;
			breakLoop = false;
		};
		Message.ChoiceMadeInventoryEvent = (Action<int>)Delegate.Combine(Message.ChoiceMadeInventoryEvent, waitingForChoice);
		while (breakLoop)
		{
			yield return float.NegativeInfinity;
		}
		Message.ChoiceMadeInventoryEvent = (Action<int>)Delegate.Remove(Message.ChoiceMadeInventoryEvent, waitingForChoice);
	}

	public void ItemPickup(Item newItem, GameObject inspectable)
	{
		Timing.RunCoroutine(itemPickupDialogue(newItem, inspectable), Segment.RealtimeUpdate, inventoryCorotineTag);
	}

	private IEnumerator<float> itemPickupDialogue(Item newItem, GameObject inspectable)
	{
		ChangeState(StateType.InventoryMenu);
		inventoryBlockInteractionsPanel.SetActive(value: true);
		examImage.sprite = newItem.ItemData.Icon;
		examImage.color = Color.white;
		if (items.Count >= itemSlots.Count)
		{
			yield return Timing.WaitUntilDone(inventorySubtitleSequence(new List<string> { "Your inventory is full" }), inventoryCorotineTag);
		}
		else
		{
			Message.SubtitleUiInventoryEvent($"Will you pick up {((newItem.Amount > 1) ? newItem.ItemData.PluralAmountPronoun : newItem.ItemData.SingleAmountPronoun)} {newItem.ItemData.Name}");
			yield return float.NegativeInfinity;
			Message.ChoiceUiInventoryEvent("Yes", "No");
			yield return Timing.WaitUntilDone(inventoryChoiceWait(), inventoryCorotineTag);
			if (choiceMadeInventory == 0)
			{
				AddItem(newItem);
				itemPickup.Play();
				examImage.color = Color.clear;
				inspectable.gameObject.SetActive(value: false);
				refreshInventoryUi();
				yield return Timing.WaitUntilDone(inventorySubtitleSequence(new List<string> { $"You got {((newItem.Amount > 1) ? newItem.ItemData.PluralAmountPronoun : newItem.ItemData.SingleAmountPronoun)} {newItem.ItemData.Name}" }), inventoryCorotineTag);
			}
		}
		inventoryBlockInteractionsPanel.SetActive(value: false);
		ChangeState(StateType.Gameplay);
	}

	public bool AddItem(Item newItem)
	{
		if (items.Count > itemSlots.Count)
		{
			return false;
		}
		if (newItem.ItemData.Stackable && (bool)items.Find((Item x) => x.ItemData.Name == newItem.ItemData.name))
		{
			items.Find((Item x) => x.ItemData.Name == newItem.ItemData.name).Amount += newItem.Amount;
			return true;
		}
		if (newItem.gameObject.isPrefab())
		{
			newItem = UnityEngine.Object.Instantiate(newItem.gameObject).GetComponent<Item>();
		}
		newItem.transform.parent = transform;
		items.Add(newItem);
		return true;
	}

	public void RemoveItem(Item removeItem)
	{
		if (!removeItem.ItemData.Stackable)
		{
			items.FindAndRemove((Item x) => removeItem == x);
			return;
		}
		removeItem.Amount--;
		removeItem.AmountUi = removeItem.Amount.ToString();
		if (removeItem.Amount <= 0)
		{
			items.FindAndRemove((Item x) => removeItem == x);
		}
	}

	public void RemoveItem(ItemData removeItem)
	{
		Item item = items.Find((Item x) => removeItem == x.ItemData);
		if (item != null)
		{
			RemoveItem(item);
		}
	}

	public void ClearInventory()
	{
		items.ForEach((Item x) =>
		{
			x.isEquipped = false;
		});
		items.Clear();
	}

	public void SlotHoverEnter(int slot)
	{
		slotHoverAudio.Play();
		if (items.Count > slot)
		{
			typewriter.TypeIgnoreTimeScale(items[slot].ItemData.Name, subtitleInventory);
		}
		else
		{
			typewriter.TypeIgnoreTimeScale("EMPTY", subtitleInventory);
		}
		itemSlots[slot].isSelectedSprite.color = Color.grey;
	}

	public void SlotHoverExit(int slot)
	{
		if (itemSelected > -1)
		{
			typewriter.TypeIgnoreTimeScale(items[itemSelected].ItemData.Name, subtitleInventory);
		}
		else
		{
			typewriter.StopTyping();
			subtitleInventory.text = string.Empty;
		}
		itemSlots[slot].isSelectedSprite.color = ((itemSelected == slot) ? Color.white : Color.clear);
	}

	public void SlotHoverClick(int slot)
	{
		if (items.Count > slot)
		{
			if (slot == itemSelected)
			{
				itemSelected = -1;
				useItemButtons.SetActive(value: false);
				SlotHoverEnter(slot);
				Message.UiOnSelectDefault(itemSlots[slot].button.gameObject);
				rewireInput.RemoveInputEventDelegate(InventoryCancelPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryCancel");
			}
			else
			{
				itemSelected = slot;
				refreshInventoryUi();
				useButtonText.text = ((items[itemSelected].ItemData.isType != ItemData.Type.Flashlight && items[itemSelected].ItemData.isType != ItemData.Type.Weapon) ? "USE" : (items[itemSelected].isEquipped ? "UNEQUIP" : "EQUIP"));
				useItemButtons.SetActive(value: true);
				Message.UiOnSelectDefault(useButton);
				rewireInput.AddInputEventDelegate(InventoryCancelPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryCancel");
				itemSelectAudio.Play();
			}
		}
	}

	public void InventoryCancelPressed(InputActionEventData data)
	{
		if (itemSelected >= 0)
		{
			examImage.color = Color.clear;
			Timing.KillCoroutines(inventoryCorotineTag);
			SlotHoverClick(itemSelected);
		}
	}

	public void ExamineItem()
	{
		examineDialogueHandle = Timing.RunCoroutine(examineItemDialogue(), Segment.RealtimeUpdate, inventoryCorotineTag);
	}

	private IEnumerator<float> examineItemDialogue()
	{
		if (itemSelected >= 0)
		{
			examImage.sprite = items[itemSelected].ItemData.Icon;
			examImage.color = Color.white;
			yield return Timing.WaitUntilDone(inventorySubtitleSequence(new List<string> { items[itemSelected].ItemData.Description }));
			examImage.color = Color.clear;
			itemSlots[itemSelected].isSelectedSprite.color = Color.white;
			Message.UiOnSelectDefault(useButton);
			typewriter.TypeIgnoreTimeScale(items[itemSelected].ItemData.Name, subtitleInventory);
		}
	}

	public void UseItem()
	{
		Timing.RunCoroutine(useItemSequence());
	}

	private IEnumerator<float> useItemSequence()
	{
		if (itemSelected < 0)
		{
			yield break;
		}
		if (items[itemSelected].isEquipped)
		{
			unequipAll();
			itemSelected = -1;
			useItemButtons.SetActive(value: false);
			itemUnequipAudio.Play();
			refreshInventoryUi();
			yield break;
		}
		switch (items[itemSelected].ItemData.isType)
		{
		case ItemData.Type.Puzzle:
		{
			Transform transform = ReturnClosestScenario();
			PuzzleInspectable puzzleInspectable = ((transform == null) ? null : transform.GetComponent<PuzzleInspectable>());
			if (puzzleInspectable == null || !puzzleInspectable.InspectWithItem(items[itemSelected].ItemData))
			{
				useItemButtons.SetActive(value: false);
				yield return Timing.WaitUntilDone(inventorySubtitleSequence(new List<string> { "Can't use this here." }), inventoryCorotineTag);
				typewriter.TypeIgnoreTimeScale(items[itemSelected].ItemData.Name, subtitleInventory);
				useItemButtons.SetActive(value: true);
				Message.UiOnSelectDefault(useButton);
			}
			break;
		}
		case ItemData.Type.Flashlight:
			unequipAll();
			flashlightHand.SetActive(value: true);
			items[itemSelected].isEquipped = true;
			itemSelected = -1;
			itemEquipAudio.Play();
			useItemButtons.SetActive(value: false);
			typewriter.TypeIgnoreTimeScale("Flashlight is equiped", subtitleInventory);
			break;
		}
		refreshInventoryUi();
	}

	private void unequipAll()
	{
		foreach (Item item in items)
		{
			item.isEquipped = false;
		}
		FlashlightToggle = false;
		flashlightHand.SetActive(value: false);
	}

	public void ItemsButtonPressed()
	{
		ChangeState(StateType.InventoryMenu);
		Message.UiOnSelectDefault(itemsButton);
	}

	public void DocumentsButtonPressed()
	{
		if (!documentPanel.activeInHierarchy)
		{
			documentPanel.SetActive(value: true);
		}
		documentIcon.sprite = DocumentsCollected[documentIndex].Icon;
		typewriter.TypeIgnoreTimeScale(DocumentsCollected[documentIndex].Name, subtitleInventory);
		documentIcon.transform.localPosition = Vector3.zero;
		Message.UiOnSelectDefault(documentButton);
	}

	public void MenuButtonPressed()
	{
		ChangeState(StateType.Menu);
	}

	public void GameplayButtonPressed()
	{
		ChangeState(StateType.Gameplay);
	}

	public void DocumentArrow(int direction)
	{
		Debug.Log("click");
		documentIndex += direction;
		if (documentIndex >= DocumentsCollected.Count)
		{
			documentIndex = 0;
		}
		else if (documentIndex < 0)
		{
			documentIndex = DocumentsCollected.Count - 1;
		}
		subtitleInventory.text = string.Empty;
		documentIcon.DOKill();
		documentIcon.transform.DOLocalMove(new Vector2(275 * direction, 0f), 0.25f).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			documentIcon.sprite = DocumentsCollected[documentIndex].Icon;
			documentIcon.transform.localPosition = new Vector3(275 * -direction, 0f, 0f);
			documentIcon.transform.DOLocalMove(Vector2.zero, 0.25f).SetUpdate(isIndependentUpdate: true);
			typewriter.TypeIgnoreTimeScale(DocumentsCollected[documentIndex].Name, subtitleInventory);
		});
	}

	public void DocumentRead()
	{
		documentReader.ReadDocument(DocumentsCollected[documentIndex], collectDocument: false);
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryMenu");
		rewireInput.AddInputEventDelegate(DocumentReaderExitPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.AddInputEventDelegate(DocumentReaderExitPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryCancel");
	}

	public void DocumentReaderExitPressed(InputActionEventData data)
	{
		documentReader.ExitToInventory();
		rewireInput.RemoveInputEventDelegate(DocumentReaderExitPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(DocumentReaderExitPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryCancel");
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "InventoryMenu");
	}

	private void CantMove_Enter()
	{
		canMove = false;
		canLook = false;
		motor.Move3d(Vector3.zero, Crouch, Jump);
		GetComponent<Animator>().SetFloat("Forward", 0f);
		GetComponent<Animator>().SetFloat("Turn", 0f);
	}

	private void CantMove_Exit()
	{
	}

	private void CantMoveLook_FixedUpdate()
	{
	}

	private void CantMoveLook_LateUpdate()
	{
	}

	private void Menu_Enter()
	{
		canMove = false;
		canLook = false;
		Time.timeScale = 0f;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.visible = true;
		if (Fsm.LastState == StateType.InventoryMenu)
		{
			rewireInput.AddInputEventDelegate(InventoryPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		}
		else
		{
			rewireInput.AddInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		}
		mainMenu.MenuOn();
	}

	private void Menu_Exit()
	{
		mainMenu.MenuOff();
		rewireInput.RemoveInputEventDelegate(InventoryPressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
		rewireInput.RemoveInputEventDelegate(GameplayModePressed, UpdateLoopType.Update, InputActionEventType.ButtonJustPressed, "Menu");
	}

	public void TimeSlowEndingDemo(bool toggle)
	{
		if (!toggle)
		{
			timeTween.Kill();
			Time.timeScale = 1f;
			return;
		}
		timeTween = DOTween.To(() => Time.timeScale, (float x) =>
		{
			Time.timeScale = x;
		}, 0.6f, 80f);
	}

	public void PsychedelicCameraDemo(bool toggle)
	{
		if (!toggle)
		{
			psychedelicCamera.gameObject.SetActive(value: false);
			Camera.main.enabled = true;
			psychedelicCamera.DOKill();
			psychedelicCamera.transform.DOKill();
			psychedelicCamera.transform.localRotation = Quaternion.identity;
		}
		else
		{
			psychedelicCamera.fieldOfView = Camera.main.fieldOfView;
			psychedelicCamera.gameObject.SetActive(value: true);
			psychedelicCamera.transform.DOLocalRotate(new Vector3(0f, 0f, 55f), 180f);
			psychedelicCamera.DOFieldOfView(110f, 180f);
		}
	}

	public void FakeDamage()
	{
		damagedAudio.PlayRandom();
		splatterAudio.PlayRandom();
		RedImageUi.DOKill();
		BloodImageUi.DOKill();
		RedImageUi.color = RedImageUi.color.SetAlpha(1f);
		RedImageUi.DOFade(0f, 1f);
		BloodImageUi.color = BloodImageUi.color.SetAlpha(1f);
		BloodImageUi.DOFade(0f, 0.7f);
	}

	public void NakedEnding()
	{
		health = 200f;
		Material[] matsThird = MatsThird;
		for (int i = 0; i < matsThird.Length; i++)
		{
			matsThird[i].mainTexture = healthTextures[4];
		}
		matsThird = MatsFirst;
		for (int i = 0; i < matsThird.Length; i++)
		{
			matsThird[i].mainTexture = healthTextures[4];
		}
		matsThird = MatsTransparent;
		for (int i = 0; i < matsThird.Length; i++)
		{
			matsThird[i].mainTexture = healthTextures[4];
		}
		FlashlightToggle = false;
		ClearInventory();
		flashlightHand.SetActive(value: false);
		blockMenu = true;
		inputModeCurrent = InputModeGameplay.Tank;
		CameraModeGameplay = CameraMode.Cinematic;
		Camera.main.fieldOfView = 57f;
		RigTurnSpeed = 2f;
	}

	public void LockCameraMode(bool orbital, bool first, bool fixedCam)
	{
		mainMenu.CameraModesEnabled[0] = orbital;
		mainMenu.CameraModesEnabled[1] = first;
		mainMenu.CameraModesEnabled[2] = fixedCam;
		if (CameraModeGameplay == CameraMode.Cinematic && !fixedCam)
		{
			mainMenu.SwitchCamera(0);
		}
		else if (!orbital)
		{
			mainMenu.SwitchCamera(2);
			if (inputModeCurrent != InputModeGameplay.Tank)
			{
				mainMenu.SetInputModeToggle();
			}
		}
	}
}
