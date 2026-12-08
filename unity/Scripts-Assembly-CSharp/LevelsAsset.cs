using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CoinBounce/Levels", fileName = "Levels")]
public class LevelsAsset : ScriptableObject
{
	[Serializable]
	public class PlatformPresets
	{
		public List<LevelObjectConfig> objects;
	}

	[Serializable]
	public class PlatformSafePresets
	{
		public List<SafePointData> points;
	}

	public const string ResourcesName = "Levels";

	[SerializeField]
	private LevelsConfigsPayload payload;

	[SerializeField]
	private List<PlatformPresets> platformPresets;

	[SerializeField]
	private List<PlatformSafePresets> platformSafePresets;

	public LevelsConfigsPayload Payload => null;

	public List<LevelConfig> Levels => null;

	public List<int> LoopLevels => null;

	public List<LevelObjectConfig> GetPresets(int prefabIndex)
	{
		return null;
	}

	public List<SafePointData> GetSafePresets(int prefabIndex)
	{
		return null;
	}

	public List<LevelConfig> CreateRuntimeCopy()
	{
		return null;
	}

	public List<int> CreateRuntimeLoopCopy()
	{
		return null;
	}
}
