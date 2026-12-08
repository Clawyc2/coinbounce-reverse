using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class NormalMachineVisual : MachineVisual
{
	[Header("Coin Uretimi (eski CoinProducer ile ayni mantik)")]
	[SerializeField]
	private Transform spawnStartPoint;

	[SerializeField]
	private Transform spawnEndPoint;

	[SerializeField]
	private float moveDuration;

	[SerializeField]
	private Ease moveEase;

	[SerializeField]
	private Vector3 releaseForce;

	[SerializeField]
	private bool rotateToEndPoint;

	[Header("Gorsel Punch")]
	[Tooltip("CoinProducer'daki producerVisual gibi - spawn aninda kisa bir punch-scale oynar.")]
	[SerializeField]
	private Transform visualToPunch;

	[SerializeField]
	private float punchAmount;

	public override Vector3 GetSpawnOrigin()
	{
		return default;
	}

	public override UniTask ProduceCoinAsync(Coin coin, CancellationToken cancellationToken)
	{
		return default;
	}
}
