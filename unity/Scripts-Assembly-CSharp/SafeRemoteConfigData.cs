using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Safe_Configs")]
[CreateAssetMenu(fileName = "SafeRemoteConfig", menuName = "CoinBounce/Remote Config/Safe")]
public sealed class SafeRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private int requiredHits;

	[SerializeField]
	private float spawnIntervalSeconds;

	[SerializeField]
	private float hitCooldownSeconds;

	[SerializeField]
	private float addCoinScatterForce;

	[SerializeField]
	private List<SafeRewardEntry> rewards;
}
