using System;
using UnityEngine;

[Serializable]
public class SafeRewardVfx
{
	public SafeRewardKind kind;

	public GameObject prefab;

	public AudioClip sound;

	[Range(0f, 1f)]
	public float soundVolume;
}
