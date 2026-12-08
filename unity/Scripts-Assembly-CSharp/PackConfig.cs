using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PackConfig", menuName = "CoinBounce/Pack Config")]
public class PackConfig : ScriptableObject
{
	public PackType packType;

	public string packName;

	public Sprite packIcon;

	public Sprite packOpenIcon;

	public long costInGems;

	[Header("Ka\ufffd Farkl\ufffd Item D\ufffd\ufffdecek (Aral\ufffdk)")]
	public int minDistinctItemTypes;

	public int maxDistinctItemTypes;

	[Header("Kart D\ufffd\ufffdme Kurallar\ufffd (Rarity A\ufffd\ufffdrl\ufffdklar\ufffd)")]
	public List<RarityDropRule> dropRules;

	[Header("Kart Slotlari (Opsiyonel - Aile bazli, bkz. cardSlots)")]
	public List<PackCardSlot> cardSlots;

	[Header("Scripted Opens (elle belirlenen ilk acilis oduller)")]
	[Tooltip("i'inci eleman = bu pack tipinin (i+1)'inci acilisi. Liste bitince pack normal/rastgele calisir.")]
	public List<ScriptedPackOpen> scriptedOpens;

	public void ApplyRemoteOverride(PackRemoteConfigEntry remote)
	{
	}
}
