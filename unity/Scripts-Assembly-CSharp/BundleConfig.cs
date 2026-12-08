using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BundleConfig
{
	public BundleType bundleType;

	[Header("IAP")]
	[Tooltip("Store'dan gerçek lokalize fiyat gelene kadar placeholder olarak kullanılır.")]
	public string priceText;

	[Tooltip("Bu bundle'ın eşleneceği store ürün id'si (Mobsmile.IAP.IapProduct, NonConsumable).")]
	public string iapProductId;

	[Header("Ödüller")]
	[Tooltip("Bu bundle satın alındığında RewardManager üzerinden verilecek ödüller (makine/özel coin/pad kartları, gem vb.).")]
	public List<RewardItem> rewards;
}
