using UnityEngine;

public class CoinVisualsManager : MonoBehaviour
{
	public enum Quality
	{
		Full = 0,
		NoTrails = 1,
		Minimal = 2
	}

	[Header("Kalite Esikleri (aktif coin sayisi)")]
	[Tooltip("Bu sayiyi asinca trail'ler kapanir.")]
	[SerializeField]
	private int trailOffCount;

	[Tooltip("Bu sayiyi asinca golgeler de her frame'in yarisinda guncellenir.")]
	[SerializeField]
	private int shadowHalfRateCount;

	[Tooltip("Seviyeden cikis: esigin bu orani kadar altina inince (titresimi onler).")]
	[SerializeField]
	[Range(0.5f, 1f)]
	private float hysteresis;

	public static CoinVisualsManager Instance { get; private set; }

	public static Quality CurrentQuality { get; private set; }

	public static bool TrailsAllowed => false;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdateQuality(int count)
	{
	}

	private void ApplyTrailState()
	{
	}
}
