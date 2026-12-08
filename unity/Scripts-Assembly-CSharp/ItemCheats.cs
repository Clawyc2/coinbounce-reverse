using System.Collections.Generic;
using Mobsmile.DebKit;

public sealed class ItemCheats
{
	private const string CategoryName = "Items";

	private const string NoItems = "(no items)";

	private readonly List<string> itemNames;

	private int itemNamesSourceCount;

	private string selectedItem;

	private int itemAmount;

	public IReadOnlyList<DebugOption> Options { get; }

	[DebugOption(null, Category = "Items", Order = 2)]
	public int ItemAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[DebugOption(null, Category = "Items", Order = 0)]
	private void UnlockAllItems()
	{
	}

	[DebugOption(null, Category = "Items", Order = 3)]
	private void AddItem()
	{
	}

	[DebugOption(null, Category = "Items", Order = 4)]
	private void AddAllItems()
	{
	}

	private IReadOnlyList<string> GetItemNames()
	{
		return null;
	}

	private string GetSelectedItemName()
	{
		return null;
	}

	private void SetSelectedItemName(string value)
	{
	}

	private BaseCardData GetSelectedCard()
	{
		return null;
	}

	private static bool IsValid(BaseCardData card)
	{
		return false;
	}

	private static string NameOf(BaseCardData card)
	{
		return null;
	}

	private static void RefreshCollectionUI()
	{
	}
}
