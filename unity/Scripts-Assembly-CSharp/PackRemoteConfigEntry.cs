using System;
using System.Collections.Generic;

[Serializable]
public class PackRemoteConfigEntry
{
	public PackType packType;

	public long costInGems;

	public int minDistinctItemTypes;

	public int maxDistinctItemTypes;

	public List<RarityDropRule> dropRules;

	public List<PackCardSlot> cardSlots;

	public List<ScriptedPackOpen> scriptedOpens;
}
