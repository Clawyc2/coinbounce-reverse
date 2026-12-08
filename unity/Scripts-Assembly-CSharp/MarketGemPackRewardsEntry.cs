using System;
using System.Collections.Generic;

[Serializable]
public class MarketGemPackRewardsEntry
{
	public GemPackType packType;

	public List<RewardItem> rewards;
}
