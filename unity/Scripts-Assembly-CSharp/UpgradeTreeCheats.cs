using Mobsmile.DebKit;

public sealed class UpgradeTreeCheats
{
	private const string CategoryName = "Upgrade Tree";

	[DebugOption(null, Category = "Upgrade Tree", Order = 0)]
	private void MaxUpgradeTree()
	{
	}

	[DebugOption(null, Category = "Upgrade Tree", Order = 1, Destructive = true)]
	private void ResetUpgradeTree()
	{
	}

	private static void RefreshUpgradeTreeUI()
	{
	}
}
