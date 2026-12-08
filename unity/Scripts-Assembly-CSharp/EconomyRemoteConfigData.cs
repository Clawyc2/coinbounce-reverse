using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Economy_Configs")]
[CreateAssetMenu(fileName = "EconomyRemoteConfig", menuName = "CoinBounce/Remote Config/Economy")]
public sealed class EconomyRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<long> addCoinPrices;

	[SerializeField]
	private float addCoinPriceMultiplier;

	[SerializeField]
	private List<long> mergePrices;

	[SerializeField]
	private float mergePriceMultiplier;

	[SerializeField]
	private List<long> addPadPrices;

	[SerializeField]
	private float addPadPriceMultiplier;

	[SerializeField]
	private List<StageButtonPrices> stageButtonPrices;

	[SerializeField]
	private List<long> stageWelcomeCash;

	[SerializeField]
	private List<long> baseStageGoals;

	[SerializeField]
	private float stageGoalMultiplierAfterMax;

	[SerializeField]
	private long stageGoalStepAfterMax;

	[SerializeField]
	private float enhancePriceMultiplier;

	[SerializeField]
	private float enhanceStartMultiplier;

	[SerializeField]
	private float specialCoinSpawnChanceBase;

	[SerializeField]
	private List<float> padLevelMultipliers;

	[SerializeField]
	private float padLevelMultiplierStep;

	[SerializeField]
	private float rewardPopupIntervalSeconds;

	[SerializeField]
	private float rewardPopupSpeedBonusDurationSeconds;

	[SerializeField]
	private float rewardPopupCashBonusDurationSeconds;

	[SerializeField]
	private float rewardPopupMinDelayAfterRewardedSeconds;

	[SerializeField]
	private float rewardPopupMinDelayAfterInterstitialSeconds;

	[SerializeField]
	private long secondCoinSlotGemPrice;

	[SerializeField]
	private long thirdCoinSlotGemPrice;
}
