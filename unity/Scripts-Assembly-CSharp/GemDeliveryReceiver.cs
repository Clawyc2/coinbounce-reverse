using Mobsmile.Inventory;
using UnityEngine;

public sealed class GemDeliveryReceiver : MonoBehaviour
{
	[SerializeField]
	private ItemDefinition _gemItem;

	[SerializeField]
	private IapChannel _channel;

	public ItemDefinition Item => null;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDelivered(IapDelivery delivery)
	{
	}
}
