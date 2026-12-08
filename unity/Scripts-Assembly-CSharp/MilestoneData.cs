using System;
using UnityEngine;

[Serializable]
public class MilestoneData
{
	[Range(0.05f, 1f)]
	public float targetPercentage;

	public RewardItem reward;
}
