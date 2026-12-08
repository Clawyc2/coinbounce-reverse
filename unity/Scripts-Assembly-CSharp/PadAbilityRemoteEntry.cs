using System;
using System.Collections.Generic;

[Serializable]
public class PadAbilityRemoteEntry
{
	public string cardId;

	public string cardName;

	public int rarity;

	public int isIapExclusive;

	public int maxLevel;

	public List<int> cardsRequiredForUpgrade;

	public List<long> gemCostForUpgrade;

	public List<float> multiplierK;

	public List<float> intervalT;

	public List<int> hitLimitN;

	public List<float> discountD;

	public List<float> maxDiscountM;

	public List<float> chanceX;
}
