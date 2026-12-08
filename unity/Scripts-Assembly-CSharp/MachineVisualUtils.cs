using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

public static class MachineVisualUtils
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProduceConveyorCoinAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public Transform startPoint;

		public Transform visualToPunch;

		public float punchAmount;

		public Transform endPoint;

		public float moveDuration;

		public Ease moveEase;

		public bool rotateToEndPoint;

		public CancellationToken cancellationToken;

		public Vector3 releaseForce;

		private Transform _003CcoinTr_003E5__2;

		private Rigidbody _003Crb_003E5__3;

		private Collider _003Ccol_003E5__4;

		private RigidbodyInterpolation _003CoriginalInterpolation_003E5__5;

		private Vector3 _003CtargetPos_003E5__6;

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
	private struct _003CWaitForReleaseSlotAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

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

	private const float MaxGameplayUnscaledStep = 0.1f;

	public const float MinPhysicsGapBetweenCoins = 0.04f;

	private static float lastReleaseFixedTime;

	public static bool IsGamePaused => false;

	public static float GameplayUnscaledDeltaTime => 0f;

	public static bool IsReleaseSlotFree => false;

	public static RigidbodyInterpolation TeleportRigidbody(Rigidbody rb, Vector3 position, Quaternion rotation)
	{
		return RigidbodyInterpolation.None;
	}

	public static void RestoreInterpolation(Rigidbody rb, RigidbodyInterpolation originalInterpolation)
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
	}

	public static bool HasPhysicsAdvancedSince(float fixedTime)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CWaitForReleaseSlotAsync_003Ed__11))]
	public static UniTask WaitForReleaseSlotAsync(CancellationToken cancellationToken)
	{
		return default;
	}

	public static void MarkRelease()
	{
	}

	[AsyncStateMachine(typeof(_003CProduceConveyorCoinAsync_003Ed__15))]
	public static UniTask ProduceConveyorCoinAsync(Coin coin, Transform startPoint, Transform endPoint, float moveDuration, Ease moveEase, Vector3 releaseForce, bool rotateToEndPoint, Transform visualToPunch, float punchAmount, CancellationToken cancellationToken)
	{
		return default;
	}

	public static void ShowTemporaryText(TextMeshPro text, string content, float holdDuration, float punchStrength, Action onRevert)
	{
	}

	public static void UpdateCounterText(TextMeshPro text, int current, int required)
	{
	}
}
