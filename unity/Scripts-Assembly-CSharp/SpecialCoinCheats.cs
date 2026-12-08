using System.Collections.Generic;
using Mobsmile.DebKit;

public sealed class SpecialCoinCheats
{
	private const string CategoryName = "Special Coins";

	private const string NoCoins = "(no special coins)";

	private readonly List<string> coinNames;

	private int coinNamesSourceCount;

	private string selectedCoin;

	private int spawnCount;

	public IReadOnlyList<DebugOption> Options { get; }

	[DebugOption(null, Category = "Special Coins", Order = 1)]
	public int SpawnCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[DebugOption(null, Category = "Special Coins", Order = 2)]
	private void SpawnSpecialCoin()
	{
	}

	private IReadOnlyList<string> GetCoinNames()
	{
		return null;
	}

	private string GetSelectedCoinName()
	{
		return null;
	}

	private void SetSelectedCoinName(string value)
	{
	}

	private SpecialCoinData GetSelectedCoin()
	{
		return null;
	}

	private static bool IsValid(SpecialCoinData data)
	{
		return false;
	}

	private static string NameOf(SpecialCoinData data)
	{
		return null;
	}
}
