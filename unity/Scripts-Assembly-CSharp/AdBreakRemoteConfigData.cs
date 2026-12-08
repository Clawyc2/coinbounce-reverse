using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Ad_Break_Configs")]
[CreateAssetMenu(fileName = "AdBreakRemoteConfig", menuName = "CoinBounce/Remote Config/Ad Break")]
public sealed class AdBreakRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private float countdownSeconds;

	[SerializeField]
	private float sceneOpenDelaySeconds;

	[SerializeField]
	private float settleDelaySeconds;

	[SerializeField]
	private float[] rewardIncomeSeconds;

	[SerializeField]
	private float minRewardStageGoalPercent;

	[SerializeField]
	private long minRewardFlat;
}
