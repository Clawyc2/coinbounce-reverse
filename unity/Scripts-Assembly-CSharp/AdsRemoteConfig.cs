using System.Reflection;
using Mobsmile.Ads;

public static class AdsRemoteConfig
{
	private const string LogPrefix = "[AdsRemoteConfig]";

	private const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.NonPublic;

	public static int BannerFirstStage { get; private set; }

	public static void Apply()
	{
	}

	private static void SetField(AdsConfig config, string field, object value)
	{
	}
}
