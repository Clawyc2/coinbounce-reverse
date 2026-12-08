using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CoinBounce/Upgrade Tree", fileName = "UpgradeTree")]
public class UpgradeTreeAsset : ScriptableObject
{
	public const string ResourcesName = "UpgradeTree";

	[SerializeField]
	private UpgradeTreeConfigsPayload payload;

	public UpgradeTreeConfigsPayload Payload => null;

	public List<BranchGroup> Branches => null;

	public List<BranchGroup> CreateRuntimeCopy()
	{
		return null;
	}
}
