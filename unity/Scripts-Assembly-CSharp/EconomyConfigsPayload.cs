using System;
using System.Collections.Generic;

[Serializable]
public class EconomyConfigsPayload
{
	public List<long> addCoinPrices;

	public float addCoinPriceMultiplier;

	public List<long> mergePrices;

	public float mergePriceMultiplier;

	public List<long> addPadPrices;

	public float addPadPriceMultiplier;

	public List<StageButtonPrices> stageButtonPrices;

	public List<long> stageWelcomeCash;

	public List<long> baseStageGoals;

	public float stageGoalMultiplierAfterMax;

	public long stageGoalStepAfterMax;

	public float enhancePriceMultiplier;

	public float enhanceStartMultiplier;

	public float specialCoinSpawnChanceBase;

	public List<float> padLevelMultipliers;

	public float padLevelMultiplierStep;

	public float rewardPopupIntervalSeconds;

	public float rewardPopupSpeedBonusDurationSeconds;

	public float rewardPopupCashBonusDurationSeconds;

	public float rewardPopupMinDelayAfterRewardedSeconds;

	public float rewardPopupMinDelayAfterInterstitialSeconds;

	public long secondCoinSlotGemPrice;

	public long thirdCoinSlotGemPrice;
}
