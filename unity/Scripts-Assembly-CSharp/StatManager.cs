using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class StatManager : MonoBehaviour
{
	[Serializable]
	public class Stat
	{
		public float BaseValue;

		public float BonusPercent;

		public float BonusFlat;

		public float CurrentValue => 0f;

		public Stat(float value)
		{
		}
	}

	[Serializable]
	public struct StatDisplayData
	{
		public StatType type;

		public Sprite icon;

		public string title;
	}

	private const string EconomyConfigsKey = "Economy_Configs";

	[CompilerGenerated]
	private static Action<StatType> m_StatChanged;

	[Header("Stat Icons and Visual Definitions")]
	[SerializeField]
	private List<StatDisplayData> statDisplayList;

	private readonly Dictionary<StatType, Stat> _stats;

	private Dictionary<StatType, StatDisplayData> _displayDataDict;

	private readonly Dictionary<StatType, UpgradeDefinition> _definitionsByStat;

	private readonly Dictionary<string, UpgradeDefinition> _definitionsById;

	public static StatManager Instance { get; private set; }

	public static event Action<StatType> StatChanged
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

	private void InitializeBaseStats()
	{
	}

	private float GetSpecialCoinSpawnChanceBase()
	{
		return 0f;
	}

	private void LoadUpgradeDefinitions()
	{
	}

	public UpgradeDefinition GetDefinition(StatType type)
	{
		return null;
	}

	public UpgradeDefinition GetDefinition(string id)
	{
		return null;
	}

	private void InitializeDisplayData()
	{
	}

	public Sprite GetStatIcon(StatType type)
	{
		return null;
	}

	public string GetStatTitle(StatType type)
	{
		return null;
	}

	public string GetStatDescription(StatType type, float amount, bool isPercentage)
	{
		return null;
	}

	public void ModifyStat(StatType type, float amount, bool isPercentage)
	{
	}

	private void HandleStatSpecialCases(StatType type)
	{
	}

	public float GetStat(StatType type)
	{
		return 0f;
	}

	public Stat GetStatInternal(StatType type)
	{
		return null;
	}

	public void RestoreSavedStat(StatType type, float baseVal, float percentVal, float flatVal)
	{
	}
}
