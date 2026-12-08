using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public class BannerAdController : MonoBehaviour
{
	[Header("Referanslar")]
	[SerializeField]
	private RectTransform navBar;

	[SerializeField]
	private Canvas canvas;

	[Tooltip("Banner varken NavBar'in yukseldigi kadar yukari kayan objeler (AddCoin, Merge, AddPad butonlari ya da ortak parent'lari). Banner yoksa oldugu yerde kalir.")]
	[SerializeField]
	private RectTransform[] shiftWithNavBar;

	[Header("NavBar Yuksekligi (Canvas birimi)")]
	[SerializeField]
	private float baseNavBarHeight;

	[Tooltip("Cihazda banner yuksekligi dp'den Canvas birimine cevrilir; editorde bu deger kullanilir.")]
	[SerializeField]
	private float editorBannerHeight;

	[Tooltip("Banner gorunurken NavBar ile banner arasinda acilacak ekstra bosluk (Canvas birimi). Banner yoksa eklenmez.")]
	[SerializeField]
	private float bannerGap;

	[Header("Banner Boyutu (dp)")]
	[SerializeField]
	private float phoneBannerDp;

	[SerializeField]
	private float tabletBannerDp;

	[Header("Animasyon")]
	[SerializeField]
	private float resizeSpeed;

	[Header("Editor")]
	[Tooltip("Sadece editor: kapaliysa banner gosterilmez ve NavBar base yukseklikte kalir; aciksa gosterilir (servis yoksa simule edilir). Build'de etkisi yok.")]
	[SerializeField]
	private bool previewBannerInEditor;

	[SerializeField]
	[HideInInspector]
	private float _appliedShift;

	[Header("Banner Yeniden Konumlandirma")]
	[Tooltip("MAX banner'i bazen (tam ekran reklam kapaninca, uygulamaya donunce, sistem cubuklari degisince) eski alt inset ile yukarida kaliyor; bu sure sonra konum yeniden uygulanir (sn).")]
	[SerializeField]
	private float repositionDelay;

	[Header("Banner Arka Plani")]
	[Tooltip("Acik ise banner arka plani NavBar'in Graphic (Image) rengiyle doldurulur; kapali ise asagidaki renk kullanilir.")]
	[SerializeField]
	private bool useNavBarColor;

	[SerializeField]
	private Color bannerBackgroundColor;

	private float _currentHeight;

	private bool _bannerVisible;

	private bool _wasShowingFullscreenAd;

	private float _repositionAt;

	private Rect _lastSafeArea;

	private Vector2Int _lastScreenSize;

	private bool _initialized;

	private bool _started;

	private bool AllowedInThisBuild => false;

	private bool SimulateInEditor => false;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void Subscribe()
	{
	}

	private void OnDisable()
	{
	}

	private void OnValidate()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	private void WatchBannerLayoutTriggers()
	{
	}

	private void ScheduleReposition()
	{
	}

	private void RepositionBanner()
	{
	}

	private void ApplyBannerBackground(string adUnitId)
	{
	}

	public void Refresh()
	{
	}

	private bool ShouldShow()
	{
		return false;
	}

	private float GetBannerHeight()
	{
		return 0f;
	}

	private void ApplyImmediate()
	{
	}

	private void SetNavBarHeight(float height)
	{
	}

	private void ApplyShift(float shift)
	{
	}
}
