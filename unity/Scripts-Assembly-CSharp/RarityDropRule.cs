using System;
using UnityEngine;

[Serializable]
public class RarityDropRule
{
	public CardRarity rarity;

	[Range(0f, 100f)]
	public float dropChancePercent;

	public int minCardAmount;

	public int maxCardAmount;
}
