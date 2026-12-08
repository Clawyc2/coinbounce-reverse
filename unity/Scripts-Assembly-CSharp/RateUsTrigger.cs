using UnityEngine;

public class RateUsTrigger : MonoBehaviour
{
	[Header("Tetikleme")]
	[Tooltip("Popup'in cikacagi stage index'i (0 = Level 1).")]
	[SerializeField]
	private int triggerStageIndex;

	[Range(0.01f, 1f)]
	[Tooltip("Stage hedefinin bu orani doldugunda popup tetiklenir.")]
	[SerializeField]
	private float triggerProgress;

	private bool _pendingShow;

	public static RateUsTrigger Instance { get; private set; }

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void NotifyStageProgress(int stageIndex, long earned, long goal)
	{
	}

	private void Update()
	{
	}

	private bool CanOpenNow()
	{
		return false;
	}
}
