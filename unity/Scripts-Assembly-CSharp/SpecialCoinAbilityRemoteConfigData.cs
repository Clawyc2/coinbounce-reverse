using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("SpecialCoinAbility_Configs")]
[CreateAssetMenu(fileName = "SpecialCoinAbilityRemoteConfig", menuName = "CoinBounce/Remote Config/Special Coin Abilities")]
public sealed class SpecialCoinAbilityRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<SpecialCoinAbilityRemoteEntry> coins;
}
