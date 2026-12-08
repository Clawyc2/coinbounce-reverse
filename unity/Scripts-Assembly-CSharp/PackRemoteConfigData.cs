using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Pack_Configs")]
[CreateAssetMenu(fileName = "PackRemoteConfig", menuName = "CoinBounce/Remote Config/Packs")]
public sealed class PackRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<PackRemoteConfigEntry> packs;
}
