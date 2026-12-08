using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Levels_Configs")]
[CreateAssetMenu(fileName = "LevelsRemoteConfig", menuName = "CoinBounce/Remote Config/Levels")]
public sealed class LevelsRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<LevelConfig> levels;

	[SerializeField]
	private List<int> loopLevels;
}
