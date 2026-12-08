using System;
using System.Collections.Generic;

[Serializable]
public class BranchGroup
{
	public bool isLeft;

	public UpgradeNodeData mainNode;

	public List<UpgradeNodeData> sideBranchNodes;
}
