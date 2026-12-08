using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CoinBounce/Safe Config", fileName = "SafeConfig")]
public class SafeConfigAsset : ScriptableObject
{
	public const string ResourcesName = "SafeConfig";

	public GameObject safePrefab;

	[Tooltip("Safe acilirken spawn edilen opsiyonel patlama efekti (kendi kendine yok olmali).")]
	public GameObject explosionVfxPrefab;

	[Tooltip("Odul turune gore efekt (patlama noktasinda) ve ses (tur basina bir tane; bos birakilan alan oynatilmaz).")]
	public List<SafeRewardVfx> rewardVfx;

	public SafeSettings settings;

	public SafeRewardVfx GetRewardFeedback(SafeRewardKind kind)
	{
		return null;
	}
}
