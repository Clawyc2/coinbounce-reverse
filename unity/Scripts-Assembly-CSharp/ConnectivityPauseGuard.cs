using UnityEngine;

[DefaultExecutionOrder(-10000)]
public class ConnectivityPauseGuard : MonoBehaviour
{
	private bool wasBlocked;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void Enforce()
	{
	}

	private static float ResolveGameplayTimeScale()
	{
		return 0f;
	}
}
