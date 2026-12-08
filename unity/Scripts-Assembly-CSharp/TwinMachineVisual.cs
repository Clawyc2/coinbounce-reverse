using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class TwinMachineVisual : MachineVisual
{
	private readonly struct StackedCoin
	{
		public readonly Coin coin;

		public readonly RigidbodyInterpolation originalInterpolation;

		public readonly UniTaskCompletionSource collectedSource;

		public StackedCoin(Coin coin, RigidbodyInterpolation originalInterpolation, UniTaskCompletionSource collectedSource)
		{
			this.coin = null;
			this.originalInterpolation = RigidbodyInterpolation.None;
			this.collectedSource = null;
		}
	}

	private readonly struct CarriedCoin
	{
		public readonly Coin coin;

		public readonly Vector3 startPosition;

		public readonly Vector3 worldOffset;

		public CarriedCoin(Coin coin, Vector3 startPosition, Vector3 worldOffset)
		{
			this.coin = null;
			this.startPosition = default;
			this.worldOffset = default;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDropCoinIntoStackAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RigidbodyInterpolation> _003C_003Et__builder;

		public TwinMachineVisual _003C_003E4__this;

		public Coin coin;

		public CancellationToken cancellationToken;

		private Vector3 _003CspawnPos_003E5__2;

		private Vector3 _003CstackBase_003E5__3;

		private Transform _003CcoinTr_003E5__4;

		private Rigidbody _003Crb_003E5__5;

		private RigidbodyInterpolation _003CoriginalInterpolation_003E5__6;

		private float _003Celapsed_003E5__7;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProduceCoinAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public TwinMachineVisual _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003Ccapacity_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<RigidbodyInterpolation>.Awaiter _003C_003Eu__2;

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
	private struct _003CReleaseStackedCoinsAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TwinMachineVisual _003C_003E4__this;

		public CancellationToken cancellationToken;

		public List<StackedCoin> coinsToRelease;

		private int _003Cepoch_003E5__2;

		private int _003Ci_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CRunMagnetLoopAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TwinMachineVisual _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003Cepoch_003E5__2;

		private List<StackedCoin> _003CcoinsToRelease_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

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

	[Header("Coin Spawn Ayarları (Sol Taraf)")]
	[SerializeField]
	private Transform leftStackPoint;

	[Tooltip("Coinin ilk belirdigi (yigindan yukarida duran) nokta - coin buradan yigindaki kendi sirasina dogru asagi duser. Atanmamissa leftStackPoint kullanilir (instant/dususuz).")]
	[SerializeField]
	private Transform coinSpawnPoint;

	[Tooltip("Coin doğarken uygulanacak Euler rotasyonu (X, Y, Z).")]
	[SerializeField]
	private Vector3 coinSpawnRotation;

	[Tooltip("Sol tarafta yığılırken her coin'in bir öncekine göre kayma miktarı.")]
	[SerializeField]
	private Vector3 stackOffsetPerCoin;

	[Tooltip("Coin, spawn noktasindan yigindaki kendi sirasina bu surede duser - instant degil.")]
	[SerializeField]
	private float dropDuration;

	[SerializeField]
	private Ease dropEase;

	[Tooltip("Sol tarafta aynı anda en fazla bu kadar coin bekleyebilir - doluyken magnet gelip alana kadar yeni coin spawn olmaz.")]
	[SerializeField]
	private int stackCapacity;

	[Tooltip("Magnet coinleri topladiktan (yigini bosalttiktan) sonra yeni coinlerin spawn olmaya baslamasi icin gereken bekleme suresi.")]
	[SerializeField]
	private float postCollectionCooldown;

	[Header("Magnet Hareketi (Local X Ekseni)")]
	[SerializeField]
	private Transform magnetTransform;

	[Tooltip("Magnet'in coinleri almak için gideceği Local X pozisyonu (En Sol).")]
	[SerializeField]
	private float magnetTargetLocalX;

	[SerializeField]
	private float moveDuration;

	[SerializeField]
	private Ease moveEase;

	[Header("Magnet Tutma/Taşıma Ayarları")]
	[Tooltip("Magnet coinleri topladığında coinlerin bağlanacağı merkez nokta.")]
	[SerializeField]
	private Transform magnetHoldPoint;

	[Tooltip("Magnet üzerinde coinlerin üst üste dizilme offseti.")]
	[SerializeField]
	private Vector3 magnetHoldOffsetPerCoin;

	[Header("Coin Serbest Bırakma")]
	[SerializeField]
	private Vector3 releaseForce;

	[Tooltip("Magnet geri döndüğünde coinlerin sırayla bırakılma gecikmesi.")]
	[SerializeField]
	private float releaseStagger;

	[Header("Görsel Punch")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	private Vector3 originalPunchScale;

	private bool isPunchScaleCaptured;

	[Header("İlerleme Metni (Add Coin Sayacı)")]
	[SerializeField]
	private TextMeshPro progressText;

	[SerializeField]
	private float textPunchStrength;

	[SerializeField]
	private Color normalTextColor;

	[SerializeField]
	private Color bonusTextColor;

	[SerializeField]
	private int defaultRequired;

	private Vector3 originalTextScale;

	private bool isTextScaleCaptured;

	[Header("Bonus Feedback")]
	[SerializeField]
	private ParticleSystem bonusParticle;

	[SerializeField]
	private AudioClip bonusSFX;

	private readonly List<CarriedCoin> carriedCoins;

	private float carryStartTime;

	private const float carryGrabDuration = 0.1f;

	private readonly List<StackedCoin> pendingStack;

	private bool isMagnetBusy;

	private int inFlightDrops;

	private readonly List<Coin> fallingCoins;

	private float nextSpawnGateTime;

	private float magnetHomeLocalX;

	private int addCoinCounter;

	private int currentRequiredCount;

	private int machineEpoch;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProduceCoinAsync_003Ed__47))]
	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CDropCoinIntoStackAsync_003Ed__48))]
	private UniTask<RigidbodyInterpolation> DropCoinIntoStackAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRunMagnetLoopAsync_003Ed__49))]
	private UniTaskVoid RunMagnetLoopAsync(CancellationToken cancellationToken)
	{
		return default;
	}

	private void ResolveAll(List<StackedCoin> coins)
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdateCarriedCoins()
	{
	}

	private void StopCarrying(Coin coin)
	{
	}

	[AsyncStateMachine(typeof(_003CReleaseStackedCoinsAsync_003Ed__54))]
	private UniTask ReleaseStackedCoinsAsync(List<StackedCoin> coinsToRelease, CancellationToken cancellationToken)
	{
		return default;
	}

	private void ReleaseSingleCoin(StackedCoin stacked)
	{
	}

	private void PlaySpawnJuice()
	{
	}

	public override void OnMachineActivated(MachineCardData data, int levelIndex, int savedCounter, bool isFreshActivation)
	{
	}

	public override void OnLevelChanged(MachineCardData data, int levelIndex)
	{
	}

	public override int CaptureCounterState()
	{
		return 0;
	}

	public override int ResolveAddCoinBonusCount(MachineCardData data, int levelIndex)
	{
		return 0;
	}

	public void UpdateProgressText(int current, int required)
	{
	}

	private void PlayBonusFeedback(int required)
	{
	}

	private static int GetRequiredN(MachineCardData data, int levelIndex)
	{
		return 0;
	}

	private static int GetListValue(List<int> list, int idx, int fallback)
	{
		return 0;
	}
}
