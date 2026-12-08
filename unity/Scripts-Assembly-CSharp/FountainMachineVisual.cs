using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class FountainMachineVisual : MachineVisual
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMoveToForcePointAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FountainMachineVisual _003C_003E4__this;

		public Coin coin;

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
	private struct _003CProduceCoinAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public FountainMachineVisual _003C_003E4__this;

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

	[Header("Coin Spawn (2 Ayri Nokta)")]
	[Tooltip("Coin ONCE burada belirir (rotasyonu da bu noktayla aynidir) ve spawnHoldDuration kadar burada kalir.")]
	[SerializeField]
	private Transform spawnPoint;

	[Tooltip("spawnHoldDuration sonunda coin buraya tasinir, force da BURADA uygulanir.")]
	[SerializeField]
	private Transform forcePoint;

	[SerializeField]
	private float spawnHoldDuration;

	[SerializeField]
	private float moveDuration;

	[SerializeField]
	private Ease moveEase;

	[SerializeField]
	private Vector3 releaseForce;

	[Header("Spawn Particle & SFX")]
	[SerializeField]
	private ParticleSystem spawnParticle;

	[SerializeField]
	private AudioClip spawnSFX;

	[Header("Barrel Shake (Sadece Z Rotasyonu)")]
	[SerializeField]
	private Transform barrelTransform;

	[SerializeField]
	private float shakeDuration;

	[SerializeField]
	private float shakeStrength;

	[SerializeField]
	private int shakeVibrato;

	[SerializeField]
	private float shakeRandomness;

	private Quaternion barrelRestLocalRotation;

	private void Awake()
	{
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProduceCoinAsync_003Ed__16))]
	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CMoveToForcePointAsync_003Ed__17))]
	private UniTask MoveToForcePointAsync(Coin coin)
	{
		return default;
	}

	private void PlaySpawnJuice()
	{
	}

	private RigidbodyInterpolation PositionCoinAtSpawnPoint(Coin coin)
	{
		return RigidbodyInterpolation.None;
	}

	private void ApplyReleaseForce(Coin coin, RigidbodyInterpolation originalInterpolation)
	{
	}

	private void PlayBarrelShake()
	{
	}
}
