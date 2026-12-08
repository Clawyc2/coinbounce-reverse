using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("MachineAbility_Configs")]
[CreateAssetMenu(fileName = "MachineAbilityRemoteConfig", menuName = "CoinBounce/Remote Config/Machine Abilities")]
public sealed class MachineAbilityRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<MachineAbilityRemoteEntry> machines;
}
