using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

public class AdBreakManager : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunBreakAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public AdBreakManager _003C_003E4__this;

		private long _003Creward_003E5__2;

		private float _003Cremaining_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<Mobsmile.Ads.AdShowResult>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string InterstitialRequestedEvent = "ad_interstitial_requested";

	[Header("Zamanlama (Remote Config: Ad_Break_Configs ile override edilebilir)")]
	[Tooltip("Reklamdan once Ad Break ekraninin geri sayim suresi.")]
	public float countdownSeconds;

	[Tooltip("Sahne acilisindan bu kadar sn sonra ilk Ad Break'e izin verilir.")]
	public float sceneOpenDelaySeconds;

	[Tooltip("Tutorial / RV popup gibi engeller kalktiktan sonra eklenen bekleme.")]
	public float settleDelaySeconds;

	[Tooltip("Sirayla uygulanan oduller: oyuncunun son ~60 sn'deki kazanc/sn'sinin kac saniyelik karsiligi verilecek (dizi sonunda basa doner).")]
	public float[] rewardIncomeSeconds;

	[Tooltip("Alt sinir: mevcut stage hedefinin yuzdesi (hizli ilerleyen/yeni acilan oyuncuda odul cok kucuk kalmasin). 0 = kapali.")]
	public float minRewardStageGoalPercent;

	[Tooltip("Gelir hesabi yapilamazsa (GameManager yok vb.) verilecek sabit alt odul.")]
	public long minRewardFlat;

	[Header("Davranis")]
	[Tooltip("Reklam gosterilemezse (yuklu reklam yok, SDK hatasi) bir sonraki deneme icin beklenecek sure.")]
	public float retryDelayAfterFailureSeconds;

	[Tooltip("Sadece Play tab'indayken Ad Break baslar (Market/Pack/Upgrade ekranlari kesilmez).")]
	public bool requirePlayTab;

	[Header("UI")]
	public AdBreakUI popupUI;

	private readonly List<Func<bool>> extraBlockers;

	private int rewardIndex;

	private float holdUntilUnscaled;

	private bool wasSettleBlocked;

	private bool breakRunning;

	private bool adInProgress;

	[CompilerGenerated]
	private Action m_InterstitialShown;

	public static AdBreakManager Instance { get; private set; }

	public bool IsAdInProgress => false;

	public bool IsBreakActive => false;

	public event Action InterstitialShown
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

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void ApplyRemoteOverrides()
	{
	}

	public void RegisterBlocker(Func<bool> isBlocking)
	{
	}

	public void InitializeFromLoad(SaveData data)
	{
	}

	public void CaptureSaveState(SaveData data)
	{
	}

	private void Update()
	{
	}

	private bool IsSettleBlocked()
	{
		return false;
	}

	private bool IsHardBlocked()
	{
		return false;
	}

	private bool IsBlocked()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CRunBreakAsync_003Ed__37))]
	private UniTaskVoid RunBreakAsync()
	{
		return default;
	}

	private void CancelBreak()
	{
	}

	private long ComputeReward()
	{
		return 0L;
	}

	private void GrantReward(long reward)
	{
	}
}
