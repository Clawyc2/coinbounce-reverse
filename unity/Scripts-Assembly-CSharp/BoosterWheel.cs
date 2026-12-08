using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BoosterWheel : MonoBehaviour
{
	public enum SpinDirection
	{
		Clockwise = 0,
		CounterClockwise = 1
	}

	[Header("Donus")]
	[SerializeField]
	private SpinDirection direction;

	[Tooltip("Derece / saniye. Sabit deger: tum seviyelerde bu prefab degeri kullanilir.")]
	[SerializeField]
	private float rotationSpeed;

	[Tooltip("Donus ekseni (local). Oyun Z'si sabit oldugu icin varsayilan Z.")]
	[SerializeField]
	private Vector3 localAxis;

	[Header("Firlatma")]
	[Tooltip("Coin'in carktan cikis hizi.")]
	[SerializeField]
	private float launchSpeed;

	[Tooltip("Teget yone eklenen dis (normal) bilesen orani. 0 = tam teget.")]
	[SerializeField]
	[Range(0f, 1f)]
	private float outwardBlend;

	[SerializeField]
	private float spinTorque;

	[Header("Hit Feedback")]
	[SerializeField]
	private GameObject hitVfxPrefab;

	[SerializeField]
	private AudioClip hitClip;

	[SerializeField]
	[Range(0f, 1f)]
	private float hitClipVolume;

	[SerializeField]
	private float hitCooldown;

	private Rigidbody body;

	private float lastHitTime;

	private float SignedSpeed => 0f;

	private void Awake()
	{
	}

	public void Configure(LevelObjectConfig config)
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void PlayHit(Vector3 point)
	{
	}
}
