using System;
using System.Collections.Generic;

[Serializable]
public class SafeSettings
{
	public const string RemoteConfigsKey = "Safe_Configs";

	public int requiredHits;

	public float spawnIntervalSeconds;

	public float hitCooldownSeconds;

	public float addCoinScatterForce;

	public List<SafeRewardEntry> rewards;

	public SafeSettings Clone()
	{
		return null;
	}
}
