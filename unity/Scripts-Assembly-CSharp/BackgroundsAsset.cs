using System;
using UnityEngine;

[CreateAssetMenu(menuName = "CoinBounce/Backgrounds", fileName = "Backgrounds")]
public class BackgroundsAsset : ScriptableObject
{
	[Serializable]
	public class Entry
	{
		public Sprite sprite;

		public Color cameraColor;

		[Tooltip("Arkaplan objesinin baslangic pozisyonuna eklenen kaydirma (x, y). Varsayilan 0.")]
		public Vector2 offset;

		[Tooltip("Arkaplan objesinin baslangic scale'i ile carpilan deger. Varsayilan 1.")]
		public float scale;
	}

	public const string ResourcesName = "Backgrounds";

	public Entry[] entries;

	public Entry Get(int index)
	{
		return null;
	}
}
