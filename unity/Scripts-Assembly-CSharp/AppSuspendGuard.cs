using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

[DefaultExecutionOrder(-10001)]
public class AppSuspendGuard : MonoBehaviour
{
	private const int ResumeGraceFrames = 3;

	private static bool appPaused;

	private static bool appUnfocused;

	private static int resumeGraceUntilFrame;

	private const double StaleInputGapSeconds = 1.0;

	private static double lastFrameRealtime;

	public static bool IsSuspended => false;

	private static bool IsResumeFrame => false;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private static void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	private static void OnStateChanged(bool wasSuspended)
	{
	}
}
