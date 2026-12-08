using System;

[Serializable]
public class RewardItem
{
	public RewardType type;

	public long amount;

	public PackType packType;

	public ItemSelectionMode itemSelectionMode;

	public string cardId;

	public StatType statType;

	public bool isPercentage;

	public RewardItem()
	{
	}

	public RewardItem(RewardType type, long amount = 1L)
	{
	}
}
