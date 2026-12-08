using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardDetailPopupUI : MonoBehaviour
{
	[Header("Popup Konteynırları")]
	[SerializeField]
	private GameObject popupBg;

	[SerializeField]
	private CanvasGroup bgCanvasGroup;

	[SerializeField]
	private Transform windowPanel;

	[Header("Kart Görsel Elemanları")]
	[SerializeField]
	private Image cardIconImage;

	[SerializeField]
	private GameObject[] rarityBackgrounds;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[Header("İlerleme (Slider)")]
	[SerializeField]
	private Slider cardProgressSlider;

	[SerializeField]
	private TextMeshProUGUI progressText;

	[Header("Ekipman Butonu")]
	[SerializeField]
	private Button equipButton;

	[SerializeField]
	private GameObject selectedOverlay;

	[Header("Yükseltme Butonu")]
	[SerializeField]
	private Button upgradeButton;

	[SerializeField]
	private TextMeshProUGUI upgradeCostText;

	[SerializeField]
	private GameObject upgradeButtonActiveBg;

	[SerializeField]
	private GameObject upgradeButtonInactiveBg;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private AudioClip upgradeSound;

	[Header("IAP Satın Alma (kilitli + isIapExclusive kartlar için)")]
	[SerializeField]
	private Button purchaseButton;

	[SerializeField]
	private TextMeshProUGUI purchasePriceText;

	private BaseCardData currentCardData;

	private MarketController subscribedMarket;

	public static CardDetailPopupUI Instance { get; private set; }

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SubscribeMarket()
	{
	}

	private void OnCardIapStateChanged()
	{
	}

	private bool IsIapOffer(bool isUnlocked)
	{
		return false;
	}

	private void OnPurchaseClicked()
	{
	}

	public void OpenPopup(BaseCardData cardData)
	{
	}

	public void RefreshUI()
	{
	}

	private void OnEquipClicked()
	{
	}

	private void OnUpgradeClicked()
	{
	}

	public void ClosePopup()
	{
	}
}
