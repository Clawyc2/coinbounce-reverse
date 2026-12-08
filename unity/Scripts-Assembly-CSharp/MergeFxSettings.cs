using System;
using UnityEngine;

[Serializable]
public class MergeFxSettings
{
	[Header("Carpisma animasyonu")]
	[Tooltip("Iki coinin merkeze carpisma suresi (sn).")]
	public float gatherDuration;

	[Tooltip("Carpisirken coin'in buyume carpani.")]
	public float scaleUp;

	[Tooltip("Carpisirken coin'in Y ekseninde donus acisi (derece).")]
	public float spinDegrees;

	[Tooltip("Merkeze gitmeden once geri cekilme miktari (InBack overshoot).")]
	public float pullBackOvershoot;

	[Tooltip("Merge sonucu coin'in cikis hizi: yatay rastgelelik (+-) ve yukari hiz.")]
	public float resultKickX;

	public float resultKickY;

	[Header("Kamera zoom")]
	[Tooltip("Tepe noktasinda yaklasma orani (0.08 = %8). 0 = zoom yok.")]
	public float zoomAmount;

	public float zoomInDuration;

	public float zoomOutDuration;

	[Header("Tier yazisi (\"GOLD!\")")]
	public float textScale;

	[Tooltip("Yazinin yukari cikma mesafesi (dunya birimi).")]
	public float textRise;

	public float textDuration;

	[Header("Parcacik patlamasi")]
	public int burstCount;

	public float burstSpeed;

	public float burstSize;

	public float burstLife;

	[Tooltip("Ek beyaz patlamanin parcacik sayisi (0 = kapali).")]
	public int whiteBurstCount;

	[Header("Tier yazisi renkleri (sira: coinModels sirasi, 1. eleman = seviye 1)")]
	public string[] tierNames;

	public Color[] tierColors;

	public static MergeFxSettings Current { get; set; }
}
