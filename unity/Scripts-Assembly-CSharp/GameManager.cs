using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
	public enum DebugSaveScope
	{
		All = 0,
		Level = 1,
		Items = 2,
		UpgradeTree = 3,
		Tutorials = 4
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGrantLevelEndRewardAsync_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardItem reward;

		public GameManager _003C_003E4__this;

		public Transform flyOrigin;

		private bool _003CusesPopup_003E5__2;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CNextLevelFlowAsync_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GameManager _003C_003E4__this;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowLevelEndAsync_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameManager _003C_003E4__this;

		private RewardItem _003Creward_003E5__2;

		private bool _003ChasReward_003E5__3;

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

	private const string StageType = "level";

	private const string Currency = "money";

	private const string GemCurrency = "gem";

	private const string UpgradePointCurrency = "upgrade_point";

	private const string EconomyConfigsKey = "Economy_Configs";

	private const string LevelsConfigsKey = "Levels_Configs";

	[Header("Ekonomi & İlerleme")]
	public int currentStageIndex;

	public long[] baseStageGoals;

	public float stageGoalMultiplierAfterMax;

	[Tooltip("Hedef listesi bittikten sonra her stage son hedefe bu kadar ekler (lineer). 0 = stageGoalMultiplierAfterMax ile katlanarak devam eder.")]
	public long stageGoalStepAfterMax;

	public int testMoneyAddon;

	[Tooltip("Stage basi para (Welcome Cash), eleman 0 = Stage 1. Fiyat listesi de bittikten sonraki stage'lerde uretilen listenin ilk AddCoin fiyatidir; aksi halde son elemandan sonraki stage'ler son elemani kullanir. Liste bossa 5. StartingCash upgrade bonuslari her stage'de ustune eklenir.")]
	public List<long> stageWelcomeCash;

	[Header("Fiyatlandırma (Liste + Liste Sonrası Çarpan)")]
	[Tooltip("İlk alım index 0'daki değer, ikinci alım index 1, vb. Liste bitince son değer aşağıdaki çarpanla katlanarak devam eder.")]
	public List<long> addCoinPrices;

	public float addCoinPriceMultiplier;

	public List<long> mergePrices;

	public float mergePriceMultiplier;

	public List<long> addPadPrices;

	public float addPadPriceMultiplier;

	[Tooltip("Tum pad'ler acildiktan sonraki Enhance Pad basisi basina fiyat carpani (base * multiplier^n).")]
	public float enhancePriceMultiplier;

	[Tooltip("First Enhance = next Add Pad price x this. 1 = today's behaviour (no jump at the switch).")]
	public float enhanceStartMultiplier;

	[Tooltip("Stage'e ozel AddCoin/Merge/AddPad listeleri (eleman 0 = Stage 1). Bos liste o butonda yukaridaki genel listeye duser; son elemandan sonraki stage'lerin listeleri Stage 1'in listesinden ayni oruntuyle uretilir (StagePriceRule). Liste bitince yukaridaki carpanlar gecerli. Enhance her zaman genel AddPad listesinden hesaplanir.")]
	public List<StageButtonPrices> stageButtonPrices;

	private List<LevelConfig> levels;

	private List<int> loopLevels;

	[Header("Spawn & Prefab")]
	public int spawnLevel;

	public GameObject coinPrefab;

	public CoinProducer coinProducer;

	[Tooltip("Merge sonucunda bonus bir Special Coin dogarsa, ayni noktada 2 coin ust uste kalmasin diye uygulanan sacilma (Pinata'daki gibi) impulse gucu.")]
	public float mergeSpecialCoinScatterForce;

	[Header("Platform & Çevre")]
	public Transform environmentHolder;

	public GameObject[] environmentPrefabs;

	[Tooltip("Seviyenin arkaplan sprite'ini alacak tum SpriteRenderer'lar (hepsi ayni sprite'a gecer).")]
	public SpriteRenderer[] backgroundRenderers;

	[Tooltip("Arkaplan rengi degisecek kamera. Bos birakilirsa Camera.main.")]
	public Camera backgroundCamera;

	[Tooltip("Seviye editorunden (Tools > Levels Editor) eklenen Booster Wheel / Flipper objelerinin prefab'lari.")]
	public GameObject boosterWheelPrefab;

	public GameObject flipperPrefab;

	[Header("UI - Alt Panel")]
	public TextMeshProUGUI moneyText;

	public TextMeshProUGUI levelText;

	[Header("UI - Gem (Kalıcı Currency)")]
	public TextMeshProUGUI gemText;

	public CanvasGroup addCoinCanvasGroup;

	public TextMeshProUGUI addCoinCostText;

	public CanvasGroup mergeCanvasGroup;

	public TextMeshProUGUI mergeCostText;

	[Header("UI - Pad Button Labels")]
	public CanvasGroup addPadCanvasGroup;

	public TextMeshProUGUI addPadCostText;

	public AudioClip enhanceUnlockedSfx;

	public TextMeshProUGUI addPadLabelText;

	[Header("UI - Ödüllü Reklam (Free) Butonları")]
	public GameObject addCoinFreeButtonObj;

	public GameObject mergeFreeButtonObj;

	public GameObject addPadFreeButtonObj;

	[Header("UI - Üst Panel (İlerleme)")]
	public Slider progressSlider;

	public TextMeshProUGUI progressText;

	public GameObject nextLevelButtonObj;

	[SerializeField]
	private AudioClip mergeSound;

	private EconomyState economyState;

	private GameSaveService saveService;

	private StageEnvironmentController environmentController;

	private CoinLifecycleController coinController;

	private GameHudController hud;

	private bool gameplayStarted;

	private bool isStageTransitioning;

	private bool hasSaveOnLoad;

	private List<CoinSaveEntry> pendingCoinEntries;

	private List<int> pendingClaimedMilestoneIndices;

	public MilestoneProgressBar milestoneProgressBar;

	[Header("Level End")]
	[Tooltip("Next Level'a basilinca stage gecisinden once acilan ekran; %100'deki son milestone odulunu burada gosterir/verir. Bos birakilirsa odul dogrudan verilir.")]
	public LevelEndPanelUI levelEndPanel;

	public UpgradeTreeUI upgradeTreeUI;

	[Header("Merge FX")]
	[Tooltip("Merge animasyonu, kamera zoom'u, tier yazisi ve parcacik ayarlari.")]
	[SerializeField]
	private MergeFxSettings mergeFx;

	private bool saveSuppressed;

	private bool loadFinished;

	public const int FeatureUnlockStageIndex = 1;

	private bool addPadAffordableRaised;

	private GameCheats cheats;

	private int lockedLevelNumber;

	private const int FreeCoinAdRewardCount = 3;

	private const int IncomeWindowSeconds = 60;

	private readonly long[] incomeBuckets;

	private int incomeBucketSecond;

	private float incomeTrackingStart;

	[CompilerGenerated]
	private Action<long> m_OnGemsChanged;

	private long pendingGemDisplay;

	public static GameManager Instance { get; private set; }

	public Platform currentEnvironment => null;

	public bool AreAdFeaturesUnlocked => false;

	public bool CanRunSafe => false;

	public double RecentIncomePerSecond => 0.0;

	public long CurrentStageGoal => 0L;

	public bool IsStageTransitioning => false;

	private bool AreRewardedButtonsAllowed => false;

	public long UpgradePoints => 0L;

	public event Action<long> OnGemsChanged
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

	private void ApplyRemoteEconomyOverrides()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnRewardedReadyChanged(bool isReady)
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnTabChangedForLevelEnd(TabManager.Tab tab)
	{
	}

	private void TryAutoCompleteLevel()
	{
	}

	private void SpawnStartingCoins()
	{
	}

	private void SetupMilestoneProgressBar(List<int> claimedIndices = null)
	{
	}

	public void BeginGameplay()
	{
	}

	private static void Guarded(string step, Action action)
	{
	}

	public void SaveGame()
	{
	}

	public bool LoadGame()
	{
		return false;
	}

	private void LoadCoinsSequentially(List<CoinSaveEntry> coinEntries)
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void ApplyLevelGatedFeatures()
	{
	}

	private void OnNextLevelClicked()
	{
	}

	[AsyncStateMachine(typeof(_003CNextLevelFlowAsync_003Ed__98))]
	private UniTaskVoid NextLevelFlowAsync()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CShowLevelEndAsync_003Ed__99))]
	private UniTask ShowLevelEndAsync()
	{
		return default;
	}

	private void EnsureLevelEndPanel()
	{
	}

	[AsyncStateMachine(typeof(_003CGrantLevelEndRewardAsync_003Ed__101))]
	private UniTask GrantLevelEndRewardAsync(RewardItem reward, Transform flyOrigin)
	{
		return default;
	}

	private void TransitionToNextStage()
	{
	}

	private void TransitionToStage(int stageIndex)
	{
	}

	[Conditional("DEV_MODE")]
	private void AddCheats()
	{
	}

	public void DebugDeleteSave(DebugSaveScope scope)
	{
	}

	public void DebugSpawnSpecialCoin(SpecialCoinData data)
	{
	}

	public void DebugNextLevel()
	{
	}

	public void DebugPreviousLevel()
	{
	}

	private void DebugGoToStage(int stageIndex)
	{
	}

	public void DebugIncreaseProgress(float percentOfGoal)
	{
	}

	public List<Vector2> GetSafePoints()
	{
		return null;
	}

	private LevelConfig GetLevelConfig(int stageIndex)
	{
		return null;
	}

	private int ResolveLevelIndex(int stageIndex)
	{
		return 0;
	}

	private void LockLevelForStage(int stageIndex)
	{
	}

	private void ApplyRemoteLevelOverrides()
	{
	}

	private void ResetPadsForCurrentStage()
	{
	}

	private void ClearActiveCoins()
	{
	}

	public void SpawnCoinFromProducer()
	{
	}

	public void OnAddCoinClicked()
	{
	}

	public void OnAddPadClicked()
	{
	}

	private long GetAddPadCostAfterDiscount()
	{
		return 0L;
	}

	private long GetPadUpgradeCostAfterDiscount()
	{
		return 0L;
	}

	private void OnUpgradePadClicked()
	{
	}

	public void OnMergeClicked()
	{
	}

	private void OnCoinsMerged()
	{
	}

	public bool TryFindHighestMergeCoins(out Coin coinA, out Coin coinB)
	{
		coinA = null;
		coinB = null;
		return false;
	}

	public void CompleteRefineryMerge(Coin coinA, Coin coinB, Vector3 centerPoint, Vector3 baseScale)
	{
	}

	public void OnAddCoinFreeClicked()
	{
	}

	public void OnMergeFreeClicked()
	{
	}

	public void OnAddPadFreeClicked()
	{
	}

	private void GrantFreeCoin()
	{
	}

	private void SpawnMachineAddCoinBonus()
	{
	}

	private void GrantFreeMerge()
	{
	}

	private void GrantFreePad()
	{
	}

	public void RespawnCoinAtProducer(Coin coin)
	{
	}

	public int GetDynamicFloorTier()
	{
		return 0;
	}

	public void RefreshDynamicFloor()
	{
	}

	public int GetSceneMaxTier()
	{
		return 0;
	}

	public bool ConsumeForceNextSpecialSpawn()
	{
		return false;
	}

	public void RemoveActiveCoin(Coin coin)
	{
	}

	public void SpawnScatteredCoins(Vector3 position, int count, float scatterForce, float spawnOffset = 0f)
	{
	}

	public List<Coin> SpawnHeldCoins(Vector3 position, int count)
	{
		return null;
	}

	public void ReleaseHeldCoins(List<Coin> coins, float scatterForce)
	{
	}

	public void SpawnMachineCoins(int count)
	{
	}

	public void SpawnDuetDuplicate()
	{
	}

	public void AddMoney(int amount)
	{
	}

	private void RecordIncome(long amount)
	{
	}

	private void AdvanceIncomeBuckets()
	{
	}

	public void AddMoneyWithoutStageProgress(long amount)
	{
	}

	public void AddGems(long amount, bool deferDisplay = false)
	{
	}

	public void RevealGems(long amount)
	{
	}

	public bool SpendGems(long amount, string sinkType = null, string target = null, string placement = null, int? targetLevel = null)
	{
		return false;
	}

	public bool CanAffordGems(long amount)
	{
		return false;
	}

	private static void TrackSpend(string currency, long amount, string sinkType, string target, string placement, long balanceAfter, int? targetLevel)
	{
	}

	public void AddUpgradePoints(long amount)
	{
	}

	public bool SpendUpgradePoints(long amount, string sinkType = null, string target = null, string placement = null, int? targetLevel = null)
	{
		return false;
	}

	public bool CanAffordUpgradePoints(long amount)
	{
		return false;
	}

	public void UpdateUI()
	{
	}
}
