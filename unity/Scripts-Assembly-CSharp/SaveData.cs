using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
	public int currentStageIndex;

	public int currentLevelNumber;

	public long money;

	public long stageEarnedMoney;

	public long gems;

	public long upgradePoints;

	public int addCoinCount;

	public int mergeCount;

	public int activePadCount;

	public int padUpgradeCount;

	public List<int> coinLevels;

	public List<CoinSaveEntry> coinEntries;

	public List<int> padLevels;

	public List<string> unlockedUpgradeNodeIds;

	public List<CardSaveEntry> playerCardInventory;

	public string[] equippedSpecialCoinSlots;

	public int unlockedCoinSlotCount;

	public string equippedPadModeId;

	public string equippedMachineId;

	public List<int> claimedMilestoneIndices;

	public int padModeGoldenIndex;

	public float padModeGoldenTimer;

	public List<int> padModeFreshRemainingHits;

	public List<int> padModeSurgeRemainingHits;

	public float padModeLevyDiscount;

	public int machineMinterCoinCounter;

	public int machineEchoMergeCounter;

	public int machineTwinAddCoinCounter;

	public float machineDripTimer;

	public float machineRefineryPairTimer;

	public float machineRefineryMergeTimer;

	public bool machineBargainFreeMergePending;

	public float rewardPopupTimerRemaining;

	public bool rewardPopupNextIsSpeed;

	public int adBreakRewardIndex;

	public List<PackOpenCountEntry> packOpenCounts;

	public bool speedBuffEnabled;

	public bool speedBuffOwned;

	public bool safeActive;

	public int safePointIndex;

	public int safeRemainingHits;

	public int safeStageIndex;

	public float safeSpawnTimer;
}
