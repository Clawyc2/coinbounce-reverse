using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("PadAbility_Configs")]
[CreateAssetMenu(fileName = "PadAbilityRemoteConfig", menuName = "CoinBounce/Remote Config/Pad Abilities")]
public sealed class PadAbilityRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<PadAbilityRemoteEntry> pads;
}
