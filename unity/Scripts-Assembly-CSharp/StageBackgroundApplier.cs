using System.Collections.Generic;
using UnityEngine;

public class StageBackgroundApplier
{
	private readonly float colorChangeDuration;

	private readonly SpriteRenderer[] renderers;

	private readonly Camera cam;

	private BackgroundsAsset asset;

	private readonly Dictionary<SpriteRenderer, (Vector3 pos, Vector3 scale)> bases;

	public StageBackgroundApplier(SpriteRenderer[] renderers, Camera cam, float colorChangeDuration = 0.5f)
	{
	}

	public void Apply(LevelConfig level, bool instant = false)
	{
	}

	private void ApplyTransform(BackgroundsAsset.Entry entry)
	{
	}
}
