using System;
using UnityEngine;

[Serializable]
public class CoinRainSettings
{
	[Tooltip("Kapaliysa yagmur cikmaz.")]
	public bool enabled;

	[Tooltip("Ayni anda ekranda bulunabilecek en fazla coin (HTML: 46).")]
	public int maxActive;

	[Tooltip("Saniyede dogan coin sayisi (HTML: ~36).")]
	public float spawnPerSecond;

	[Tooltip("Yagmurda gorunecek tier sayisi: 4 = Gold, Bronze, Diamond, Iron (coinModels sirasiyla ilk N model).")]
	public int tierCount;

	[Header("Boyut (ekran yuksekligine oran)")]
	[Tooltip("Yakin coin'lerin boyutu (0.075 = ekran yuksekliginin %7.5'i). Yakin = buyuk.")]
	public float nearSize;

	[Tooltip("Uzak coin'lerin boyutu.")]
	public float farSize;

	[Header("Dusme (ekran yuksekligi / sn)")]
	[Tooltip("Yakin coin'ler yavas duser.")]
	public float nearFallSpeed;

	[Tooltip("Uzak coin'ler hizli duser.")]
	public float farFallSpeed;

	[Tooltip("Uzak coin'lerin parlakligi (1 = yakinlarla ayni).")]
	[Range(0f, 1f)]
	public float farShade;

	[Header("Donme / Salinma")]
	[Tooltip("Coin'in kendi etrafinda donme hizi araligi (derece/sn). HTML: 9 rad/sn = ~515.")]
	public Vector2 spinDegreesPerSecond;

	[Tooltip("Dusarken one-arkaya egilme (takla) miktari (derece). 0 = duz doner.")]
	public float tumbleDegrees;

	[Tooltip("Saga sola salinma (ekran genisligine oran). 0 = duz asagi.")]
	public Vector2 driftFraction;

	[Header("Kalite")]
	[Tooltip("Yagmur render texture'inin ekran cozunurluguna orani (dusuk = daha performansli).")]
	[Range(0.3f, 1f)]
	public float renderScale;
}
