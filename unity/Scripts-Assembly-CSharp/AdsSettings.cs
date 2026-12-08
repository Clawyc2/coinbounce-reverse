using System;

[Serializable]
public class AdsSettings
{
	public const string RemoteConfigsKey = "Ads_Configs";

	public bool bannerEnabled;

	public int bannerFirstStage;

	public bool interstitialEnabled;

	public int interstitialFirstStage;

	public float firstIntervalSeconds;

	public float intervalSeconds;

	public bool resetAfterRewarded;

	public float intervalAfterRewardedSeconds;

	public float minIntervalAfterAttemptStartSeconds;

	public float minIntervalAfterLaunchSeconds;
}
