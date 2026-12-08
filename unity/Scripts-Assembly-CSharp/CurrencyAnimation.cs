using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class CurrencyAnimation : MonoBehaviour
{
	[Serializable]
	public class CurrencyData
	{
		public RewardType type;

		public RectTransform targetIcon;

		public Vector2 minMaxSpawn;

		public AudioClip rewardSound;

		[HideInInspector]
		public Sprite sprite;

		[HideInInspector]
		public Tween punchTween;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public bool targetOverridden;

		public CurrencyAnimation _003C_003E4__this;

		public RectTransform target;

		public CurrencyData data;

		public Action<long> onIconArrived;
	}

	[CompilerGenerated]
	private sealed class _003CAnimateCurrencySequence_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool targetOverridden;

		public CurrencyAnimation _003C_003E4__this;

		public RectTransform target;

		public CurrencyData data;

		public Action<long> onIconArrived;

		public Vector3? worldOrigin;

		public Transform origin;

		public long amount;

		private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

		private Vector3 _003ClocalOrigin_003E5__2;

		private int _003CspawnCount_003E5__3;

		private float _003Cdelay_003E5__4;

		private int _003Ci_003E5__5;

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
		public _003CAnimateCurrencySequence_003Ed__20(int _003C_003E1__state)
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

	[Header("Prefab")]
	[SerializeField]
	private GameObject currencyIconPrefab;

	[Header("Animation")]
	[SerializeField]
	private float moveDuration;

	[SerializeField]
	private float minDelay;

	[SerializeField]
	private float maxDelay;

	[Header("Upgrade Point")]
	[Tooltip("Upgrade Point az miktarda kazanildigi icin ikon sayisi kazanilan miktara esittir (en fazla bu kadar).")]
	[SerializeField]
	private int upgradePointMaxIcons;

	[Header("Sound")]
	[SerializeField]
	private AudioClip currencyReachedSound;

	[SerializeField]
	private float soundCooldown;

	private float lastSoundTime;

	[SerializeField]
	private CurrencyData[] currencies;

	public static CurrencyAnimation Instance { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public bool PlayCurrencyAnimation(RewardType type, long amount, Action<long> onIconArrived = null, Transform origin = null, Vector3? worldOrigin = null)
	{
		return false;
	}

	public bool PlayItemAnimation(Sprite sprite, Transform origin, Action onArrived = null)
	{
		return false;
	}

	private void PlayRewardSound(CurrencyData data)
	{
	}

	[IteratorStateMachine(typeof(_003CAnimateCurrencySequence_003Ed__20))]
	private IEnumerator AnimateCurrencySequence(CurrencyData data, long amount, Action<long> onIconArrived, Transform origin, Vector3? worldOrigin, RectTransform target, bool targetOverridden)
	{
		return null;
	}

	private Vector3 LocalFromTransform(Transform origin)
	{
		return default;
	}

	private Vector3 LocalFromWorld(Vector3 worldPosition)
	{
		return default;
	}

	private void FlyIcon(Sprite sprite, Vector3 localOrigin, RectTransform target, Action onArrived)
	{
	}

	private void PunchTarget(CurrencyData data)
	{
	}

	private void PunchRect(RectTransform target)
	{
	}

	private void PlayReachedSound()
	{
	}

	private CurrencyData GetCurrencyData(RewardType type)
	{
		return null;
	}
}
