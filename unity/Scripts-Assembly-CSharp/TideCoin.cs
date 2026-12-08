using UnityEngine;

public class TideCoin : SpecialCoin
{
	[Header("Ascension Feedback (Feel)")]
	[SerializeField]
	private GameObject coinLevelUpVfxPrefab;

	[SerializeField]
	private AudioClip ascensionClip;

	[Header("Hitstop (Feel)")]
	[SerializeField]
	private float hitStopDuration;

	[SerializeField]
	private float hitStopTimeScale;

	[Header("Ascension Wind-Up (Feel)")]
	[Tooltip("Ascension dalgasinin Tide'dan ciktigi anlasilsin diye zirvede yayilan shockwave (opsiyonel).")]
	[SerializeField]
	private GameObject shockwaveVfxPrefab;

	[SerializeField]
	private float windUpGrowScale;

	[SerializeField]
	private float windUpGrowDuration;

	private bool isAscending;

	protected override void OnPadPayout(BouncePad bouncePad, int income)
	{
	}

	private void PlayWindUpThenAscend()
	{
	}

	private void TriggerAscension()
	{
	}
}
