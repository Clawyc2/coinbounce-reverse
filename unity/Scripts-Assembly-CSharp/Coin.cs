using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Coin : MonoBehaviour
{
	public const int MaxTier = 10;

	public static readonly List<Coin> ActiveCoins;

	private bool isHeld;

	public int level;

	public int baseIncome;

	[Header("Gravity & Physics Settings")]
	public float baseGravityScale;

	public float fallGravityMultiplier;

	[Tooltip("Ic ice girmis coinlerin birbirinden ayrilirken alabilecegi en yuksek hiz (m/s). Unity varsayilani 10: ust uste binmis bir yigin (baglanti kopmasi/arka plan donusu vb.) bu hizla etrafa sacilir. Dusuk deger yigini yavasca acar. 0 = Unity varsayilani.")]
	public float maxDepenetrationVelocity;

	[Header("Trampoline Bounce Settings")]
	public float basePadBounceSpeed;

	public float maxPadBounceSpeed;

	public float speedIncreasePerBounce;

	public float wallBounceSpeed;

	public float minSpeed;

	[Header("Wall Bounce Limits")]
	[Tooltip("Pad olmayan yuzeylere (duvar vb.) carpinca coin'in normal (yuzeyden uzaklasan) hiz bilesenine uygulanan carpan. 1 = fizik motorunun sekmesi aynen kalir.")]
	[SerializeField]
	[Range(0f, 1f)]
	private float wallBounceDamping;

	[Tooltip("Duvar sekmesinden sonra coin'in cikabilecegi maksimum hiz.")]
	[SerializeField]
	private float maxWallBounceSpeed;

	[Tooltip("Duvara carpinca yuzeyden uzaklasan hizin ulasacagi minimum deger (m/s). Egimli duvarda kaymayi engeller; 0 = kapali.")]
	[SerializeField]
	private float minWallBounceAway;

	[Header("Resting On Pad")]
	[Tooltip("Coin pad uzerinde bu hizin altinda (m/s) temas halinde kalirsa 'durdu' sayilir ve pad'den tekrar firlatilir.")]
	[SerializeField]
	private float padRestSpeed;

	[Tooltip("Pad uzerinde durma suresi (sn) bunu asarsa OnCollisionEnter beklenmeden pad sekmesi tetiklenir.")]
	[SerializeField]
	private float padRestTime;

	private float padRestTimer;

	[Tooltip("Contact normal.y bu degerin altindaysa coin pad'in ALTINDA sayilir (-1 = tam altta).")]
	[SerializeField]
	private float underPadNormalY;

	[Tooltip("Coin pad'in altinda bu kadar saniye (net) temasta kalirsa makineye geri alinir. Temas kesilince sayac yavasca azalir, titreyen coin'de sifirlanmaz.")]
	[SerializeField]
	private float underPadLimit;

	private float underPadTimer;

	[Header("3D Spin / Visual Settings")]
	public float spinTorqueOnBounce;

	public float horizontalSpinFactor;

	public float maxAngularVelocity;

	public float angularDamping;

	[Header("Stuck Detection Settings")]
	[SerializeField]
	private bool enableStuckCheck;

	[SerializeField]
	private float stuckTimeThreshold;

	[Tooltip("Coin bu mesafeden (dünya birimi) fazla uzaklaşmadan stuckTimeThreshold dolarsa takılı sayılır. Hızdan bağımsız: titreşen (jitter) coin de yakalanır.")]
	[SerializeField]
	private float stuckRadius;

	[Tooltip("stuckTimeThreshold dolunca coin once makineye gonderilmez, bu hizda (VelocityChange) yukari/yan rastgele bir yone durtulur. Ust uste binmis coin yiginlarinda alttakilerin 'bedava yeni coin' gibi yeniden dogmasini onler.")]
	[SerializeField]
	private float stuckNudgeSpeed;

	[Tooltip("Durtmeye ragmen coin bu kadar saniye (toplam) yerinden oynamazsa makineye geri gonderilir.")]
	[SerializeField]
	private float stuckRespawnTime;

	private float stuckTimer;

	private int stuckNudgeCount;

	private Vector3 stuckAnchor;

	private bool hasStuckAnchor;

	[Header("Pile Loosening (Yigin Gevsetme)")]
	[Tooltip("Acik ise: yavas giden ve baska coin'lerle temas halindeki coin kisa araliklarla yukari agirlikli durtulur. Coin yiginlarinda ustteki coin'ler pad'e hic carpmadigi icin takili kaliyordu.")]
	[SerializeField]
	private bool enablePileLoosening;

	[Tooltip("Coin bu hizin (m/s) altindaysa 'yavas' sayilir.")]
	[SerializeField]
	private float pileLooseSpeed;

	[Tooltip("Yavas + coin temasi bu sure (sn) surerse bir durtme uygulanir.")]
	[SerializeField]
	private float pileLooseInterval;

	[Tooltip("Durtme gucu (VelocityChange, m/s).")]
	[SerializeField]
	private float pileLooseNudgeSpeed;

	[Tooltip("Durtmenin yatay rastgelelik miktari (0 = tam yukari, 1 = genis yelpaze).")]
	[SerializeField]
	[Range(0f, 1f)]
	private float pileLooseSideways;

	[Header("Crowd Dispersal (Yogun Yigini Dagitma)")]
	[Tooltip("Acik ise: coin'in cevresinde (crowdRadius) crowdThreshold kadar ya da fazla coin varsa coin yigin merkezinden DISARI dogru itilir, yigin dagilir. Sayim hizdan bagimsiz, kendi araliginda (crowdScanInterval) yapilir.")]
	[SerializeField]
	private bool enableCrowdDispersal;

	[SerializeField]
	private int crowdThreshold;

	[SerializeField]
	private float crowdRadius;

	[Tooltip("Komsu sayimi araligi (sn). Her coin rastgele fazla baslar, hepsi ayni karede sorgu yapmaz.")]
	[SerializeField]
	private float crowdScanInterval;

	[Tooltip("Bu hizin (m/s) ustundeki coin zaten hareket ediyor sayilir, sayim/itme yapilmaz.")]
	[SerializeField]
	private float crowdMaxSpeed;

	[Tooltip("Dagitma itmesi (VelocityChange, m/s); komsu sayisi arttikca 2 kata kadar artar.")]
	[SerializeField]
	private float crowdDisperseSpeed;

	[Tooltip("Coin bu kadar saniye (net) yogun yiginin icinde kalip dagilamazsa makineye geri gonderilir (son care). 0 = kapali.")]
	[SerializeField]
	private float crowdRespawnTime;

	private float crowdScanTimer;

	private float crowdedTime;

	private float pileLooseTimer;

	private float lastCoinContactTime;

	private static readonly Collider[] crowdBuffer;

	[Header("Payout Cooldown")]
	[SerializeField]
	private float payoutCooldown;

	private float lastPayoutTime;

	private float currentPadSpeed;

	protected Rigidbody rb;

	[SerializeField]
	private AudioClip bounceHitClip;

	[Header("Coin Data Configurations")]
	[SerializeField]
	private GameObject[] coinModels;

	[SerializeField]
	private Gradient[] trailColors;

	[SerializeField]
	private TrailRenderer trailRenderer;

	[Header("Gölge Ayarları")]
	[SerializeField]
	private Transform shadowTransform;

	[SerializeField]
	private Vector3 shadowOffset;

	[Header("Producer Spawn Force")]
	[SerializeField]
	private bool overrideSpawnForce;

	[SerializeField]
	private Vector3 spawnForceOverride;

	[Header("Machine Contact Guard")]
	[Tooltip("Makineden yeni cikan coin'in kendi makinesine surtunmesi sayilmasin diye, OnRespawn'dan sonra bu sure (sn) temas yok sayilir.")]
	[SerializeField]
	private float machineHitGrace;

	[Tooltip("Makineye temas halinde coin bu hizin (m/s) altindaysa 'takildi' sayilir.")]
	[SerializeField]
	private float machineStuckSpeed;

	[Tooltip("Makine uzerinde takili (yavas) temas bu sureyi (sn) asarsa coin makineye geri alinir.")]
	[SerializeField]
	private float machineStayLimit;

	private float machineStayTime;

	private float lastRespawnTime;

	public GameObject[] CoinModels => null;

	public bool isInProducer { get; private set; }

	public bool isMerging { get; private set; }

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void SetHeld(bool held)
	{
	}

	public void UpdateShadow()
	{
	}

	public void SetTrailAllowed(bool allowed)
	{
	}

	public void SetInProducerState(bool inProducer)
	{
	}

	public bool TryGetPhysicsSnapshot(out Vector3 position, out Vector3 velocity, out Vector3 angularVelocity, out float padSpeed)
	{
		position = default;
		velocity = default;
		angularVelocity = default;
		padSpeed = default;
		return false;
	}

	public void RestorePhysicsSnapshot(Vector3 velocity, Vector3 angularVelocity, float padSpeed)
	{
	}

	private void ResetStuckTracking()
	{
	}

	public void SetMergingState(bool merging)
	{
	}

	private void Awake()
	{
	}

	public virtual void OnRespawn()
	{
	}

	public Vector3 GetSpawnForce(Vector3 baseForce)
	{
		return default;
	}

	public void ResetRotation()
	{
	}

	protected virtual void FixedUpdate()
	{
	}

	private void LoosenPileIfCrowded()
	{
	}

	private void DisperseIfCrowded()
	{
	}

	private void CheckIfStuck()
	{
	}

	private void NudgeStuckCoin()
	{
	}

	public virtual int GetIncome()
	{
		return 0;
	}

	protected int CalculateIncomeForLevel(int lvl)
	{
		return 0;
	}

	public void SetLevel(int newLevel)
	{
	}

	private bool IsMachineContact(Collision collision)
	{
		return false;
	}

	private void SendBackToMachine()
	{
	}

	private void OnCollisionStay(Collision collision)
	{
	}

	private void OnCollisionExit(Collision collision)
	{
	}

	private void TryPadRestBounce(Collision collision)
	{
	}

	protected virtual void OnCollisionEnter(Collision collision)
	{
	}

	private void DampWallBounce(Vector3 normal)
	{
	}

	private void HandlePadHit(Collision collision, ContactPoint contact, Vector3 reflectDirection)
	{
	}

	private void SpinCoinOnBounce()
	{
	}

	public void ResetToSpawn(Vector3 spawnPosition, Vector3 initialImpulse)
	{
	}

	protected virtual void OnPadPayout(BouncePad bouncePad, int income)
	{
	}

	public void PlayIncomeSound()
	{
	}

	private void OnTriggerEnter(Collider collision)
	{
	}
}
