using System;
using System.Collections.Generic;

public class EconomyState
{
	private readonly long[] baseStageGoals;

	private readonly float stageGoalMultiplierAfterMax;

	private readonly long stageGoalStepAfterMax;

	private readonly List<long> addCoinPrices;

	private readonly float addCoinPriceMultiplier;

	private readonly List<long> mergePrices;

	private readonly float mergePriceMultiplier;

	private readonly List<long> addPadPrices;

	private readonly float addPadPriceMultiplier;

	private readonly float enhancePriceMultiplier;

	private readonly float enhanceStartMultiplier;

	private readonly List<StageButtonPrices> stageButtonPrices;

	private readonly Func<int> currentStageIndex;

	private int generatedStageIndex;

	private StageButtonPrices generatedStagePrices;

	private const long DefaultWelcomeCash = 5L;

	private readonly List<long> stageWelcomeCash;

	public long Money { get; private set; }

	public long StageEarnedMoney { get; private set; }

	public int AddCoinCount { get; private set; }

	public int MergeCount { get; private set; }

	public int ActivePadCount { get; private set; }

	public int PadUpgradeCount { get; private set; }

	public long Gems { get; private set; }

	public long UpgradePoints { get; private set; }

	public EconomyState(long[] baseStageGoals, float stageGoalMultiplierAfterMax, List<long> addCoinPrices, float addCoinPriceMultiplier, List<long> mergePrices, float mergePriceMultiplier, List<long> addPadPrices, float addPadPriceMultiplier, float enhancePriceMultiplier, float enhanceStartMultiplier = 1f, List<StageButtonPrices> stageButtonPrices = null, Func<int> currentStageIndex = null, List<long> stageWelcomeCash = null, long stageGoalStepAfterMax = 0L)
	{
	}

	public bool CanAfford(long cost)
	{
		return false;
	}

	public void Spend(long cost)
	{
	}

	public void AddMoney(long amount)
	{
	}

	public void AddMoneyWithoutStageProgress(long amount)
	{
	}

	public bool CanAffordGems(long cost)
	{
		return false;
	}

	public void SpendGems(long cost)
	{
	}

	public void AddGems(long amount)
	{
	}

	public bool CanAffordUpgradePoints(long cost)
	{
		return false;
	}

	public void SpendUpgradePoints(long cost)
	{
	}

	public void AddUpgradePoints(long amount)
	{
	}

	public void IncrementAddCoinCount()
	{
	}

	public void IncrementMergeCount()
	{
	}

	public void IncrementActivePad()
	{
	}

	public void IncrementPadUpgradeCount()
	{
	}

	public void ResetActivePad(int value)
	{
	}

	public void EnsureMinimumActivePad(int minimum)
	{
	}

	public void ClampActivePad(int maximum)
	{
	}

	public long GetWelcomeCash(int stageIndex)
	{
		return 0L;
	}

	private long GetStageBaseWelcomeCash(int stageIndex)
	{
		return 0L;
	}

	public void ResetForNextStage(int nextStageIndex)
	{
	}

	public void ApplySave(SaveData data)
	{
	}

	public void WriteTo(SaveData data)
	{
	}

	private static long ComputeTieredValue(IReadOnlyList<long> tiers, float multiplierAfterLast, int index, long fallback)
	{
		return 0L;
	}

	private List<long> StageList(Func<StageButtonPrices, List<long>> pick, List<long> general)
	{
		return null;
	}

	private StageButtonPrices StagePricesFor(int stageIndex)
	{
		return null;
	}

	public int GetAddCoinCost()
	{
		return 0;
	}

	public int GetMergeCost()
	{
		return 0;
	}

	public int GetAddPadCost()
	{
		return 0;
	}

	private long GetGeneralAddPadCost()
	{
		return 0L;
	}

	public long GetPadUpgradeCost()
	{
		return 0L;
	}

	private static long RoundPrice(double value)
	{
		return 0L;
	}

	public long GetCurrentStageGoal(int currentStageIndex)
	{
		return 0L;
	}
}
