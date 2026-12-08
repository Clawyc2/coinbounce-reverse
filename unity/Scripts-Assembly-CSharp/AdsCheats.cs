using Mobsmile.DebKit;

public sealed class AdsCheats
{
	private const string CategoryName = "Ads";

	[DebugOption(null, Category = "Ads", Order = 0)]
	public string AdsStatus => null;

	[DebugOption(null, Category = "Ads", Order = 1, InfoButton = true, Description = "Adds the NoAds item to the inventory: the banner goes away, no Ad Breaks or interstitials, the offers panel closes.")]
	private void EnableNoAds()
	{
	}

	[DebugOption(null, Category = "Ads", Order = 2, InfoButton = true, Description = "Removes the NoAds item and revokes the NoAds purchases in the simulated store: ads show again.")]
	private void ShowAds()
	{
	}

	private static void SetNoAds(bool enabled)
	{
	}
}
