using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSpecialCoin", menuName = "Cards/Special Coin Data")]
public class SpecialCoinData : BaseCardData
{
	public SpecialCoinType coinType;

	public GameObject coinPrefab;

	[Header("Seviyeye Göre Değişen Parametreler")]
	public List<int> padHitLimitN;

	public List<int> spawnCoinCountK;

	public List<float> pulseIntervalT;

	public List<float> durationTotal;

	public List<int> climberSpawnTierBonus;

	public override string GetFormattedDescription(int level, bool includeNextLevel = true)
	{
		return null;
	}

	public string GetNextLevelBonusDescription(int currentLevel)
	{
		return null;
	}

	public string GetUpcomingChangeDescription(int currentLevel, out int changeLevel)
	{
		changeLevel = default;
		return null;
	}

	private string BuildLevelChangeDescription(int currentLevel, int targetLevel)
	{
		return null;
	}

	public void ApplyRemoteAbilityOverride(SpecialCoinAbilityRemoteEntry remote)
	{
	}
}
