using System.Collections.Generic;
using Mobsmile.Firebase.RemoteConfig;
using UnityEngine;

[RemoteConfigKey("Milestone_Configs")]
[CreateAssetMenu(fileName = "MilestoneRemoteConfig", menuName = "CoinBounce/Remote Config/Milestones")]
public sealed class MilestoneRemoteConfigData : RemoteConfigObject
{
	[SerializeField]
	private List<StageMilestoneGroup> stages;
}
