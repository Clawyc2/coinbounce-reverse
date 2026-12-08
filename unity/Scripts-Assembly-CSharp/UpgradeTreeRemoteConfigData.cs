using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("UpgradeTree_Configs")]
[CreateAssetMenu(fileName = "UpgradeTreeRemoteConfig", menuName = "CoinBounce/Remote Config/Upgrade Tree")]
public sealed class UpgradeTreeRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<BranchGroup> branches;
}
