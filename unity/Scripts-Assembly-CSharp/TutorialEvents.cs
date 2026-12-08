using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public static class TutorialEvents
{
	private static readonly Dictionary<TutorialEventType, int> lastValues;

	[CompilerGenerated]
	private static Action<TutorialEventType, int> m_OnRaised;

	public static event Action<TutorialEventType, int> OnRaised
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static void Raise(TutorialEventType type, int value = 0)
	{
	}

	public static bool TryGetLastValue(TutorialEventType type, out int value)
	{
		value = default;
		return false;
	}

	public static void ResetHistory(TutorialEventType type)
	{
	}

	public static void ClearHistory()
	{
	}
}
