using System;
using Rewired;
using UnityEngine;

public class Message : MonoBehaviour
{
	public static Action<PlayerManager.StateType> PlayerChangeStateEvent;

	public static Action<PlayerManager.StateType> PlayerStateChangedEvent;

	public static Action CameraReturnToPlayerEvent;

	public static Action<Transform> SpawnKiller;

	public static Action<Transform, Vector3> NavToCompleteEvent;

	public static Action<TransformToFrom, Vector6, float, string> DamageEvent;

	public static Action<bool> SubtitleToggleEvent;

	public static Action<string> SubtitleUiEvent;

	public static Action<string, string> SubtitleNameUiEvent;

	public static Action<string, string> ChoiceUiEvent;

	public static Action<string, string> StopTypingDisplayFullEvent;

	public static Action<int> ChoiceMadeEvent;

	public static Action<int, int, GameObject, Action> StartConversationEvent;

	public static Action<Item, GameObject> ItemPickupEvent;

	public static Action<Document, bool> ReadDocumentEvent;

	public static Action<bool> SubtitleToggleInventoryEvent;

	public static Action<string> SubtitleUiInventoryEvent;

	public static Action<string, string> ChoiceUiInventoryEvent;

	public static Action<string> StopTypingDisplayFullInventoryEvent;

	public static Action<int> ChoiceMadeInventoryEvent;

	public static Action<ControllerType> ControllerSwapEvent;

	public static Action<GameObject> SelectButtonSetEvent;

	public static Action<GameObject> UiOnSelectDefault;

	public static Action<bool> WidescreenToggleEvent;

	public static Action<bool, float> FadeEvent;

	public static Action<bool, float, Color> FadeColorEvent;

	public static Action<string> DisplaySubtitleTextEvent;

	public static Action<string> HudMessageEvent;

	public static Action<AudioSource> PlayMusicEvent;

	public static Action<float> StopMusicEvent;

	public static Action<float> TransitionTimeMusicEvent;

	public static Action TasksUnsubscribe;
}
