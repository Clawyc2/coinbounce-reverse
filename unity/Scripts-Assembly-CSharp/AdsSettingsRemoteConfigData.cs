using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Ads_Configs")]
[CreateAssetMenu(fileName = "AdsSettingsRemoteConfig", menuName = "CoinBounce/Remote Config/Ads Settings")]
public sealed class AdsSettingsRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private bool bannerEnabled;

	[SerializeField]
	private int bannerFirstStage;

	[SerializeField]
	private bool interstitialEnabled;

	[SerializeField]
	private int interstitialFirstStage;

	[SerializeField]
	private float firstIntervalSeconds;

	[SerializeField]
	private float intervalSeconds;

	[SerializeField]
	private bool resetAfterRewarded;

	[SerializeField]
	private float intervalAfterRewardedSeconds;

	[SerializeField]
	private float minIntervalAfterAttemptStartSeconds;

	[SerializeField]
	private float minIntervalAfterLaunchSeconds;
}
