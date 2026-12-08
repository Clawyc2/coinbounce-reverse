using System;
using System.Collections.Generic;

[Serializable]
public class LevelConfig
{
	public int prefabIndex;

	public int backgroundIndex;

	public List<LevelObjectConfig> objects;

	public List<SafePointData> safePoints;
}
