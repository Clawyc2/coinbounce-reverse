using UnityEngine;

[CreateAssetMenu(menuName = "CoinBounce/Upgrade Definition", fileName = "UpgradeDefinition")]
public class UpgradeDefinition : ScriptableObject
{
	public enum ValueFormat
	{
		Auto = 0,
		Percent = 1,
		Currency = 2,
		Plain = 3
	}

	private const string ValueColorHex = "28d870";

	[Header("Kimlik")]
	[SerializeField]
	private string id;

	[SerializeField]
	private StatType statType;

	[Header("Gorunum")]
	[SerializeField]
	private Sprite icon;

	[SerializeField]
	private string title;

	[Header("Aciklama")]
	[Tooltip("{value} = isaretli ve biçimli deger (+5%), {amount} = ham sayi (5). Ikisi de yesil renkle sarilir.")]
	[SerializeField]
	[TextArea(2, 4)]
	private string descriptionTemplate;

	[SerializeField]
	private ValueFormat valueFormat;

	public string Id => null;

	public StatType StatType => StatType.SpecialCoinSpawnChance;

	public Sprite Icon => null;

	public string Title => null;

	public string DescriptionTemplate => null;

	public string GetDescription(float amount, bool isPercentage)
	{
		return null;
	}

	public string FormatValue(float amount, bool isPercentage)
	{
		return null;
	}

	private static string FormatNumber(float amount)
	{
		return null;
	}

	private static string Colorize(string text)
	{
		return null;
	}
}
