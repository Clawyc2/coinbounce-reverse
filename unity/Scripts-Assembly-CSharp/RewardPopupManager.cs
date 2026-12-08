using UnityEngine;

public class RewardPopupManager : MonoBehaviour
{
	private const string EconomyConfigsKey = "Economy_Configs";

	[Header("Zamanlama (Remote Config: Economy_Configs ile override edilebilir)")]
	public float rewardPopupIntervalSeconds;

	[Tooltip("Yeni oyunda ilk teklifin gelecegi sure (sn). Sonraki teklifler rewardPopupIntervalSeconds ile gelir.")]
	public float firstPopupDelaySeconds;

	public float speedBonusDurationSeconds;

	public float cashBonusDurationSeconds;

	[Tooltip("Save'den yuklenen kalan sure bu degerden dusukse (orn. uzun sure oyun disinda kalindiysa) bu taban deger kullanilir.")]
	public float minimumTimerOnLoad;

	[Tooltip("Herhangi bir rewarded reklam izlendikten sonra teklif en erken bu kadar sn sonra gosterilir (sayacta daha fazlasi varsa korunur).")]
	public float minDelayAfterRewardedSeconds;

	[Tooltip("Interstitial gosterildikten sonra teklif en erken bu kadar sn sonra gosterilir (sayacta daha fazlasi varsa korunur).")]
	public float minDelayAfterInterstitialSeconds;

	[Header("Bonus Buyuklukleri")]
	[Tooltip("x2 speed aktifken Time.timeScale bu degere cekilir.")]
	public float speedBonusTimeScale;

	[Tooltip("StatType.ProductionSpeedMultiplier'a eklenen yuzde (100 = x2 uretim hizi).")]
	public float speedBonusProductionBonusPercent;

	[Tooltip("StatType.PadPayoutMultiplier'a eklenen yuzde (100 = x2 pad odemesi).")]
	public float cashBonusPayoutBonusPercent;

	[Header("UI Referanslari")]
	public RewardPopupUI popupUI;

	public RewardBonusSliderUI speedIndicator;

	public RewardBonusSliderUI cashIndicator;

	private float nextPopupTimer;

	private bool nextBonusIsSpeed;

	private bool popupPendingDisplay;

	private bool popupIsOpen;

	private bool skipNextFrame;

	private RewardBonusType? activeBonusType;

	private float activeBonusRemaining;

	private float activeBonusDuration;

	public static RewardPopupManager Instance { get; private set; }

	public bool IsPopupOpen => false;

	public bool IsSpeedBonusActive => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SubscribeToTabChanges()
	{
	}

	private void HandleTabChanged(TabManager.Tab tab)
	{
	}

	private void ApplyRemoteOverrides()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	public void InitializeFresh()
	{
	}

	public void InitializeFromLoad(SaveData data)
	{
	}

	public void CaptureSaveState(SaveData data)
	{
	}

	private void Update()
	{
	}

	private void TryShowPendingPopup()
	{
	}

	public void DismissForTutorial()
	{
	}

	private void DismissAndRequeue()
	{
	}

	public void NotifyRewardedWatched()
	{
	}

	public void NotifyInterstitialShown()
	{
	}

	private void RaiseTimer(float minimumSeconds)
	{
	}

	private bool IsOnPlayTab()
	{
		return false;
	}

	public void OnPopupClosed()
	{
	}

	public void OnBonusGranted(RewardBonusType type)
	{
	}

	public void GrantBonus(RewardBonusType type)
	{
	}

	public bool GrantSpeedBonus(float durationSeconds)
	{
		return false;
	}

	private void ActivateBonus(RewardBonusType type, float? durationOverride = null)
	{
	}

	private void TickActiveBonus()
	{
	}

	private void EndActiveBonus()
	{
	}
}
