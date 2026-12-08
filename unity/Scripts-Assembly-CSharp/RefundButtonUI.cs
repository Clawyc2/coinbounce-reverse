using Mobsmile.IAP;
using UnityEngine;
using UnityEngine.UI;

public sealed class RefundButtonUI : MonoBehaviour
{
	[SerializeField]
	private IapChannel _channel;

	[SerializeField]
	private IapProduct _product;

	[SerializeField]
	private Button _button;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnClicked()
	{
	}

	private void SimulateRefund()
	{
	}
}
