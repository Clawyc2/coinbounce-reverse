using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class UpgradeNodeData
{
	[Header("Stat Etkisi")]
	public StatType targetStat;

	public float bonusValue;

	public bool isPercentage;

	[Header("Ekonomi")]
	[FormerlySerializedAs("gemCost")]
	public long upgradePointCost;
}
