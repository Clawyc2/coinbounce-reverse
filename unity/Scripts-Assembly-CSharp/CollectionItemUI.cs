using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionItemUI : MonoBehaviour
{
	[Header("Kart Görsel Elemanları")]
	[SerializeField]
	private Button cardBodyButton;

	[SerializeField]
	private GameObject[] rarityOutlines;

	[SerializeField]
	private GameObject[] rarityBanners;

	[SerializeField]
	private Image bgImage;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private GameObject lockedIcon;

	[Header("İlerleme (Cards Progress Slider)")]
	[SerializeField]
	private Slider cardProgressSlider;

	[SerializeField]
	private TextMeshProUGUI progressText;

	[Header("Upgrade Vurgusu")]
	[Tooltip("Slider'in dolgu Image'i (boyanacak Image). Bos birakilirsa Fill Rect'in child'larinda aranir.")]
	[SerializeField]
	private Image upgradeReadyFillImage;

	[Tooltip("Kart sayisi yeterliyken dolgu bu renge boyanir.")]
	[SerializeField]
	private Color upgradeReadyFillColor;

	[Tooltip("Acik: ok/isik icin kart + gem yeterli olmali. Kapali: sadece kart sayisi yeterliyse gorunur.")]
	[SerializeField]
	private bool requireGemsForIcon;

	[Tooltip("Kart sayisi + gem yeterliyken gorunen yukari ok ikonu.")]
	[SerializeField]
	private GameObject upgradeIcon;

	[Tooltip("Kart sayisi + gem yeterliyken gorunen isik objesi.")]
	[SerializeField]
	private GameObject upgradeLight;

	[Tooltip("Opsiyonel: kart sayisi yeterliyken fill'e atanacak sprite (renk yerine/ile birlikte).")]
	[SerializeField]
	private Sprite upgradeReadyFillSprite;

	[Tooltip("Ok ikonunun yukari hareket mesafesi (UI birimi) ve bir yon suresi.")]
	[SerializeField]
	private float upgradeIconMoveDistance;

	[SerializeField]
	private float upgradeIconMoveDuration;

	private Image sliderFillImage;

	private Color sliderFillDefaultColor;

	private Sprite sliderFillDefaultSprite;

	private Tween upgradeIconTween;

	private bool upgradeIconAnimating;

	private bool upgradeIconBaseCaptured;

	private Vector2 upgradeIconBasePos;

	[Header("Ekipman & Yükseltme Butonları")]
	[SerializeField]
	private Button equipButton;

	[SerializeField]
	private GameObject selectedCheckmark;

	[SerializeField]
	private GameObject selectedButton;

	[Header("Renk Ayarları")]
	[SerializeField]
	private Color bgUnlockedColor;

	[SerializeField]
	private Color bgLockedColor;

	[Header("IAP Satın Alma (sadece isIapExclusive ve henüz açılmamış kartlar)")]
	[SerializeField]
	private GameObject iapBuyRoot;

	[SerializeField]
	private Button iapBuyButton;

	[SerializeField]
	private TextMeshProUGUI iapPriceText;

	private MarketController subscribedMarket;

	private BaseCardData currentCardData;

	private Action onStateChangedCallback;

	public void Setup(BaseCardData cardData, Action onStateChanged)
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

	private void UnsubscribeMarket()
	{
	}

	private void OnCardIapStateChanged()
	{
	}

	private void OnIapBuyClicked()
	{
	}

	private void OpenDetailPopup()
	{
	}

	private bool RefreshIapBuy(bool isUnlocked)
	{
		return false;
	}

	private void OnCardBodyClicked()
	{
	}

	public void RefreshUI()
	{
	}

	private void SetUpgradeVisuals(bool cardsReady, bool canUpgrade)
	{
	}

	private void SetUpgradeIconVisible(bool visible)
	{
	}

	private void OnEquipClicked()
	{
	}
}
