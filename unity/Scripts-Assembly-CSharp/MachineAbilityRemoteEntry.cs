using System;
using System.Collections.Generic;

[Serializable]
public class MachineAbilityRemoteEntry
{
	public string cardId;

	public string cardName;

	public int rarity;

	public int isIapExclusive;

	public int maxLevel;

	public List<int> cardsRequiredForUpgrade;

	public List<long> gemCostForUpgrade;

	public List<int> triggerRequirementN;

	public List<int> spawnAmountX;

	public List<float> chanceX;

	public List<float> intervalT1;

	public List<float> intervalT2;

	public List<int> pairCount;

	public List<float> rewardMultiplier;
}
