public static class Haptics
{
	private const string PrefKey = "settings_vibration_on";

	private const float MinInterval = 0.06f;

	private static float _lastTime;

	public static bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static void LightImpact()
	{
	}
}
