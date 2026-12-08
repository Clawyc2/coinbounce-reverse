using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class BargainMachineVisual : MachineVisual
{
	[Header("Coin Spawn (Sadece Force)")]
	[SerializeField]
	private Transform spawnPoint;

	[SerializeField]
	private Vector3 releaseForce;

	[Header("Gorsel Punch")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	[Header("Roll Gorsel Feedback (2 Piston - Carpisma)")]
	[Tooltip("Modeldeki sol piston. Roll BASARILI olursa biraz SOLA cekilir, sonra ana pozisyonuna donup carpar. Roll BASARISIZ olursa HICBIR SEY olmaz.")]
	[SerializeField]
	private Transform pistonA;

	[Tooltip("Modeldeki sag piston. Roll BASARILI olursa biraz SAGA cekilir, sonra ana pozisyonuna donup carpar.")]
	[SerializeField]
	private Transform pistonB;

	[SerializeField]
	private float pullBackDistance;

	[SerializeField]
	private float pullBackDuration;

	[Tooltip("Ana pozisyona geri donup carpma suresi - 'gercekten hizli carpiyor' hissi icin KISA tutulmali.")]
	[SerializeField]
	private float slamDuration;

	[SerializeField]
	private Ease pullBackEase;

	[SerializeField]
	private Ease slamEase;

	[Tooltip("Sahnede zaten duran particle - pistonlar carpinca (ana pozisyona ulasinca) sadece Play() edilir.")]
	[SerializeField]
	private ParticleSystem collisionParticle;

	[Header("Roll SFX")]
	[Tooltip("Roll atilirken (sonuc belirmeden once) calan ses.")]
	[SerializeField]
	private AudioClip rollSFX;

	[Tooltip("Pistonlar carpinca (roll basarili oldugunda) calan ses.")]
	[SerializeField]
	private AudioClip rollWinSFX;

	private Vector3 pistonARestLocalPosition;

	private Vector3 pistonBRestLocalPosition;

	private bool freeMergePending;

	private void Awake()
	{
	}

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}

	public override void OnFlagMachineActivated(MachineCardData data, int levelIndex, bool savedFlag, bool isFreshActivation)
	{
	}

	public override bool CaptureFlagState()
	{
		return false;
	}

	public override bool HasPendingFreeMerge()
	{
		return false;
	}

	public override void ConsumeFreeMerge()
	{
	}

	public override void OnMergePerformed(MachineCardData data, int levelIndex)
	{
	}

	private void PlayCollisionAnimation()
	{
	}

	private void PlayCollisionParticle()
	{
	}

	private void ResetPistonPositions()
	{
	}

	private RigidbodyInterpolation PositionCoinAtSpawnPoint(Coin coin)
	{
		return RigidbodyInterpolation.None;
	}

	private void ApplyReleaseForce(Coin coin, RigidbodyInterpolation originalInterpolation)
	{
	}

	private void PlaySpawnJuice()
	{
	}

	private static float GetListValue(List<float> list, int idx, float fallback)
	{
		return 0f;
	}
}
