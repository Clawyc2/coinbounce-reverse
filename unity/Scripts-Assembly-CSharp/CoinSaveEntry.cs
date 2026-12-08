using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CoinSaveEntry
{
	public int level;

	public string specialCardId;

	public int specialCardLevel;

	public List<float> mechanicState;

	public bool hasTransform;

	public Vector3 position;

	public Vector3 velocity;

	public Vector3 angularVelocity;

	public float padSpeed;
}
