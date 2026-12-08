using System;
using System.Collections.Generic;

[Serializable]
public class ReviewSettings
{
	public const string RemoteConfigsKey = "Review_Configs";

	public bool isForReview;

	public int marketUnlockStageIndex;

	public bool showNavBarOnStart;

	public List<long> reviewStageGoals;
}
