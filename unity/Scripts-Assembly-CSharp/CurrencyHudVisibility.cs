using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CurrencyHudVisibility : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CHideGemAfterDelay_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CurrencyHudVisibility _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CHideGemAfterDelay_003Ed__11(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private GameObject gemRoot;

	[SerializeField]
	private GameObject moneyRoot;

	[Tooltip("Play disi sekmelerde gem HUD'unun bakiye degisiminden sonra acik kalma suresi (sn).")]
	[SerializeField]
	private float gemVisibleDuration;

	private Coroutine hideRoutine;

	private bool subscribedGems;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private static TabManager.Tab CurrentTab()
	{
		return TabManager.Tab.Shop;
	}

	private void HandleTabChanged(TabManager.Tab tab)
	{
	}

	private void Apply(TabManager.Tab tab)
	{
	}

	private void HandleGemsChanged(long _)
	{
	}

	[IteratorStateMachine(typeof(_003CHideGemAfterDelay_003Ed__11))]
	private IEnumerator HideGemAfterDelay()
	{
		return null;
	}

	private void StopHideRoutine()
	{
	}
}
