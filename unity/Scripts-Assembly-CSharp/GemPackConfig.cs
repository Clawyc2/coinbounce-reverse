using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GemPackConfig
{
	public GemPackType packType;

	[Header("Görsel & Ödül")]
	[Tooltip("Sadece mağaza butonundaki metni doldurmak için kullanılır; asıl verilen ödül 'rewards' listesinden (ya da Remote Config'ten) gelir.")]
	public long gemAmount;

	[Header("IAP")]
	[Tooltip("Mağazada gösterilecek fiyat metni. Store'dan gerçek lokalize fiyat gelene kadar placeholder olarak kullanılır.")]
	public string priceText;

	[Tooltip("Bu paketin eşleneceği store ürün id'si (Mobsmile.IAP.IapProduct).")]
	public string iapProductId;

	[Header("Ödül (Yerel / Fallback)")]
	[Tooltip("Bu paket satın alındığında verilecek ödüller. Remote Config'teki tek 'Market_Gem_Configs' parametresinde bu packType için bir liste varsa o kullanılır, yoksa bu yerel liste (fallback) kullanılır - bkz. MarketController.ResolveRewards.")]
	public List<RewardItem> rewards;
}
