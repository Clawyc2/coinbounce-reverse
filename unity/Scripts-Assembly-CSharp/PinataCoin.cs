using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PinataCoin : SpecialCoin
{
	[CompilerGenerated]
	private sealed class _003CRoutine_ExplodeAfterFinalBounce_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PinataCoin _003C_003E4__this;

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
		public _003CRoutine_ExplodeAfterFinalBounce_003Ed__28(int _003C_003E1__state)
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

	[SerializeField]
	private float maxGrowthMultiplier;

	[SerializeField]
	private float explosionScatterForce;

	[Header("Idle Shake (Feel)")]
	[Tooltip("Patlamaya en yakin anda (padHitCount == N) uygulanan maksimum titreme genligi - buyudukce bu deger orantili olarak artar.")]
	[SerializeField]
	private float growthShakeStrength;

	[Tooltip("Titremenin ornekleme hizi (Perlin noise) - yuksek deger daha hizli/tiz bir titreme verir.")]
	[SerializeField]
	private float idleShakeFrequency;

	[Header("Explosion Timing (Feel)")]
	[SerializeField]
	private float explosionDelayAfterFinalHit;

	[SerializeField]
	private AudioClip explosionClip;

	[Header("Focus + Spin (Feel)")]
	[Tooltip("Merge'deki gibi kameraya yaklasma Z degeri (merge -2 kullanir).")]
	[SerializeField]
	private float focusZ;

	[Tooltip("Focus sirasinda coin'in mevcut boyuta gore ulasacagi buyume carpani (merge 2.5 kullanir).")]
	[SerializeField]
	private float focusScaleMultiplier;

	[SerializeField]
	private float focusDuration;

	[Tooltip("Patlamadan once Z ekseninde atilacak tam tur sayisi.")]
	[SerializeField]
	private float spinRotations;

	[SerializeField]
	private float spinDuration;

	[Tooltip("Donus boyunca titreme genliginin ulasacagi carpan.")]
	[SerializeField]
	private float windUpShakeBoost;

	[Header("Hitstop (Feel)")]
	[SerializeField]
	private float hitStopDuration;

	[SerializeField]
	private float hitStopTimeScale;

	private Vector3 baseScale;

	private Vector3 growthScale;

	private bool isPrimedToExplode;

	private float shakeBoost;

	private float noiseSeedX;

	private float noiseSeedY;

	private float noiseSeedZ;

	protected override void OnSpecialInitialized()
	{
	}

	protected override void OnStateRestored()
	{
	}

	private void ApplyWorldScale(Vector3 worldScale)
	{
	}

	private void Update()
	{
	}

	public override int GetIncome()
	{
		return 0;
	}

	protected override void OnPadPayout(BouncePad bouncePad, int income)
	{
	}

	private Vector3 GetScaleForHitCount()
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CRoutine_ExplodeAfterFinalBounce_003Ed__28))]
	private IEnumerator Routine_ExplodeAfterFinalBounce()
	{
		return null;
	}

	private void PlayWindUpThenExplode()
	{
	}

	private void Explode()
	{
	}
}
