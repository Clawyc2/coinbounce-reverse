using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollectionPanelUI : MonoBehaviour
{
	[Header("Sekme Butonları & Görselleri")]
	[SerializeField]
	private Button machinesTabButton;

	[SerializeField]
	private Button specialCoinsTabButton;

	[SerializeField]
	private Button padModesTabButton;

	[Header("3 Ayrı Layout Group (Content) Konteynırı")]
	[SerializeField]
	private Transform machinesContentParent;

	[SerializeField]
	private Transform machinesContent;

	[SerializeField]
	private Transform coinsContentParent;

	[SerializeField]
	private Transform coinsContent;

	[SerializeField]
	private Transform padsContentParent;

	[SerializeField]
	private Transform padsContent;

	[Header("Sekme Upgrade Ikonlari (kategoride upgrade edilebilir kart varsa gorunur)")]
	[SerializeField]
	private GameObject machinesTabUpgradeIcon;

	[SerializeField]
	private GameObject coinsTabUpgradeIcon;

	[SerializeField]
	private GameObject padsTabUpgradeIcon;

	[Header("Prefab")]
	[SerializeField]
	private GameObject collectionItemPrefab;

	[Header("Kart Veritabanları")]
	[SerializeField]
	private List<MachineCardData> machineDatabase;

	[SerializeField]
	private List<SpecialCoinData> coinDatabase;

	[SerializeField]
	private List<PadModeData> padDatabase;

	[Header("Bottom Slots Bar (Special Coins İçin)")]
	[SerializeField]
	private GameObject bottomBarObj;

	[SerializeField]
	private EquippedSlotUI[] coinSlots;

	private readonly List<CollectionItemUI> spawnedMachineItems;

	private readonly List<CollectionItemUI> spawnedCoinItems;

	private readonly List<CollectionItemUI> spawnedPadItems;

	private CardCategory currentCategory;

	private string cardPendingSwap;

	private bool isSwapMode;

	private int swapModeEnteredFrame;

	public static CollectionPanelUI Instance { get; private set; }

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void OnTabChanged(TabManager.Tab tab)
	{
	}

	private void ResetScrollPositions()
	{
	}

	private static void ResetScroll(Transform contentParent)
	{
	}

	private void InitializeAllCollectionItems()
	{
	}

	public void SwitchCategory(CardCategory category)
	{
	}

	public void ShowMachinesTab()
	{
	}

	public void ShowSpecialCoinsTab()
	{
	}

	public void ShowPadModesTab()
	{
	}

	public void OpenCardDetails(string cardId)
	{
	}

	private void UpdateTabButtonColors()
	{
	}

	public bool RequestEquip(BaseCardData data)
	{
		return false;
	}

	private void Update()
	{
	}

	private bool IsPointerOverAnyCoinSlot()
	{
		return false;
	}

	private void EnterSwapMode(string newCardId)
	{
	}

	public void OnSlotSelectedForSwap(int slotIndex)
	{
	}

	private void CancelSwapMode()
	{
	}

	private void OnItemStateChanged()
	{
	}

	private void OnGemsChanged(long _)
	{
	}

	private void RefreshTabUpgradeIcons()
	{
	}

	public void RefreshAllUIState()
	{
	}
}
