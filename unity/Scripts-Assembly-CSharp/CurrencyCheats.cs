using Mobsmile.DebKit;

public sealed class CurrencyCheats
{
	private const string CategoryName = "Currency";

	private double moneyAmount;

	private int gemAmount;

	private int upgradePointAmount;

	[DebugOption(null, Category = "Currency", Order = 0)]
	public double MoneyAmount
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	[DebugOption(null, Category = "Currency", Order = 2)]
	public int GemAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[DebugOption(null, Category = "Currency", Order = 4)]
	public int UpgradePointAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[DebugOption(null, Category = "Currency", Order = 1)]
	private void AddMoney()
	{
	}

	[DebugOption(null, Category = "Currency", Order = 3)]
	private void AddGems()
	{
	}

	[DebugOption(null, Category = "Currency", Order = 5)]
	private void AddUpgradePoints()
	{
	}
}
