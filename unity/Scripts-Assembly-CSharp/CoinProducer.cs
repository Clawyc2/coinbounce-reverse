using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

public class CoinProducer : MonoBehaviour
{
	private readonly struct PendingCoin
	{
		public readonly Func<Coin> createCoin;

		public readonly Coin existingCoin;

		public PendingCoin(Func<Coin> createCoin)
		{
			this.createCoin = null;
			existingCoin = null;
		}

		public PendingCoin(Coin existingCoin)
		{
			createCoin = null;
			this.existingCoin = null;
		}

		public Coin Resolve()
		{
			return null;
		}
	}

	private readonly struct InFlightProduction
	{
		public readonly CancellationTokenSource cts;

		public readonly RigidbodyInterpolation originalInterpolation;

		public InFlightProduction(CancellationTokenSource cts, RigidbodyInterpolation originalInterpolation)
		{
			this.cts = null;
			this.originalInterpolation = RigidbodyInterpolation.None;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProcessQueueAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CoinProducer _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProduceOneCoinAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Coin coin;

		public CancellationToken cancellationToken;

		public CoinProducer _003C_003E4__this;

		private CancellationTokenSource _003CproductionCts_003E5__2;

		private bool _003Caborted_003E5__3;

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

	private readonly Queue<PendingCoin> pendingCoins;

	private readonly HashSet<Coin> pendingExistingCoins;

	private bool isProducing;

	private CancellationToken destroyToken;

	private float lastProduceTime;

	private readonly Dictionary<Coin, InFlightProduction> inFlight;

	private void Awake()
	{
	}

	public void EnqueueCoins(int count, Func<Coin> createCoin)
	{
	}

	public void ReproduceExistingCoin(Coin coin)
	{
	}

	private void StartProcessingIfIdle()
	{
	}

	[AsyncStateMachine(typeof(_003CProcessQueueAsync_003Ed__10))]
	private UniTaskVoid ProcessQueueAsync(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CProduceOneCoinAsync_003Ed__11))]
	private UniTask ProduceOneCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	public void CancelAllProductions()
	{
	}

	public void AbortInFlightProductions()
	{
	}
}
