using System.Collections.Generic;
using UnityEngine;

public class UpgradeDefinitionCatalog : ScriptableObject
{
	public const string ResourcesName = "UpgradeDefinitionCatalog";

	[SerializeField]
	private List<UpgradeDefinition> definitions;

	public IReadOnlyList<UpgradeDefinition> Definitions => null;
}
