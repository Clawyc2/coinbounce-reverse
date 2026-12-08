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

public class EchoMachineVisual : MachineVisual
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProduceCoinAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public EchoMachineVisual _003C_003E4__this;

		public CancellationToken cancellationToken;

		private RigidbodyInterpolation _003CoriginalInterpolation_003E5__2;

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

	[Header("Pusher Settings")]
	[SerializeField]
	private Transform pusherArm;

	[SerializeField]
	private Vector3 pushLocalPos;

	[SerializeField]
	private float pushDelay;

	[SerializeField]
	private float pushDuration;

	[SerializeField]
	private float returnDuration;

	[Header("Coin Points & Travel")]
	[SerializeField]
	private Transform spawnStartPoint;

	[SerializeField]
	private Transform spawnEndPoint;

	[SerializeField]
	private float coinTravelDuration;

	[SerializeField]
	private Ease coinTravelEase;

	[Header("Coin Release Force")]
	[SerializeField]
	private Vector3 releaseForce;

	[Header("Visual Juice (Punch & Particle)")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	[SerializeField]
	private float punchDuration;

	[SerializeField]
	private ParticleSystem produceParticle;

	[SerializeField]
	private AudioClip produceSFX;

	[Header("Skill Feedback (Bonus SFX & VFX)")]
	[SerializeField]
	private ParticleSystem skillParticle;

	[SerializeField]
	private AudioClip skillSFX;

	[Header("Ilerleme Metni Settings")]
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

	private Vector3 idleLocalPos;

	private Vector3 originalVisualScale;

	private int currentRequiredCount;

	private int mergeCounter;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public void UpdateProgressText(int current, int required)
	{
	}

	public void PlayCoinsTrigger(int count, int required)
	{
	}

	private void PlaySkillEffects()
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

	public override void OnMergePerformed(MachineCardData data, int levelIndex)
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

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProduceCoinAsync_003Ed__38))]
	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	private void PlaySpawnJuice()
	{
	}

	private RigidbodyInterpolation PositionCoinAtStart(Coin coin)
	{
		return RigidbodyInterpolation.None;
	}

	private void ApplyReleaseForce(Coin coin, RigidbodyInterpolation originalInterpolation)
	{
	}
}
