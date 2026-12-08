using Mobsmile.DebKit;

public sealed class SaveCheats
{
	private const string SegmentName = "Save";

	private const string DataCategory = "Save Data";

	private const string DiagnosticsCategory = "Diagnostics";

	private const string KeptNote = " Reloads the scene; gems, upgrade points and IAP records are kept.";

	private const string None = "none";

	[DebugOption(null, Category = "Diagnostics", Segment = "Save", Order = 0)]
	public string LastWrite => null;

	[DebugOption(null, Category = "Diagnostics", Segment = "Save", Order = 1)]
	public string LastLoad => null;

	[DebugOption(null, Category = "Diagnostics", Segment = "Save", Order = 2)]
	public string SessionError => null;

	[DebugOption(null, Category = "Diagnostics", Segment = "Save", Order = 3)]
	public string PreviousSessionError => null;

	[DebugOption(null, Category = "Save Data", Segment = "Save", Order = 0, Destructive = true, InfoButton = true, Description = "Deletes the whole save and tutorial progress; the game starts like a first launch. Reloads the scene; gems, upgrade points and IAP records are kept.")]
	private void DeleteAllSaveData()
	{
	}

	[DebugOption(null, Category = "Save Data", Segment = "Save", Order = 1, Destructive = true, InfoButton = true, Description = "Deletes stage, money, coins, pads, milestones and machine states. Reloads the scene; gems, upgrade points and IAP records are kept.")]
	private void DeleteLevelSave()
	{
	}

	[DebugOption(null, Category = "Save Data", Segment = "Save", Order = 2, Destructive = true, InfoButton = true, Description = "Deletes the card inventory, equipment, coin slots and pack counters. Reloads the scene; gems, upgrade points and IAP records are kept.")]
	private void DeleteItemSave()
	{
	}

	[DebugOption(null, Category = "Save Data", Segment = "Save", Order = 3, Destructive = true, InfoButton = true, Description = "Deletes the unlocked upgrade tree nodes. Reloads the scene; gems, upgrade points and IAP records are kept.")]
	private void DeleteUpgradeTreeSave()
	{
	}

	[DebugOption(null, Category = "Save Data", Segment = "Save", Order = 4, Destructive = true, InfoButton = true, Description = "Resets tutorial progress and one-time grants. Reloads the scene; gems, upgrade points and IAP records are kept.")]
	private void ResetTutorials()
	{
	}

	[DebugOption(null, Category = "Diagnostics", Segment = "Save", Order = 4)]
	private void ClearSaveErrors()
	{
	}

	private static void DeleteSave(GameManager.DebugSaveScope scope)
	{
	}

	private static string OrNone(string value)
	{
		return null;
	}
}
