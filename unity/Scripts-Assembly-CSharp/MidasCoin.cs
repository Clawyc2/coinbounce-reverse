using System.Collections.Generic;
using UnityEngine;

public class MidasCoin : SpecialCoin
{
	[SerializeField]
	private float perCoinUpgradeCooldown;

	[SerializeField]
	private GameObject coinLevelUpVfxPrefab;

	[SerializeField]
	private AudioClip levelUpClip;

	[Header("Self Bounce (Feel)")]
	[SerializeField]
	private float selfBounceScale;

	[SerializeField]
	private float selfBounceDuration;

	[Header("Impact (Feel)")]
	[Tooltip("Yukselen coin'in punch-scale siddeti (mevcut olcegin kati).")]
	[SerializeField]
	private float targetPunchScale;

	[SerializeField]
	private float targetPunchDuration;

	[SerializeField]
	private Color goldColor;

	[Tooltip("Yukselen coin uzerindeki altin flasin olcegi (dunya birimi).")]
	[SerializeField]
	private float flashSize;

	[SerializeField]
	private float ringRadius;

	[SerializeField]
	private float ringDuration;

	[Tooltip("Midas'tan yukselen coin'e cizilen isinin suresi.")]
	[SerializeField]
	private float beamDuration;

	[Tooltip("Coin'in ustunde yukari suzulen tier adi yazisi (GOLD!, PLATINUM! ...).")]
	[SerializeField]
	private bool showTierText;

	[Header("Hitstop / Shake / Audio (Feel)")]
	[SerializeField]
	private float impactHitStop;

	[SerializeField]
	private float hitStopTimeScale;

	[Tooltip("0 = kamera sarsintisi yok.")]
	[SerializeField]
	private float cameraShake;

	[SerializeField]
	private float cameraShakeDuration;

	[Tooltip("Bu sureden (sn) kisa aralikla yapilan yukseltmeler combo sayilir.")]
	[SerializeField]
	private float comboWindow;

	[Tooltip("Her combo adiminda SFX pitch artisi.")]
	[SerializeField]
	private float pitchPerCombo;

	[SerializeField]
	private int maxComboSteps;

	private readonly Dictionary<Coin, float> lastUpgradeTime;

	private int remainingTouches;

	private Vector3 baseScale;

	private float lastComboTime;

	private int comboCount;

	protected override Color AuraColor => default;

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

	protected override void OnCollisionEnter(Collision collision)
	{
	}

	private void PlayLevelUpFeedback(Coin otherCoin)
	{
	}

	private void PlayLevelUpSound()
	{
	}

	private void ShakeCamera()
	{
	}

	private void SpawnFlash(Vector3 pos)
	{
	}

	private void SpawnRing(Vector3 pos)
	{
	}

	private void SpawnBeam(Vector3 from, Vector3 to)
	{
	}
}
