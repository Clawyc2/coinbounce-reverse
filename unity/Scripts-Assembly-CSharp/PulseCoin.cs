using System.Collections.Generic;
using UnityEngine;

public class PulseCoin : SpecialCoin
{
	[SerializeField]
	private GameObject shockwaveVfxPrefab;

	[SerializeField]
	private AudioClip pulseActivateClip;

	[Header("Hitstop (Feel)")]
	[SerializeField]
	private float hitStopDuration;

	[SerializeField]
	private float hitStopTimeScale;

	[Header("Pulse Grow (Feel)")]
	[SerializeField]
	private float pulseGrowScale;

	[SerializeField]
	private float pulseGrowDuration;

	[SerializeField]
	private float pulseShrinkDuration;

	private float lifetimeElapsed;

	private float pulseTimer;

	private Vector3 baseScale;

	protected override void OnSpecialInitialized()
	{
	}

	public override List<float> GetMechanicState()
	{
		return null;
	}

	protected override void ApplyMechanicState(List<float> state)
	{
	}

	private void Update()
	{
	}

	private void PlayPulseSequence()
	{
	}

	private void EmitShockwave()
	{
	}
}
