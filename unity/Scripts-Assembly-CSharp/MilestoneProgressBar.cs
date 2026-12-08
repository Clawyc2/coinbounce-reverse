using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MilestoneProgressBar : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGrantQueueRoutine_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MilestoneProgressBar _003C_003E4__this;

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
		public _003CGrantQueueRoutine_003Ed__26(int _003C_003E1__state)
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

	[Header("UI Referanslar\ufffd")]
	[SerializeField]
	private Slider progressSlider;

	[SerializeField]
	private RectTransform milestoneContainer;

	[SerializeField]
	private GameObject milestonePrefab;

	[SerializeField]
	private AudioClip milestoneClaimedSound;

	[SerializeField]
	private float queuedRewardDelay;

	private readonly List<MilestoneItemUI> spawnedMilestones;

	private readonly Queue<MilestoneItemUI> pendingRewardQueue;

	private Coroutine grantRoutine;

	private const float LevelEndPercentageThreshold = 0.999f;

	private int levelEndMilestoneIndex;

	private RewardItem levelEndReward;

	private bool levelEndClaimed;

	private bool isGrantRoutineRunning;

	private bool awaitingPopupReward;

	private MilestoneItemUI levelEndItemUI;

	private bool fillClipReady;

	private void Awake()
	{
	}

	private void EnsureFillClip()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SubscribeToTabChanges()
	{
	}

	public void Initialize(List<MilestoneData> milestones, long currentAmount, long targetAmount, List<int> claimedIndices = null)
	{
	}

	public void UpdateProgress(long currentAmount, long targetAmount)
	{
	}

	private void HandleTabChanged(TabManager.Tab tab)
	{
	}

	private bool IsOnActionTab()
	{
		return false;
	}

	private void TryStartGrantRoutine()
	{
	}

	[IteratorStateMachine(typeof(_003CGrantQueueRoutine_003Ed__26))]
	private IEnumerator GrantQueueRoutine()
	{
		return null;
	}

	private static bool IsUpgradePointSaturated()
	{
		return false;
	}

	private void GrantMilestone(MilestoneItemUI itemUI)
	{
	}

	private void CompleteMilestone(MilestoneItemUI itemUI)
	{
	}

	public bool AreAllMilestonesClaimed()
	{
		return false;
	}

	public List<int> GetClaimedIndices()
	{
		return null;
	}

	public bool TryGetPendingLevelEndReward(out RewardItem reward)
	{
		reward = null;
		return false;
	}

	public void MarkLevelEndRewardClaimed()
	{
	}
}
