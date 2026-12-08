using UnityEngine;

public class UISpinner : MonoBehaviour
{
	[Tooltip("Saniyede derece. Pozitif = saat yonunun tersi, negatif = saat yonu.")]
	[SerializeField]
	private float degreesPerSecond;

	[Tooltip("Acik: belirli adimlarla (klasik 'tik tik' loading) doner. 0 = puruzsuz donus.")]
	[SerializeField]
	[Min(0f)]
	private int steps;

	private RectTransform rectTransform;

	private float angle;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void Apply()
	{
	}
}
