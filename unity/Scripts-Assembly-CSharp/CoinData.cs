using UnityEngine;

[CreateAssetMenu(fileName = "NewCoinData", menuName = "Coins/Coin Data")]
public class CoinData : ScriptableObject
{
	public int level;

	public string coinName;

	public Sprite coinSprite;

	public Material trailMaterial;
}
