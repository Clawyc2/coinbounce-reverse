using Mobsmile.AppLovin;
using Mobsmile.Connectivity;
using Mobsmile.Core;
using Mobsmile.Inventory;
using Mobsmile.RateUs;
using UnityEngine;

public static class GameBridges
{
	private const string NoAdsItemName = "NoAds";

	private const string LegacyRateUsShownKey = "RatingPopup_Shown";

	private static IInventoryService inventory;

	private static IInventoryWriter inventoryWriter;

	private static IApplovinService applovin;

	private static IConnectivityService connectivity;

	public static string BannerAdUnitId => null;

	public static bool IsOffline => false;

	public static bool IsConnectivityBlocked => false;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void RegisterWithKit()
	{
	}

	public static void Cache(ModuleResolver resolver)
	{
	}

	public static bool DebugSetNoAds(bool enabled)
	{
		return false;
	}

	private static void CountLegacyRateUsShow(IRateUsService rateUs)
	{
	}
}
