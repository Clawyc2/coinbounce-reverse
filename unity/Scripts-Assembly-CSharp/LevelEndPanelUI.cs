using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelEndPanelUI : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEndPanelUI _003C_003E4__this;

		public int levelNumber;

		public RewardItem reward;

		public CancellationToken ct;

		private UniTask.Awaiter _003C_003Eu__1;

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

	[SerializeField]
	private GameObject root;

	[Tooltip("Opsiyonel: fade-in/out icin.")]
	[SerializeField]
	private CanvasGroup canvasGroup;

	[Tooltip("Opsiyonel: acilirken pop animasyonu alan icerik (panel govdesi).")]
	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[Tooltip("Odul yoksa gizlenir.")]
	[SerializeField]
	private GameObject rewardSection;

	[SerializeField]
	private Image rewardIcon;

	[SerializeField]
	private TextMeshProUGUI rewardAmountText;

	[Tooltip("Panelin 'Next Level' butonu: basilinca odul verilir, sonraki seviye yuklenir, panel kapanir.")]
	[SerializeField]
	private Button continueButton;

	[Header("Zamanlama (sn)")]
	[SerializeField]
	private float openDuration;

	[Tooltip("Odul verildikten sonra (ucus animasyonu icin) seviye gecisine kadar beklenen sure.")]
	public float rewardFlyDuration;

	[Tooltip("continueButton atanmamissa, panel acildiktan sonra otomatik ilerleme suresi.")]
	[SerializeField]
	private float autoContinueSeconds;

	[Header("Ses")]
	[Tooltip("Level Complete paneli acilirken calinan SFX.")]
	[SerializeField]
	private AudioClip levelEndClip;

	[Range(0f, 1f)]
	[SerializeField]
	private float levelEndClipVolume;

	private bool continuePressed;

	private bool initialized;

	private bool paused;

	private float timeScaleBeforePause;

	[Tooltip("Coin yagmurunda kullanilacak coin prefab'i (Coin.coinModels). Bos birakilirsa GameManager.coinPrefab kullanilir.")]
	[SerializeField]
	private GameObject coinRainPrefab;

	[SerializeField]
	private CoinRainSettings coinRainSettings;

	private CoinRain coinRain;

	public static bool IsOpen { get; private set; }

	public Transform RewardFlyOrigin => null;

	private void EnsureInitialized()
	{
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	[AsyncStateMachine(typeof(_003CShowAsync_003Ed__29))]
	public UniTask ShowAsync(int levelNumber, RewardItem reward, CancellationToken ct)
	{
		return default;
	}

	private void ShowReward(RewardItem reward, bool revealed)
	{
	}

	public void PlayRewardGrantedEffect(RewardItem reward = null)
	{
	}

	public void Hide()
	{
	}

	private void PlayCoinRain()
	{
	}

	private void Pause()
	{
	}

	private void Resume()
	{
	}

	private void PlayOpenAnimation()
	{
	}

	public static LevelEndPanelUI CreateDefault(Canvas canvas, TMP_FontAsset font)
	{
		return null;
	}

	private static void Stretch(RectTransform rect)
	{
	}

	private static RectTransform NewChild(string name, RectTransform parent, Vector2 size, Vector2 anchoredPos)
	{
		return null;
	}

	private static TextMeshProUGUI NewText(string name, RectTransform parent, TMP_FontAsset font, float fontSize, Vector2 size, Vector2 anchoredPos)
	{
		return null;
	}

	private void SetVisible(bool visible)
	{
	}

	private void OnDestroy()
	{
	}
}
