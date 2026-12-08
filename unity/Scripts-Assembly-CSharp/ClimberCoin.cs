using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ClimberCoin : SpecialCoin
{
	[CompilerGenerated]
	private sealed class _003CRoutine_LevelUpAfterDelay_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClimberCoin _003C_003E4__this;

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
		public _003CRoutine_LevelUpAfterDelay_003Ed__10(int _003C_003E1__state)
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

	[Header("Level Up (Feel)")]
	[SerializeField]
	private float levelUpDelay;

	[SerializeField]
	private float levelUpBounceScale;

	[SerializeField]
	private float levelUpBounceDuration;

	[SerializeField]
	private GameObject levelUpVfxPrefab;

	[SerializeField]
	private AudioClip levelUpClip;

	[Header("Hitstop (Feel)")]
	[SerializeField]
	private float hitStopDuration;

	[SerializeField]
	private float hitStopTimeScale;

	private Vector3 baseScale;

	protected override void OnSpecialInitialized()
	{
	}

	protected override void OnPadPayout(BouncePad bouncePad, int income)
	{
	}

	[IteratorStateMachine(typeof(_003CRoutine_LevelUpAfterDelay_003Ed__10))]
	private IEnumerator Routine_LevelUpAfterDelay()
	{
		return null;
	}

	private void PlayLevelUpFeedback()
	{
	}

	private int GetMaxClimbTier()
	{
		return 0;
	}
}
