using UnityEngine;

public class SafeManager : MonoBehaviour
{
	public static bool SafeSystemEnabled;

	[Tooltip("Safe prefab'i + genel ayarlar (N, T, odul havuzu). Remote Config 'Safe_Configs' doluysa ayarlar onunla degisir.")]
	[SerializeField]
	private SafeConfigAsset config;

	private SafeSettings settings;

	private Safe activeSafe;

	private int activePointIndex;

	private int remainingHits;

	private int safeStageIndex;

	private bool opening;

	private float spawnTimer;

	private float lastHitTime;

	private bool skipNextFrame;

	private bool warnedMissingPrefab;

	private bool warnedNoPoints;

	private bool remoteOverrodeInterval;

	public static SafeManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void LoadSettings()
	{
	}

	public void OnStageLoadedFresh()
	{
	}

	private void LogStageSummary()
	{
	}

	public void OnStageLoadedFromSave(SaveData data)
	{
	}

	public void CaptureSaveState(SaveData data)
	{
	}

	private void Update()
	{
	}

	public bool DebugSpawnSafe()
	{
		return false;
	}

	private void SpawnSafe(int pointIndex, int hits)
	{
	}

	private void ClearActiveSafe()
	{
	}

	public void RegisterHit(Safe safe)
	{
	}

	private void Open(Safe safe)
	{
	}

	private SafeRewardEntry RollReward()
	{
		return null;
	}

	private void PlayRewardVfx(SafeRewardEntry entry, Vector3 position)
	{
	}

	private void GiveReward(SafeRewardEntry entry, Vector3 burstPosition)
	{
	}

	private static void GiveCurrency(RewardType type, long amount, Vector3 burstPosition)
	{
	}
}
