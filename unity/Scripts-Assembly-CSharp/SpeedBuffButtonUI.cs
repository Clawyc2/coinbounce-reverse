using UnityEngine;
using UnityEngine.UI;

public class SpeedBuffButtonUI : MonoBehaviour
{
	[Tooltip("Butonun tum gorseli (kendisi degil - bu script'in oldugu GameObject hep aktif kalmali ki MarketController.SpeedBuffStateChanged event'ini dinlemeye devam edebilsin). Sahip olunmuyorsa gizlenir.")]
	[SerializeField]
	private GameObject root;

	[SerializeField]
	private Button button;

	[SerializeField]
	private GameObject onVisual;

	[SerializeField]
	private GameObject offVisual;

	private bool subscribed;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void TrySubscribe()
	{
	}

	private void OnSpeedBuffStateChanged(bool isActive)
	{
	}

	private void OnClicked()
	{
	}

	private void Refresh()
	{
	}
}
