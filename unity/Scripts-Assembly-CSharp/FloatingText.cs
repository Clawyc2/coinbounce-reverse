using DG.Tweening;
using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
	[SerializeField]
	private TextMeshPro textMesh;

	[Header("Animation Settings")]
	[SerializeField]
	private float moveDistance;

	[SerializeField]
	private float duration;

	[SerializeField]
	private Ease moveEase;

	private Color originalColor;

	private Sequence animationSequence;

	private Vector3 baseScale;

	private bool baseScaleCaptured;

	private void Awake()
	{
	}

	private void CaptureBaseScale()
	{
	}

	public void Setup(string text, Vector3 spawnPosition)
	{
	}

	public void Setup(string text, Vector3 spawnPosition, Color color, float scale, float rise, float life)
	{
	}

	private void OnDestroy()
	{
	}
}
