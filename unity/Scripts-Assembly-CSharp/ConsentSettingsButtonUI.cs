using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Mobsmile.Privacy;
using UnityEngine;
using UnityEngine.UI;

public sealed class ConsentSettingsButtonUI : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestSettingsAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ConsentSettingsButtonUI _003C_003E4__this;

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

	[SerializeField]
	private PrivacyChannel _channel;

	[SerializeField]
	private Button _button;

	[SerializeField]
	private BusyOverlayUI _busyOverlay;

	private IConsentService _consent;

	private bool _requesting;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public void Bind(IConsentService consent)
	{
	}

	public void Unbind()
	{
	}

	public void Redraw()
	{
	}

	private void OnChannelChanged(IConsentService consent)
	{
	}

	private void OnConsentStateChanged(ConsentState state)
	{
	}

	private void OnClicked()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestSettingsAsync_003Ed__15))]
	private UniTaskVoid RequestSettingsAsync()
	{
		return default;
	}
}
