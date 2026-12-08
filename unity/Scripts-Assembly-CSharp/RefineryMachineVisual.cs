using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

public class RefineryMachineVisual : MachineVisual
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayZapMergeAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coinA;

		public Coin coinB;

		public RefineryMachineVisual _003C_003E4__this;

		private Vector3 _003CbaseScale_003E5__2;

		private Vector3 _003CstartA_003E5__3;

		private Vector3 _003CstartB_003E5__4;

		private Vector3 _003CliftCenter_003E5__5;

		private float _003Celapsed_003E5__6;

		private Vector3 _003CleftPos_003E5__7;

		private Vector3 _003CrightPos_003E5__8;

		private float _003CseparateElapsed_003E5__9;

		private float _003CcollideElapsed_003E5__10;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRetractZapLinesAsync_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RefineryMachineVisual _003C_003E4__this;

		public Vector3 mergePoint;

		private Vector3 _003CoriginA_003E5__2;

		private Vector3 _003CoriginB_003E5__3;

		private float _003Celapsed_003E5__4;

		private float _003Cduration_003E5__5;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunMergeCycleAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public RefineryMachineVisual _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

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

	[Header("Coin Spawn (Sadece Force)")]
	[SerializeField]
	private Transform spawnPoint;

	[SerializeField]
	private Vector3 releaseForce;

	[Header("Gorsel Punch & Particle (Her Coin Spawn'inda)")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	[SerializeField]
	private ParticleSystem spawnParticle;

	[Header("Cift Spawn Sayaci - T1 (Geriye Sayar)")]
	[SerializeField]
	private TextMeshPro pairCountdownText;

	[SerializeField]
	private Color normalTextColor;

	[SerializeField]
	private Color bonusTextColor;

	[SerializeField]
	private float textPunchStrength;

	[SerializeField]
	private float pairHoldDuration;

	[SerializeField]
	private ParticleSystem pairBonusParticle;

	[SerializeField]
	private AudioClip pairBonusSFX;

	[Header("Auto-Merge Sayaci - T2 (Geriye Sayar)")]
	[SerializeField]
	private TextMeshPro mergeCountdownText;

	[SerializeField]
	private Color mergingTextColor;

	[Tooltip("Taramada merge edilebilecek bir cift bulunamazsa 'MERGING' yazisinin ekranda ne kadar kalacagi.")]
	[SerializeField]
	private float mergeEmptyHoldDuration;

	[Header("Merge Kaldirma Animasyonu")]
	[SerializeField]
	private float liftHeight;

	[SerializeField]
	private float liftDuration;

	[SerializeField]
	private float zapRetractDuration;

	[Header("Carpisma (Tutulduktan Sonra)")]
	[Tooltip("Havada tutulurken coinlerin buyuyecegi COK KUCUK olcu carpani (hissiyat icin).")]
	[SerializeField]
	private float liftScaleAmount;

	[SerializeField]
	private float separationDistance;

	[SerializeField]
	private float separateDuration;

	[Tooltip("Coinlerin birbirine hizlica carpmasi icin KISA tutulmali - Ease.InExpo ile birlikte 'gercekten hizli carpiyor' hissi verir.")]
	[SerializeField]
	private float collideDuration;

	[SerializeField]
	private ParticleSystem mergeCollisionParticle;

	[SerializeField]
	private AudioClip collisionSFX;

	[Header("Zigzag ('Elektrik') Zap Hatlari")]
	[Tooltip("Makinenin uzerindeki 2 sabit baslangic noktasi - hatlar buradan cikip coinlere kadar uzanir.")]
	[SerializeField]
	private Transform zapOriginA;

	[SerializeField]
	private Transform zapOriginB;

	[SerializeField]
	private LineRenderer lineRendererA;

	[SerializeField]
	private LineRenderer lineRendererB;

	[SerializeField]
	private int zapSegmentCount;

	[SerializeField]
	private float zapJitterAmount;

	[SerializeField]
	private float zapJitterSpeed;

	[SerializeField]
	private float zapLineZ;

	[Tooltip("Zap hatlari aktifken (kaldirma basindan geri cekilme bitene kadar) TEK bir loop halinde calan sfx - 2 hat icin 2 ayri ses degil, paylasilan tek kaynak.")]
	[SerializeField]
	private AudioSource zapLoopAudioSource;

	[SerializeField]
	private AudioClip zapLoopSFX;

	private MachineCardData cachedData;

	private int cachedLevelIndex;

	private float pairRemainingTime;

	private bool isPairHolding;

	private float pairHoldTimer;

	private float mergeRemainingTime;

	private bool isMergeRunning;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	private void PlaySpawnJuice()
	{
	}

	public override void OnDualTimerMachineActivated(MachineCardData data, int levelIndex, float savedTimer1, float savedTimer2, bool isFreshActivation)
	{
	}

	public override void OnLevelChanged(MachineCardData data, int levelIndex)
	{
	}

	public override void CaptureDualTimerState(out float timer1, out float timer2)
	{
		timer1 = default;
		timer2 = default;
	}

	private void TickPairTimer()
	{
	}

	private void TriggerPairBonus()
	{
	}

	private void PlayPairBonusFeedback()
	{
	}

	private void UpdatePairText(float remaining)
	{
	}

	private void TickMergeTimer()
	{
	}

	[AsyncStateMachine(typeof(_003CRunMergeCycleAsync_003Ed__54))]
	private UniTaskVoid RunMergeCycleAsync()
	{
		return default;
	}

	private void ShowMergingText()
	{
	}

	private void UpdateMergeText(float remaining)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayZapMergeAsync_003Ed__57))]
	private UniTask PlayZapMergeAsync(Coin coinA, Coin coinB)
	{
		return default;
	}

	private static void DisablePhysics(Coin coin)
	{
	}

	private void PlayMergeCollisionParticle(Vector3 position)
	{
	}

	private void EnableZapLines()
	{
	}

	private void DisableZapLines()
	{
	}

	private void PlayZapLoopSfx()
	{
	}

	private void StopZapLoopSfx()
	{
	}

	private void UpdateZapLines(Vector3 endA, Vector3 endB)
	{
	}

	private void SetZigzagLine(LineRenderer lr, Vector3 startPoint, Vector3 endPoint)
	{
	}

	[AsyncStateMachine(typeof(_003CRetractZapLinesAsync_003Ed__66))]
	private UniTask RetractZapLinesAsync(Vector3 mergePoint)
	{
		return default;
	}

	private RigidbodyInterpolation PositionCoinAtSpawnPoint(Coin coin)
	{
		return RigidbodyInterpolation.None;
	}

	private void ApplyReleaseForce(Coin coin, RigidbodyInterpolation originalInterpolation)
	{
	}

	private static float GetPairIntervalT1(MachineCardData data, int levelIndex)
	{
		return 0f;
	}

	private static float GetMergeIntervalT2(MachineCardData data, int levelIndex)
	{
		return 0f;
	}

	private static int GetListValue(List<int> list, int idx, int fallback)
	{
		return 0;
	}

	private static float GetListValue(List<float> list, int idx, float fallback)
	{
		return 0f;
	}
}
