using System.Collections.Generic;
using UnityEngine;

public class MilestoneRewardManager : MonoBehaviour
{
	private const int LoopWindowSize = 5;

	private const string RemoteConfigsKey = "Milestone_Configs";

	[Header("Seviye \ufffdd\ufffdl Yap\ufffdland\ufffdrmalar\ufffd (\ufffdrn: 5'li Liste)")]
	[SerializeField]
	private List<StageMilestoneGroup> stageMilestoneList;

	public static MilestoneRewardManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void ApplyRemoteConfigOverrides()
	{
	}

	public List<MilestoneData> GetMilestonesForStage(int stageIndex)
	{
		return null;
	}
}
