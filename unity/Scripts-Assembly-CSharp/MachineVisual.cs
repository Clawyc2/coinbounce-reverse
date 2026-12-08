using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class MachineVisual : MonoBehaviour
{
	[Header("Makine Tipi")]
	[Tooltip("Bu gorselin equipment'ta hangi MachineType'a karsilik geldigi. Atanmamis/varsayilan birakilirsa NormalMachine sayilir.")]
	[SerializeField]
	private MachineType machineType;

	[Header("Spawn Araligi")]
	[SerializeField]
	private float spawnInterval;

	public MachineType MachineType => MachineType.Minter;

	public float SpawnInterval => 0f;

	public virtual bool CanAcceptNextCoin()
	{
		return false;
	}

	public abstract UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken);

	public virtual Vector3 GetSpawnOrigin()
	{
		return default;
	}

	public virtual void OnMachineActivated(MachineCardData data, int levelIndex, int savedCounter, bool isFreshActivation)
	{
	}

	public virtual void OnLevelChanged(MachineCardData data, int levelIndex)
	{
	}

	public virtual int CaptureCounterState()
	{
		return 0;
	}

	public virtual void OnCoinSpawned(MachineCardData data, int levelIndex, Coin coin)
	{
	}

	public virtual void OnMergePerformed(MachineCardData data, int levelIndex)
	{
	}

	public virtual void OnTimerMachineActivated(MachineCardData data, int levelIndex, float savedTimer, bool isFreshActivation)
	{
	}

	public virtual float CaptureTimerState()
	{
		return 0f;
	}

	public virtual void OnSpecialCoinSpawned(MachineCardData data, int levelIndex)
	{
	}

	public virtual int ResolveAddCoinBonusCount(MachineCardData data, int levelIndex)
	{
		return 0;
	}

	public virtual void OnFlagMachineActivated(MachineCardData data, int levelIndex, bool savedFlag, bool isFreshActivation)
	{
	}

	public virtual bool CaptureFlagState()
	{
		return false;
	}

	public virtual bool HasPendingFreeMerge()
	{
		return false;
	}

	public virtual void ConsumeFreeMerge()
	{
	}

	public virtual void OnDualTimerMachineActivated(MachineCardData data, int levelIndex, float savedTimer1, float savedTimer2, bool isFreshActivation)
	{
	}

	public virtual void CaptureDualTimerState(out float timer1, out float timer2)
	{
		timer1 = default;
		timer2 = default;
	}
}
