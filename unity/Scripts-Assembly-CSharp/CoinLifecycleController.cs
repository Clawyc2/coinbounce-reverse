using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class CoinLifecycleController
{
	private readonly GameObject coinPrefab;

	private readonly CoinProducer coinProducer;

	private readonly AudioClip mergeSound;

	private readonly GameObject ownerGameObject;

	private readonly Action onMergeComplete;

	private readonly float mergeSpecialScatterForce;

	private readonly List<Coin> activeCoins;

	private readonly List<Coin> pendingMergedCoins;

	private int addCoinSpawnCounter;

	private readonly List<Sequence> activeMergeSequences;

	public CoinLifecycleController(GameObject coinPrefab, CoinProducer coinProducer, AudioClip mergeSound, GameObject ownerGameObject, Action onMergeComplete, float mergeSpecialScatterForce = 6f)
	{
	}

	public List<CoinSaveEntry> GetActiveCoinSaveEntries()
	{
		return null;
	}

	public void ClearActiveCoins()
	{
	}

	public void RemoveActiveCoin(Coin coin)
	{
	}

	public int GetHighestCoinLevel()
	{
		return 0;
	}

	public int GetSpawnCoinLevel()
	{
		return 0;
	}

	private Vector3 GetActiveSpawnOrigin()
	{
		return default;
	}

	public void CheckAndUpgradeLowLevelCoins(bool notifySurge = true)
	{
	}

	public void SpawnCoinDirectly()
	{
	}

	public void SpawnCoinWithLevel(int targetLevel)
	{
	}

	public void SpawnCoinsOverTime(int count)
	{
	}

	private Coin SpawnCoin(int targetLevel)
	{
		return null;
	}

	public List<Coin> SpawnHeldCoins(Vector3 position, int count)
	{
		return null;
	}

	public void ReleaseHeldCoins(List<Coin> coins, float planeZ, float scatterForce)
	{
	}

	public void SpawnScatteredCoins(Vector3 position, int count, float scatterForce, float spawnOffset = 0f)
	{
	}

	public void SpawnCoinFromSaveEntry(CoinSaveEntry entry)
	{
	}

	public void SpawnCoinDirectlyWithSpecialChance()
	{
	}

	private Coin CreateCoinWithSpecialBonus()
	{
		return null;
	}

	private bool RollTierUp()
	{
		return false;
	}

	private void TryEnqueueBonusSpecialCoin()
	{
	}

	private bool RollSpecialSpawn(out SpecialCoinData specialData, out string equippedCardId)
	{
		specialData = null;
		equippedCardId = null;
		return false;
	}

	private void ApplySpecialInitIfNeeded(Coin coin, SpecialCoinData specialData, string equippedCardId)
	{
	}

	public void TrySpawnDuetDuplicate()
	{
	}

	public void DebugSpawnSpecialCoin(SpecialCoinData data)
	{
	}

	public void RespawnCoinAtProducer(Coin coin)
	{
	}

	public bool HasMergeablePair()
	{
		return false;
	}

	public bool TryFindMergePair(out Coin coinA, out Coin coinB)
	{
		coinA = null;
		coinB = null;
		return false;
	}

	public bool TryFindHighestMergePair(out Coin coinA, out Coin coinB)
	{
		coinA = null;
		coinB = null;
		return false;
	}

	public void PlayMergeAnimation(Coin coinA, Coin coinB)
	{
	}

	public void CompleteMergeAt(Coin coinA, Coin coinB, Vector3 centerPoint, Vector3 baseScale)
	{
	}

	private void TrySpawnBonusSpecialCoinAtMerge(Vector3 position)
	{
	}

	private void DisableCoinPhysics(Coin coin)
	{
	}

	private void EnableCoinPhysics(Coin coin)
	{
	}
}
