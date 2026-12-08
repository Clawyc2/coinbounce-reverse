using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMachineCard", menuName = "Cards/Machine Card Data")]
public class MachineCardData : BaseCardData
{
	public MachineType machineType;

	public GameObject machinePrefab;

	[Header("Seviyeye Göre Değişen Parametreler")]
	public List<int> triggerRequirementN;

	public List<int> spawnAmountX;

	public List<float> chanceX;

	public List<float> intervalT1;

	public List<float> intervalT2;

	public List<int> pairCount;

	public List<float> rewardMultiplier;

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

	public void ApplyRemoteAbilityOverride(MachineAbilityRemoteEntry remote)
	{
	}
}
