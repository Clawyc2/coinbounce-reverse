using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Mobsmile.IAP;
using Mobsmile.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarketController : MonoBehaviour
{
	[Serializable]
	public class GemPackButtonUI
	{
		public GemPackType packType;

		public Button buyButton;

		public TextMeshProUGUI gemAmountText;

		public TextMeshProUGUI priceText;
	}

	[Serializable]
	public class NoAdsProductConfig
	{
		[Tooltip("Bu ürünün eşleneceği store ürün id'si (Mobsmile.IAP.IapProduct, NonConsumable, NoAds item'ı verir). iapProduct.Id ile aynı olmalı.")]
		public string iapProductId;

		[Tooltip("Store'dan gerçek lokalize fiyat gelene kadar placeholder olarak kullanılır.")]
		public string priceText;

		[Tooltip("Bu ürünün asıl IapProduct asset'i. Reklam kaldırma hakkı (NoAds item) zaten SDK tarafından buradaki _grants üzerinden envantere yazılır - ayrıca bir şey yapmaya gerek yok. Aynı _grants listesindeki DİĞER (stackable, ör. gem) grant'ler o yoldan oyuncuya ULAŞMAZ (bkz. GemDeliveryReceiver.Receive, kasıtlı olarak no-op), bu yüzden satın alma başarılı olunca buradan okunup GameManager'a ayrıca veriliyor - bkz. GrantExtraGrants.")]
		public IapProduct iapProduct;
	}

	[Serializable]
	public class NoAdsButtonUI
	{
		[Tooltip("Karşılık geldiği NoAdsProductConfig.iapProductId.")]
		public string iapProductId;

		[Tooltip("Bu ürünün kartı/satırı. Reklam kaldırma ürünlerinden HERHANGİ biri sahip olununca (removeAds ya da removeAdsBundle, hangisi olursa) TÜMÜ bu şekilde gizlenir.")]
		public GameObject root;

		public Button buyButton;

		public TextMeshProUGUI priceText;
	}

	[Serializable]
	public class BundleButtonUI
	{
		public BundleType bundleType;

		[Tooltip("Bu bundle'ın kartı/satırı. Bu bundle satın alınınca SADECE bu gizlenir (removeAds'in aksine, diğer bundle'ları etkilemez).")]
		public GameObject root;

		public Button buyButton;

		public TextMeshProUGUI priceText;
	}

	[Serializable]
	public class CardIapConfig
	{
		[Tooltip("Satın alınınca açılacak kartın cardId'si (BaseCardData.cardId).")]
		public string cardId;

		[Tooltip("Eşleşen IapProduct.Id (NonConsumable).")]
		public string iapProductId;

		[Tooltip("Store'dan gerçek lokalize fiyat gelene kadar placeholder olarak kullanılır.")]
		public string priceText;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MarketController _003C_003E4__this;

		public GemPackConfig config;

		private UniTask<PurchaseFlowResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseBundleAsync_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MarketController _003C_003E4__this;

		public BundleConfig config;

		private UniTask<PurchaseFlowResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseCardAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MarketController _003C_003E4__this;

		public CardIapConfig config;

		private UniTask<PurchaseFlowResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPurchaseNoAdsAsync_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public MarketController _003C_003E4__this;

		public string iapProductId;

		private UniTask<PurchaseFlowResult>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string RemoteConfigsKey = "Market_Gem_Configs";

	[CompilerGenerated]
	private Action m_NoAdsChanged;

	[Header("UI Gem Paketi Buton Bağlantıları")]
	[SerializeField]
	private List<GemPackButtonUI> gemPackButtonUIList;

	[Header("Gem Paketi Yapılandırmaları (6 Paket)")]
	[SerializeField]
	private List<GemPackConfig> gemPackConfigs;

	[Header("Reklam Kaldırma (Test, NonConsumable)")]
	[SerializeField]
	private List<NoAdsProductConfig> noAdsProductConfigs;

	[SerializeField]
	private List<NoAdsButtonUI> noAdsButtonUIList;

	[Header("Offer Paneli")]
	[Tooltip("Tüm 'offer' (şu an için: reklam kaldırma ürünleri) butonları gösterilecek offer paneli. Gösterilecek hiçbir offer kalmadığında (hepsi zaten alınmışsa ya da hiç offer yapılandırılmamışsa) bu panel tamamen kapatılır.")]
	[SerializeField]
	private GameObject offersPanel;

	[Header("Bundle Yapılandırmaları (4 Bundle, NonConsumable)")]
	[SerializeField]
	private List<BundleConfig> bundleConfigs;

	[Header("UI Bundle Buton Bağlantıları")]
	[SerializeField]
	private List<BundleButtonUI> bundleButtonUIList;

	[Header("Bundles Paneli")]
	[Tooltip("4 bundle'ın parenti. Dördü de satın alınmışsa tamamen kapatılır.")]
	[SerializeField]
	private GameObject bundlesPanel;

	[Tooltip("Bundles paneli bu stage index'ine (0 tabanli; 2 = Level 3) kadar gizli kalir. Shop Level 2'de acilir, orada sadece gem paketleri + No Ads/No Ads Bundle gorunur.")]
	[SerializeField]
	private int bundlesUnlockStageIndex;

	[Header("IAP-Exclusive Kartlar (Collection, NonConsumable)")]
	[SerializeField]
	private List<CardIapConfig> cardIapConfigs;

	[CompilerGenerated]
	private Action m_CardIapStateChanged;

	[Header("IAP")]
	[SerializeField]
	private IapChannel _channel;

	[Tooltip("Gem ItemDefinition'ı (Assets/Mobsmile/ScriptableObjects/Inventory/Items/Gem.asset). NoAdsProductConfig.iapProduct'ın _grants listesindeki hangi grant'in 'gem' olduğunu tanımak için kullanılır - bkz. GrantExtraGrants.")]
	[SerializeField]
	private ItemDefinition gemItem;

	private Dictionary<GemPackType, GemPackConfig> gemPackConfigDict;

	private Dictionary<string, NoAdsProductConfig> noAdsProductConfigDict;

	private Dictionary<BundleType, BundleConfig> bundleConfigDict;

	private Dictionary<string, CardIapConfig> cardIapConfigDict;

	private PurchaseFlow _flow;

	private bool _flowBound;

	private bool _permanentStatBoostsApplied;

	private bool _legacyOwnershipChecked;

	private bool _speedStatActive;

	private bool _saveLoaded;

	private bool _speedBuffEnabled;

	private bool _speedBuffOwned;

	[CompilerGenerated]
	private Action<bool> m_SpeedBuffStateChanged;

	public const float PermanentSpeedTimeScale = 2f;

	public static MarketController Instance { get; private set; }

	public bool IsSpeedBuffActive => false;

	public event Action NoAdsChanged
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

	public event Action CardIapStateChanged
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

	public event Action<bool> SpeedBuffStateChanged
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

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void Bind(PurchaseFlow flow)
	{
	}

	private void Unbind()
	{
	}

	private void OnPurchaseFlowChanged(PurchaseFlow flow)
	{
	}

	private void OnProductsChanged()
	{
	}

	public void DebugNotifyNoAdsChanged()
	{
	}

	public void DebugRevokeNoAdsPurchases()
	{
	}

	private void OnEntitlementsChanged()
	{
	}

	private void InitializeDictionary()
	{
	}

	public void InitializeGemMarketUI()
	{
	}

	private void RefreshPrices()
	{
	}

	public void BuyGemPackByName(string packTypeName)
	{
	}

	public void BuyGemPack(GemPackType packType)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseAsync_003Ed__59))]
	private UniTaskVoid PurchaseAsync(GemPackConfig config)
	{
		return default;
	}

	private void GrantPurchaseRewards(GemPackConfig config)
	{
	}

	private List<RewardItem> ResolveRewards(GemPackConfig config)
	{
		return null;
	}

	private long GetDisplayGemAmount(GemPackConfig config)
	{
		return 0L;
	}

	public GemPackConfig GetGemPackConfig(GemPackType packType)
	{
		return null;
	}

	public void InitializeNoAdsUI()
	{
	}

	private void RefreshNoAdsUI()
	{
	}

	public bool HasRemovedAds()
	{
		return false;
	}

	public void BuyNoAdsProduct(string iapProductId)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseNoAdsAsync_003Ed__68))]
	private UniTaskVoid PurchaseNoAdsAsync(string iapProductId)
	{
		return default;
	}

	private void GrantExtraGrants(string iapProductId)
	{
	}

	public bool HasCardIapProduct(string cardId)
	{
		return false;
	}

	public string GetCardPriceText(string cardId)
	{
		return null;
	}

	public void BuyCard(string cardId)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseCardAsync_003Ed__73))]
	private UniTaskVoid PurchaseCardAsync(CardIapConfig config)
	{
		return default;
	}

	private void UnlockCard(string cardId)
	{
	}

	private void RestoreOwnedCards()
	{
	}

	public void InitializeBundleUI()
	{
	}

	private void RefreshBundleUI()
	{
	}

	public void RefreshShopSectionVisibility()
	{
	}

	public void BuyBundle(BundleType bundleType)
	{
	}

	[AsyncStateMachine(typeof(_003CPurchaseBundleAsync_003Ed__80))]
	private UniTaskVoid PurchaseBundleAsync(BundleConfig config)
	{
		return default;
	}

	private void GrantBundleRewards(BundleConfig config)
	{
	}

	public BundleConfig GetBundleConfig(BundleType bundleType)
	{
		return null;
	}

	public bool HasPermanentSpeedBoost()
	{
		return false;
	}

	public void ToggleSpeedBuff()
	{
	}

	public void SetSpeedBuffEnabled(bool enabled)
	{
	}

	private void SetProductionSpeedStatActive(bool active)
	{
	}

	private void ApplyPermanentStatBoostsOnce()
	{
	}

	private void ActivatePermanentSpeed()
	{
	}

	private void Update()
	{
	}

	private void MigrateLegacyBundleOwnership()
	{
	}

	public void CaptureSaveState(SaveData data)
	{
	}

	public void InitializeFromLoad(SaveData data)
	{
	}

	public void OnSaveLoaded()
	{
	}
}
