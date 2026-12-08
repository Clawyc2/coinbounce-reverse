using System;
using System.Collections.Generic;
using UnityEngine;

public class RewardManager : MonoBehaviour
{
	[Serializable]
	public struct RewardDisplayData
	{
		public RewardType type;

		public Sprite defaultIcon;

		public string displayName;
	}

	[Header("\ufffdd\ufffdl G\ufffdrselleri ve Bilgileri (Merkezi Set)")]
	[SerializeField]
	private List<RewardDisplayData> rewardDisplayList;

	private Dictionary<RewardType, RewardDisplayData> displayDataDict;

	public const string MilestoneSource = "milestone_progress";

	public static RewardManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void InitializeDictionary()
	{
	}

	public Sprite GetRewardIcon(RewardType type)
	{
		return null;
	}

	public Sprite GetRewardIcon(RewardItem rewardItem)
	{
		return null;
	}

	public Sprite GetRewardDisplayIcon(RewardItem rewardItem, bool revealed)
	{
		return null;
	}

	public static bool UsesPackPopup(RewardItem reward)
	{
		return false;
	}

	public string GetRewardName(RewardType type)
	{
		return null;
	}

	public static bool IsTutorialRewardSource(string source)
	{
		return false;
	}

	public void GiveReward(RewardItem reward, string source = "general", Transform flyOrigin = null, Vector3? flyWorldOrigin = null)
	{
	}

	private void GiveItemReward(RewardItem reward, Transform flyOrigin, string source)
	{
	}

	public void GiveRewardWithPopup(RewardItem reward, string source, Transform flyOrigin, Action onComplete)
	{
	}

	private void FinishPopupReward(RewardItem reward, string source, Action onComplete)
	{
	}

	private BaseCardData ResolveItemCard(RewardItem reward)
	{
		return null;
	}

	public void GiveReward(RewardType type, long amount = 1L, string source = "general")
	{
	}
}
