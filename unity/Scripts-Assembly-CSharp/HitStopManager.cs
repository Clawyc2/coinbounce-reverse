using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HitStopManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CRoutine_HitStop_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float timeScale;

		public float duration;

		public HitStopManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CRoutine_HitStop_003Ed__9(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private Coroutine activeRoutine;

	private float preHitStopTimeScale;

	public static HitStopManager Instance { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
	}

	private void Awake()
	{
	}

	public void RequestHitStop(float duration, float timeScale = 0f)
	{
	}

	[IteratorStateMachine(typeof(_003CRoutine_HitStop_003Ed__9))]
	private IEnumerator Routine_HitStop(float duration, float timeScale)
	{
		return null;
	}
}
