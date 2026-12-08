using Mobsmile.DebKit;

public sealed class LevelCheats
{
	private const string CategoryName = "Level";

	private float progressPercent;

	[DebugOption(null, Category = "Level", Order = 2)]
	[DebugRange(1.0, 100.0)]
	public float ProgressPercent
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[DebugOption(null, Category = "Level", Order = 0)]
	private void NextLevel()
	{
	}

	[DebugOption(null, Category = "Level", Order = 1)]
	private void PreviousLevel()
	{
	}

	[DebugOption(null, Category = "Level", Order = 3)]
	private void IncreaseProgress()
	{
	}

	[DebugOption(null, Category = "Level", Order = 4)]
	private void SpawnSafe()
	{
	}
}
