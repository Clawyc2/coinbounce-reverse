using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Market_Gem_Configs")]
[CreateAssetMenu(fileName = "MarketGemRemoteConfig", menuName = "CoinBounce/Remote Config/Market Gems")]
public sealed class MarketGemRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<MarketGemPackRewardsEntry> packs;
}
