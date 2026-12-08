using System.Collections.Generic;
using UnityEngine;

public abstract class BaseCardData : ScriptableObject
{
	[Header("Temel Bilgiler")]
	public string cardId;

	public string cardName;

	public Sprite icon;

	public CardRarity rarity;

	public CardCategory category;

	[Tooltip("true ise bu kart normal pack a\ufffd\ufffdl\ufffd\ufffd\ufffdnda \ufffd\ufffdkmaz, sadece IAP ile sat\ufffdn al\ufffdnd\ufffdktan sonra pack havuzuna dahil olur.")]
	public bool isIapExclusive;

	[Header("Seviye & Y\ufffdkseltme Ayarlar\ufffd")]
	public int maxLevel;

	public List<int> cardsRequiredForUpgrade;

	public List<long> gemCostForUpgrade;

	public abstract string GetFormattedDescription(int level, bool includeNextLevel = true);

	public void ApplyRemoteOverride(int maxLevelOverride, List<int> cardsRequiredOverride, List<long> gemCostOverride)
	{
	}
}
