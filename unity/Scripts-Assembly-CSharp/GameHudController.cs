using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHudController
{
	public readonly struct HudState
	{
		public readonly long money;

		public readonly long gems;

		public readonly long addCoinCost;

		public readonly bool canAddCoin;

		public readonly long mergeCost;

		public readonly bool canMerge;

		public readonly bool hasEnvironment;

		public readonly bool isPadMaxed;

		public readonly long addPadCost;

		public readonly bool canAddPad;

		public readonly long padUpgradeCost;

		public readonly bool canUpgradePad;

		public readonly long stageEarnedMoney;

		public readonly long stageGoal;

		public readonly bool showAddCoinFree;

		public readonly bool showMergeFree;

		public readonly bool showAddPadFree;

		public readonly bool hasMergePair;

		public readonly bool isFreeMerge;

		public readonly bool allMilestonesClaimed;

		public HudState(long money, long gems, long addCoinCost, bool canAddCoin, long mergeCost, bool canMerge, bool hasEnvironment, bool isPadMaxed, long addPadCost, bool canAddPad, long padUpgradeCost, bool canUpgradePad, long stageEarnedMoney, long stageGoal, bool showAddCoinFree, bool showMergeFree, bool showAddPadFree, bool hasMergePair, bool isFreeMerge = false, bool allMilestonesClaimed = true)
		{
			this.money = 0L;
			this.gems = 0L;
			this.addCoinCost = 0L;
			this.canAddCoin = false;
			this.mergeCost = 0L;
			this.canMerge = false;
			this.hasEnvironment = false;
			this.isPadMaxed = false;
			this.addPadCost = 0L;
			this.canAddPad = false;
			this.padUpgradeCost = 0L;
			this.canUpgradePad = false;
			this.stageEarnedMoney = 0L;
			this.stageGoal = 0L;
			this.showAddCoinFree = false;
			this.showMergeFree = false;
			this.showAddPadFree = false;
			this.hasMergePair = false;
			this.isFreeMerge = false;
			this.allMilestonesClaimed = false;
		}
	}

	private readonly TextMeshProUGUI moneyText;

	private readonly TextMeshProUGUI gemText;

	private readonly CanvasGroup addCoinCanvasGroup;

	private readonly TextMeshProUGUI addCoinCostText;

	private readonly CanvasGroup mergeCanvasGroup;

	private readonly TextMeshProUGUI mergeCostText;

	private readonly CanvasGroup addPadCanvasGroup;

	private readonly TextMeshProUGUI addPadCostText;

	private readonly TextMeshProUGUI addPadLabelText;

	private readonly AudioClip enhanceUnlockedSfx;

	private readonly GameObject addCoinFreeButtonObj;

	private readonly GameObject mergeFreeButtonObj;

	private readonly GameObject addPadFreeButtonObj;

	private readonly Slider progressSlider;

	private readonly TextMeshProUGUI progressText;

	private readonly GameObject nextLevelButtonObj;

	private int lastCheckpointBucket;

	private static readonly Color EnhanceLabelColor;

	private bool? lastPadMaxed;

	private Color addPadLabelBaseColor;

	private bool addPadLabelColorCached;

	public GameHudController(TextMeshProUGUI moneyText, CanvasGroup addCoinCanvasGroup, TextMeshProUGUI addCoinCostText, CanvasGroup mergeCanvasGroup, TextMeshProUGUI mergeCostText, CanvasGroup addPadCanvasGroup, TextMeshProUGUI addPadCostText, Slider progressSlider, TextMeshProUGUI progressText, GameObject nextLevelButtonObj, GameObject addCoinFreeButtonObj, GameObject mergeFreeButtonObj, GameObject addPadFreeButtonObj, TextMeshProUGUI gemText, TextMeshProUGUI addPadLabelText = null, AudioClip enhanceUnlockedSfx = null)
	{
	}

	public void Bind(Action onAddCoinClicked, Action onMergeClicked, Action onAddPadClicked, Action onNextLevelClicked, Action onAddCoinFreeClicked = null, Action onMergeFreeClicked = null, Action onAddPadFreeClicked = null)
	{
	}

	public void HideNextLevelButton()
	{
	}

	public void ResetCheckpoint()
	{
	}

	public int? Refresh(HudState state)
	{
		return null;
	}

	private void UpdatePadModeVisual(bool isPadMaxed)
	{
	}

	private void PlayEnhanceUnlockedEffect()
	{
	}

	private void PlayShineSweep(Transform button)
	{
	}

	private static Image CreateShineBand(RectTransform parent, string name, Color color)
	{
		return null;
	}

	private static void SetBandY(RectTransform rect, float yMin, float yMax)
	{
	}

	private void SetMergeFreeButtonState(HudState state)
	{
	}

	private void RefreshAddPad(HudState state)
	{
	}

	private int? RefreshProgress(HudState state)
	{
		return null;
	}

	private void SetCanvasGroupState(CanvasGroup group, bool isInteractable)
	{
	}
}
