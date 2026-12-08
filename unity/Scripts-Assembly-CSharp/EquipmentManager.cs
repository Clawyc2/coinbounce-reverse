using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
	[Header("Slots")]
	[SerializeField]
	private string[] specialCoinSlots;

	[SerializeField]
	private string equippedPadModeId;

	[SerializeField]
	private string equippedMachineId;

	[Header("Slot Kilitleri (Slot 1 başlangıçta açık, diğerleri Gem ile açılır)")]
	[Tooltip("Index = slot index. Slot 0 için değer kullanılmaz. Remote Config 'Economy_Configs' ile ezilir.")]
	[SerializeField]
	private long[] slotGemPrices;

	private const string EconomyConfigsKey = "Economy_Configs";

	[CompilerGenerated]
	private Action m_OnCoinSlotsChanged;

	public static EquipmentManager Instance { get; private set; }

	public int UnlockedCoinSlotCount { get; private set; }

	public event Action OnCoinSlotsChanged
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

	private void ApplyRemoteOverrides()
	{
	}

	public bool IsCoinSlotUnlocked(int index)
	{
		return false;
	}

	public bool CanPurchaseCoinSlot(int index)
	{
		return false;
	}

	public long GetCoinSlotPrice(int index)
	{
		return 0L;
	}

	public bool TryPurchaseCoinSlot(int index)
	{
		return false;
	}

	public void EquipSingleType(BaseCardData data)
	{
	}

	public bool HasEmptyCoinSlot(out int index)
	{
		index = default;
		return false;
	}

	public void EquipCoinToSlot(string cardId, int slotIndex)
	{
	}

	public void UnequipCoin(string cardId)
	{
	}

	public bool IsEquipped(string cardId)
	{
		return false;
	}

	public string GetCoinInSlot(int index)
	{
		return null;
	}

	public string GetEquippedPadId()
	{
		return null;
	}

	public string GetEquippedMachineId()
	{
		return null;
	}

	public string[] GetSpecialCoinSlotsSaveData()
	{
		return null;
	}

	public void LoadSaveData(string[] coinSlots, string padId, string machineId, int unlockedSlotCount)
	{
	}
}
