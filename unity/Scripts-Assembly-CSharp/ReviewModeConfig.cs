public static class ReviewModeConfig
{
	private static ReviewSettings cached;

	private static ReviewSettings Settings => null;

	public static bool IsActive => false;

	public static bool ShowNavBarOnStart => false;

	public static long[] ReviewStageGoals => null;

	public static int ResolveUnlockStage(int normalUnlockStage)
	{
		return 0;
	}
}
