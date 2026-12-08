using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

public class DuetMachineVisual : MachineVisual
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayDuplicateVfxSequenceAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DuetMachineVisual _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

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
	private struct _003CProduceCoinAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public DuetMachineVisual _003C_003E4__this;

		public CancellationToken cancellationToken;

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

	[Header("Minigun Kafa Donusu (Local X Ekseni)")]
	[Tooltip("Local X ekseni etrafinda donen kafa/namlu.")]
	[SerializeField]
	private Transform headTransform;

	[SerializeField]
	private float rotationSpeed;

	[SerializeField]
	private float spinUpDuration;

	[SerializeField]
	private float spinDownDuration;

	[Tooltip("Son coin uretiminden sonra, SpawnInterval'in bu katindan fazla yeni istek gelmezse kafa yavaslayip durur.")]
	[SerializeField]
	private float idleGraceMultiplier;

	[Header("Gorsel Punch")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float baseScale;

	[SerializeField]
	private float punchAmount;

	[Header("Donus SFX (Loop, Hiza Gore Volume)")]
	[Tooltip("Kafa donerken (speedFraction > 0) loop halinde calar; durunca (speedFraction 0'a ulasinca) durur.")]
	[SerializeField]
	private AudioSource spinLoopAudioSource;

	[SerializeField]
	private AudioClip spinLoopSFX;

	[Tooltip("Hizlanma/yavaslama basinda (speedFraction dusukken) sesin baslayacagi/inecegi minimum volume.")]
	[SerializeField]
	private float minSpinVolume;

	[Tooltip("Tam hizdayken (speedFraction = 1) sesin ulasacagi maksimum volume.")]
	[SerializeField]
	private float maxSpinVolume;

	[Header("2. Special Coin VFX Sekansi")]
	[Tooltip("Sahnede zaten duran particle - roll tutunca Play() edilir, sonra travelTargetLocalPosition'a hareket eder.")]
	[SerializeField]
	private ParticleSystem travelParticle;

	[Tooltip("travelParticle'in hareket edecegi hedef LOCAL pozisyon (bu Transform'un local space'inde).")]
	[SerializeField]
	private Vector3 travelTargetLocalPosition;

	[SerializeField]
	private float travelDuration;

	[Tooltip("travelParticle hedefe ulasinca Play() edilir - hemen ardindan 2. Special Coin gercekten spawn olur.")]
	[SerializeField]
	private ParticleSystem arrivalParticle;

	[Tooltip("travelParticle HENUZ atanmamis olsa bile (Editor kurulumu tamamlanmadiysa) 2. Special Coin'in EN AZ bu kadar gecikmeyle spawn olmasini garanti eder - yetenek hicbir zaman aninda/direkt spawn olmamali, 2 special arasinda her zaman bir bosluk olmali.")]
	[SerializeField]
	private float minDuplicateSpawnDelay;

	private float speedFraction;

	private float lastProduceTime;

	private float warmUpReadyTime;

	private float nextReleaseTime;

	[Tooltip("Ardisik iki coin'in birakilmasi arasindaki minimum sure - ayni anda spawn olup carpismalarini onler.")]
	[SerializeField]
	private float releaseSpacing;

	private Vector3 travelParticleStartLocalPosition;

	private bool isPlayingDuplicateVfx;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void UpdateSpinLoopSfx()
	{
	}

	private float GraceWindow()
	{
		return 0f;
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProduceCoinAsync_003Ed__32))]
	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	public override void OnSpecialCoinSpawned(MachineCardData data, int levelIndex)
	{
	}

	[AsyncStateMachine(typeof(_003CPlayDuplicateVfxSequenceAsync_003Ed__34))]
	private UniTaskVoid PlayDuplicateVfxSequenceAsync()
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

	private void PlaySpawnJuice()
	{
	}

	private static float GetListValue(List<float> list, int idx, float fallback)
	{
		return 0f;
	}
}
