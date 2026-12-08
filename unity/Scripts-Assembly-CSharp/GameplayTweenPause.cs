using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public static class GameplayTweenPause
{
	private sealed class Runner : MonoBehaviour
	{
		private void Update()
		{
		}
	}

	private static readonly List<Tween> tracked;

	private static readonly List<Tween> pausedByUs;

	private static bool isPaused;

	private static Runner runner;

	public static T SetGameplayUnscaled<T>(this T tween) where T : Tween
	{
		return null;
	}

	private static void PauseTween(Tween tween)
	{
	}

	public static void Refresh()
	{
	}

	private static void SetPaused(bool paused)
	{
	}

	private static void EnsureRunner()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
	}
}
