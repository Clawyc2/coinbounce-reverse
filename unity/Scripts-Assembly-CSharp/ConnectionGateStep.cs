using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Mobsmile.Connectivity;
using Mobsmile.Core;
using Mobsmile.Startup;

public class ConnectionGateStep : StartupStep
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ConnectionGateStep _003C_003E4__this;

		public CancellationToken cancellationToken;

		private IConnectivityService _003Cconnectivity_003E5__2;

		private float _003CstartedAt_003E5__3;

		private bool _003Cwaited_003E5__4;

		private UniTask<ConnectivityStatus>.Awaiter _003C_003Eu__1;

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

	private const string LogCategory = "Game/Startup";

	private static readonly TimeSpan PollInterval;

	private readonly MobsmileBootstrap _bootstrap;

	public ConnectionGateStep(MobsmileBootstrap bootstrap, StartupStepPolicy policy = null)
	{
	}

	[AsyncStateMachine(typeof(_003CRunAsync_003Ed__4))]
	public override UniTask RunAsync(CancellationToken cancellationToken)
	{
		return default;
	}

	private static bool MustWait(IConnectivityService connectivity)
	{
		return false;
	}
}
