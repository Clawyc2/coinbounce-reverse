using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

public class DripMachineVisual : MachineVisual
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayBonusParticleSequenceAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DripMachineVisual _003C_003E4__this;

		public int coinCount;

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
	private struct _003CPlayParticleRightThenDownAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ParticleSystem particle;

		public DripMachineVisual _003C_003E4__this;

		private Vector3 _003CstartLocalPos_003E5__2;

		private TaskAwaiter _003C_003Eu__1;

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
	private struct _003CProduceCoinAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public DripMachineVisual _003C_003E4__this;

		public CancellationToken cancellationToken;

		private RigidbodyInterpolation _003CoriginalInterpolation_003E5__2;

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

	[Header("Gorsel Punch")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	[Header("Sure Metni (Geriye Sayar)")]
	[SerializeField]
	private TextMeshPro timerText;

	[SerializeField]
	private Color normalTextColor;

	[SerializeField]
	private Color bonusTextColor;

	[SerializeField]
	private float textPunchStrength;

	[Header("Sure Mesh (Y Scale: 0 -> 1)")]
	[Tooltip("Sure ilerledikce localScale.y'si 0'dan 1'e dolan mesh/transform.")]
	[SerializeField]
	private Transform fillMesh;

	[Tooltip("Y scale 1'e ulastiktan sonra sifirlanmadan once ne kadar bekleyecegi (saniye).")]
	[SerializeField]
	private float fillHoldDuration;

	[Header("Bonus Feedback (Echo'daki gibi bir his)")]
	[Tooltip("Sahnede duran particle - T dolunca Play() edilip once SAGA sonra ASAGIYA (local uzayda) hareket eder, hareket bitince durur; ANCAK O ZAMAN ucretsiz coin(ler) gercekten spawn olur.")]
	[SerializeField]
	private ParticleSystem bonusParticle;

	[Tooltip("bonusParticle ile AYNI ANDA, kendi resting pozisyonundan AYNI sag+asagi hareketini yapan ikinci bir particle.")]
	[SerializeField]
	private ParticleSystem secondaryParticle;

	[SerializeField]
	private float particleRightDistance;

	[SerializeField]
	private float particleRightDuration;

	[SerializeField]
	private float particleDownDistance;

	[SerializeField]
	private float particleDownDuration;

	[SerializeField]
	private AudioClip bonusSFX;

	private MachineCardData cachedData;

	private int cachedLevelIndex;

	private float remainingTime;

	private bool isHolding;

	private float holdTimer;

	private void Update()
	{
	}

	public override void OnTimerMachineActivated(MachineCardData data, int levelIndex, float savedTimer, bool isFreshActivation)
	{
	}

	public override void OnLevelChanged(MachineCardData data, int levelIndex)
	{
	}

	public override float CaptureTimerState()
	{
		return 0f;
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProduceCoinAsync_003Ed__27))]
	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	private void TriggerBonus()
	{
	}

	private void PlayBonusTextAndSfx()
	{
	}

	[AsyncStateMachine(typeof(_003CPlayBonusParticleSequenceAsync_003Ed__30))]
	private UniTaskVoid PlayBonusParticleSequenceAsync(int coinCount)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPlayParticleRightThenDownAsync_003Ed__31))]
	private UniTask PlayParticleRightThenDownAsync(ParticleSystem particle)
	{
		return default;
	}

	private void UpdateVisuals(float remaining, float t)
	{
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

	private static float GetIntervalT(MachineCardData data, int levelIndex)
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
