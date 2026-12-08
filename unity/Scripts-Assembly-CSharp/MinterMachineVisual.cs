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

public class MinterMachineVisual : MachineVisual
{
	private sealed class BeltCoin
	{
		public Coin coin;

		public float radius;

		public Vector3 position;

		public bool released;

		public float releaseTime;

		public int releaseFrame;

		public Vector3 CurrentPosition => default;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProduceCoinAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MinterMachineVisual _003C_003E4__this;

		public Coin coin;

		public CancellationToken cancellationToken;

		private Transform _003CcoinTr_003E5__2;

		private Rigidbody _003Crb_003E5__3;

		private Collider _003Ccol_003E5__4;

		private float _003Cradius_003E5__5;

		private RigidbodyInterpolation _003CoriginalInterpolation_003E5__6;

		private Vector3 _003CstartPos_003E5__7;

		private Vector3 _003CendPos_003E5__8;

		private Quaternion _003CstartRot_003E5__9;

		private Quaternion _003CendRot_003E5__10;

		private BeltCoin _003Centry_003E5__11;

		private UniTask.Awaiter _003C_003Eu__1;

		private float _003Cduration_003E5__12;

		private float _003Ct_003E5__13;

		private float _003CexitWait_003E5__14;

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

	[Header("Coin Uretimi (Standart Akis)")]
	[SerializeField]
	private Transform spawnStartPoint;

	[SerializeField]
	private Transform spawnEndPoint;

	[SerializeField]
	private float moveDuration;

	[SerializeField]
	private Ease moveEase;

	[SerializeField]
	private Vector3 releaseForce;

	[SerializeField]
	private bool rotateToEndPoint;

	[Header("Conveyor Bant Kurallari")]
	[Tooltip("Bant uzerindeki iki coin arasindaki minimum mesafe = coin capi * bu carpan. Coinlerin ic ice girmesini onler.")]
	[SerializeField]
	private float beltSpacingMultiplier;

	[Tooltip("Cikis noktasi baska bir coinle doluyken en fazla bu kadar (sn) bekler, sonra yine de birakir.")]
	[SerializeField]
	private float maxExitWait;

	[Tooltip("Cikis noktasini dolu saymak icin kontrol yaricapi = coin yaricapi * bu carpan.")]
	[SerializeField]
	private float exitCheckRadiusMultiplier;

	[Header("Gorsel Punch & Particle")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	[SerializeField]
	private float punchDuration;

	[Header("Ilerleme Metni Settings")]
	[SerializeField]
	private TextMeshPro progressText;

	[SerializeField]
	private float textPunchStrength;

	[SerializeField]
	private Color normalTextColor;

	[SerializeField]
	private Color cashTextColor;

	[Header("Cash Ability Settings")]
	[SerializeField]
	private Transform cashSpawnPoint;

	[SerializeField]
	private GameObject cashPrefab;

	[SerializeField]
	private Transform uiCashIconTransform;

	[SerializeField]
	private Camera mainCamera;

	[SerializeField]
	private float scatterRadius;

	[SerializeField]
	private float scatterDuration;

	[SerializeField]
	private float flyToUIDuration;

	[Header("Audio & SFX")]
	[SerializeField]
	private AudioClip cashTriggerSFX;

	private Vector3 originalVisualScale;

	private Vector3 originalCashIconScale;

	private int currentRequiredCount;

	private readonly List<BeltCoin> beltCoins;

	private static readonly Collider[] exitHits;

	private int coinCounter;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	private void PruneBelt()
	{
	}

	public override bool CanAcceptNextCoin()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CProduceCoinAsync_003Ed__36))]
	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	private bool IsExitClear(Vector3 exitPos, float radius, Coin self)
	{
		return false;
	}

	private static float MeasureCoinRadius(Coin coin, Collider col)
	{
		return 0f;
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

	public override void OnCoinSpawned(MachineCardData data, int levelIndex, Coin coin)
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

	private static float GetListValue(List<float> list, int idx, float fallback)
	{
		return 0f;
	}

	public void UpdateProgressText(int current, int required)
	{
	}

	public void PlayCashTrigger(int totalRewardAmount, int cashCount, int required)
	{
	}

	private void SpawnAndAnimateCash(int totalRewardAmount, int cashCount)
	{
	}

	private void AnimateSingleCash(Vector3 spawnOrigin, Quaternion spawnRotation, int amountToAdd)
	{
	}

	private Vector3 GetTargetWorldPosition(Transform uiTarget, Vector3 depthReferenceWorldPoint)
	{
		return default;
	}

	private void PunchCashIconUI()
	{
	}

	private void AddCurrencyToPlayer(int amount)
	{
	}

	private void PlaySpawnJuice()
	{
	}
}
