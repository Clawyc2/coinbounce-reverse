using UnityEngine;
using UnityEngine.UI;

public class RewardBonusSliderUI : MonoBehaviour
{
	[SerializeField]
	private GameObject root;

	[SerializeField]
	private Image fillImage;

	[Header("Aktiflesme Animasyonu")]
	[SerializeField]
	private float popScaleMultiplier;

	[SerializeField]
	private float popDuration;

	private Vector3 baseScale;

	private void EnsureBaseScale()
	{
	}

	public void SetActive(bool active)
	{
	}

	public void SetProgress(float normalized01)
	{
	}

	private void PlayActivationPop()
	{
	}
}
