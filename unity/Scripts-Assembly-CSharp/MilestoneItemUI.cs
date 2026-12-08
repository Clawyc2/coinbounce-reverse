using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MilestoneItemUI : MonoBehaviour
{
	[SerializeField]
	private Image rewardIconHolder;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private Image checkmarkImage;

	[SerializeField]
	private GameObject unclaimedBg;

	[SerializeField]
	private TMP_Text text_RewardAmount;

	[SerializeField]
	private Color color_NotCompleted;

	[SerializeField]
	private Color color_CanClaim;

	[SerializeField]
	private Color color_Completed;

	[CompilerGenerated]
	private Action<MilestoneItemUI> m_OnClicked;

	private const float ClaimPopScale = 1.35f;

	private Vector3 baseScale;

	private bool hasBaseScale;

	public MilestoneData Data { get; private set; }

	public bool IsClaimed { get; private set; }

	public bool IsAvailableToClaim { get; private set; }

	public int Index { get; private set; }

	public Transform FlyOrigin => null;

	public event Action<MilestoneItemUI> OnClicked
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Setup(MilestoneData data, int index)
	{
	}

	private void ShowReward(bool revealed)
	{
	}

	public void SetAlreadyClaimed()
	{
	}

	public void SetAvailableToClaim()
	{
	}

	public void MarkAsClaimed()
	{
	}

	private void PlayClaimAnimation()
	{
	}
}
