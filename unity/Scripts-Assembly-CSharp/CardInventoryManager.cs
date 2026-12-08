using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CardInventoryManager : MonoBehaviour
{
	private const string MachineAbilityConfigsKey = "MachineAbility_Configs";

	private const string PadAbilityConfigsKey = "PadAbility_Configs";

	private const string SpecialCoinAbilityConfigsKey = "SpecialCoinAbility_Configs";

	[Header("Rarity Renk Ayarları")]
	[SerializeField]
	private Color commonColor;

	[SerializeField]
	private Color rareColor;

	[SerializeField]
	private Color epicColor;

	[SerializeField]
	private Color legendaryColor;

	[Header("Tüm Oyundaki Kart Tanımları")]
	[SerializeField]
	private List<BaseCardData> allCardDatabase;

	[Header("\ud83c\udfae INSPECTOR HİLE / TEST SİSTEMİ")]
	[Tooltip("Hile uygulamak istediğin kartın ScriptableObject verisini buraya sürükle.")]
	[SerializeField]
	private BaseCardData targetCheatCard;

	[Tooltip("Açılacak veya eklenecek kart miktarı (Unlock için en az 1 olmalı).")]
	[SerializeField]
	private int cheatAddAmount;

	[Tooltip("Kartın başlangıç seviyesi (Doğrudan seviye vermek istersen).")]
	[Range(1f, 20f)]
	[SerializeField]
	private int cheatSetLevel;

	private readonly Dictionary<string, BaseCardData> cardDatabaseDict;

	private readonly Dictionary<string, CardSaveEntry> playerInventory;

	[CompilerGenerated]
	private static Action m_CardsChanged;

	public static CardInventoryManager Instance { get; private set; }

	public IReadOnlyList<BaseCardData> AllCards => null;

	public static event Action CardsChanged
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

	private void Awake()
	{
	}

	private void InitializeDatabase()
	{
	}

	private void ApplyBaseCardOverrides(BaseCardData cardData, int rarityOverride, int isIapExclusiveOverride)
	{
	}

	private void ApplyRemoteAbilityOverrides()
	{
	}

	public Color GetRarityColor(CardRarity rarity)
	{
		return default;
	}

	public void AddCard(string cardId, int amount, bool fromReward = false)
	{
	}

	public bool HasAnyCardOfCategory(CardCategory category)
	{
		return false;
	}

	private static string RewardedCardKey(CardCategory category)
	{
		return null;
	}

	public bool HasUnequippedRewardedCard(CardCategory category)
	{
		return false;
	}

	public bool HasEnoughCardsForUpgrade(string cardId)
	{
		return false;
	}

	public bool CanUpgradeCard(string cardId)
	{
		return false;
	}

	public bool HasAnyUpgradableCard()
	{
		return false;
	}

	public bool HasUpgradableCard(CardCategory category)
	{
		return false;
	}

	public bool TryUpgradeCard(string cardId)
	{
		return false;
	}

	public CardSaveEntry GetCardState(string cardId)
	{
		return null;
	}

	public BaseCardData GetCardData(string cardId)
	{
		return null;
	}

	public List<CardSaveEntry> GetSaveData()
	{
		return null;
	}

	public void LoadSaveData(List<CardSaveEntry> savedEntries)
	{
	}

	public void Cheat_UnlockOrAddTargetCard()
	{
	}

	public void Cheat_SetTargetCardLevel()
	{
	}

	public void Cheat_UnlockAllCards()
	{
	}
}
