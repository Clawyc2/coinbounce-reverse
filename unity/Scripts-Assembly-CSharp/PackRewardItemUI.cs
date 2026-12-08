using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackRewardItemUI : MonoBehaviour
{
	[Header("UI Elemanlar\ufffd")]
	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI countText;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[Header("Rarity Backgrounds (0: Common, 1: Rare, 2: Epic, 3: Legendary)")]
	[SerializeField]
	private GameObject[] rarityBgs;

	[Header("Rarity Titles (0: Common, 1: Rare, 2: Epic, 3: Legendary)")]
	[SerializeField]
	private GameObject[] cardTitleObjects;

	public void SetupCard(BaseCardData card, int count, float spawnScale = 1f, bool isSummaryMode = false)
	{
	}

	public void SetupGem(int gemAmount, Sprite gemSprite, float spawnScale = 1f)
	{
	}

	private void SetRarityBackground(int index)
	{
	}

	private void HideAllTitles()
	{
	}

	private void ShowTitleForRarity(int index)
	{
	}

	private void AnimateSpawn(float targetScale = 1f, bool showTitle = false, int rarityIndex = 0)
	{
	}
}
