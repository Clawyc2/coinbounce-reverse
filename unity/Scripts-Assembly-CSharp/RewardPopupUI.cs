using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Mobsmile.Ads;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardPopupUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CRevealCloseButtonAfterDelay_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RewardPopupUI _003C_003E4__this;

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
		public _003CRevealCloseButtonAfterDelay_003Ed__21(int _003C_003E1__state)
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

	[Header("Ortak")]
	[SerializeField]
	private GameObject popupRoot;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[SerializeField]
	private Button watchAdButton;

	[SerializeField]
	private Button closeButton;

	[Tooltip("Close (No thanks) butonu popup acilinca gizlenir, bu kadar saniye (gercek zaman, Time.timeScale'den etkilenmez) sonra gorunur.")]
	[SerializeField]
	private float closeButtonDelaySeconds;

	[Header("Acilis Animasyonu")]
	[Tooltip("Popup her acildiginda DOScale ile 'pop' animasyonu oynatilacak obje (popupRoot degil - orn. ic panel).")]
	[SerializeField]
	private Transform popupAnimTarget;

	[SerializeField]
	private float popupAnimDuration;

	[SerializeField]
	private Ease popupAnimEase;

	[Header("Speed Bonus Gorselleri")]
	[SerializeField]
	private GameObject speedBonusBg;

	[SerializeField]
	private string speedTitle;

	[SerializeField]
	private string speedDescription;

	[Header("Cash Bonus Gorselleri")]
	[SerializeField]
	private GameObject cashBonusBg;

	[SerializeField]
	private string cashTitle;

	[SerializeField]
	private string cashDescription;

	private RewardPopupManager owner;

	private RewardBonusType currentType;

	private Vector3 popupAnimBaseScale;

	private Coroutine closeButtonRevealCoroutine;

	private void Awake()
	{
	}

	public void OpenPopup(RewardBonusType type, RewardPopupManager manager)
	{
	}

	[IteratorStateMachine(typeof(_003CRevealCloseButtonAfterDelay_003Ed__21))]
	private IEnumerator RevealCloseButtonAfterDelay()
	{
		return null;
	}

	private void PlayOpenAnimation()
	{
	}

	private void OnWatchAdClicked()
	{
	}

	private void OnAdRewarded()
	{
	}

	private void OnAdNotRewarded(RewardedShowResult result)
	{
	}

	private void OnCloseClicked()
	{
	}

	public void ForceClose()
	{
	}

	private void ClosePopupInternal()
	{
	}
}
