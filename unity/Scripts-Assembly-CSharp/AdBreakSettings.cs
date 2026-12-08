using System;

[Serializable]
public class AdBreakSettings
{
	public const string RemoteConfigsKey = "Ad_Break_Configs";

	public float countdownSeconds;

	public float sceneOpenDelaySeconds;

	public float settleDelaySeconds;

	public float[] rewardIncomeSeconds;

	public float minRewardStageGoalPercent;

	public long minRewardFlat;
}
