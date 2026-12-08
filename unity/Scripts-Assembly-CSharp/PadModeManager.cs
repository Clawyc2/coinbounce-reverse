using System.Collections.Generic;
using UnityEngine;

public class PadModeManager : MonoBehaviour
{
	private PadModeData activeModeData;

	private int activeModeLevel;

	private const int MinPadsForCrown = 2;

	private int goldenPadIndex;

	private float goldenTimer;

	private readonly List<int> freshRemainingHits;

	private readonly List<int> surgeRemainingHits;

	private float levyAccumulatedDiscountPercent;

	public static PadModeManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void OnPadModeEquipped(string cardId)
	{
	}

	public void InitializeFreshStage()
	{
	}

	public void InitializeFromLoad(SaveData data)
	{
	}

	public void RefreshLevelIfEquipped(string cardId)
	{
	}

	public void CaptureSaveState(SaveData data)
	{
	}

	private void RestoreSaveState(SaveData data)
	{
	}

	private void ResetMechanicState()
	{
	}

	private void ActivateModeOnStage()
	{
	}

	private void ClearAllBuffVisuals(Platform stage)
	{
	}

	private void ReapplyBuffVisuals(Platform stage)
	{
	}

	private void SetPadBuffVisual(int padIndex, bool active)
	{
	}

	private void ApplyVisualsToStage(Platform stage)
	{
	}

	private void SelectNewGoldenPad(Platform stage)
	{
	}

	private void PlayCrownTransfer(int fromIndex, int toIndex, Platform stage)
	{
	}

	public void NotifyPadAdded(int padIndex)
	{
	}

	public void NotifyPadEnhanced()
	{
	}

	private void SetBlessedPad(int padIndex)
	{
	}

	public void NotifyGlobalAscension()
	{
	}

	private void EnsureListSize(List<int> list, Platform stage)
	{
	}

	public void NotifyPadPurchaseMade()
	{
	}

	public long ApplyLevyDiscount(long rawCost)
	{
		return 0L;
	}

	public float ComputePadModeMultiplier(BouncePad pad)
	{
		return 0f;
	}

	private int LevelIndex()
	{
		return 0;
	}

	private List<int> GetActivePadIndices(Platform stage)
	{
		return null;
	}

	private int GetStageIndexOf(BouncePad pad)
	{
		return 0;
	}

	private PadModeData ResolvePadModeData(string cardId)
	{
		return null;
	}

	private int ResolveLevel(PadModeData data)
	{
		return 0;
	}

	private static float GetValue(List<float> list, int idx, float fallback)
	{
		return 0f;
	}

	private static int GetValue(List<int> list, int idx, int fallback)
	{
		return 0;
	}
}
