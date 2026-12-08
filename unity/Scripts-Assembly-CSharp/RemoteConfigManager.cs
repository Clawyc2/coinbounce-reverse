using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public static class RemoteConfigManager
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoadAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CUseStoredValuesAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	public static bool IsLoaded { get; private set; }

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__4))]
	public static UniTask LoadAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CUseStoredValuesAsync_003Ed__5))]
	public static UniTask UseStoredValuesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public static void UseLocalValues()
	{
	}

	public static string GetString(string key, string fallback = "")
	{
		return null;
	}

	public static long GetLong(string key, long fallback = 0L)
	{
		return 0L;
	}

	public static double GetDouble(string key, double fallback = 0.0)
	{
		return 0.0;
	}

	public static bool GetBool(string key, bool fallback = false)
	{
		return false;
	}

	public static T GetJson<T>(string key, T fallback = default(T))
	{
		return default;
	}
}
