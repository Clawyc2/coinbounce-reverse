using System;
using System.Collections.Generic;

[Serializable]
public class SpecialCoinAbilityRemoteEntry
{
	public string cardId;

	public string cardName;

	public int rarity;

	public int isIapExclusive;

	public int maxLevel;

	public List<int> cardsRequiredForUpgrade;

	public List<long> gemCostForUpgrade;

	public List<int> padHitLimitN;

	public List<int> spawnCoinCountK;

	public List<float> pulseIntervalT;

	public List<float> durationTotal;

	public List<int> climberSpawnTierBonus;
}
