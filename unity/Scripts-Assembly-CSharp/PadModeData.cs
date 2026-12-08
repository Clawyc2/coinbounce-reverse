using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPadMode", menuName = "Cards/Pad Mode Data")]
public class PadModeData : BaseCardData
{
	public PadModeType modeType;

	[Header("Pad Görselleri")]
	[Tooltip("5 pad prefabına karşılık gelen mesh'ler. Liste index'i, BouncePad üzerindeki padIndex ile eşleşir.")]
	public List<Mesh> padMeshes;

	[Header("Buff Görseli (o an gerçekten bonuslu olan pad için - Golden/Blessed/Surged)")]
	[Tooltip("Pad'in rim/emission glow rengi ve spawn edilecek particle VFX'in tint referansı.")]
	public Color buffColor;

	[Tooltip("Bonuslu pad'in üzerinde loop'lanacak particle prefabı (orn. Epic Toon FX/Interactive/Zone/BasicZoneYellow).")]
	public GameObject buffVfxPrefab;

	[Header("Crown - Güç Transferi VFX (golden pad değişince eskisinden yenisine gider)")]
	[Tooltip("Golden pad degistiginde eski pad'den yeni pad'e dogru arc (sinüs) yörüngesiyle uçan particle.")]
	public GameObject crownTransferVfxPrefab;

	public float crownTransferDuration;

	[Tooltip("Yörüngenin en yüksek noktasındaki sapma miktarı (eksen, iki pad'in göreli konumuna göre otomatik seçilir).")]
	public float crownTransferArcHeight;

	[Tooltip("Transfer particle'ı hedef pad'e ulaştığında çalınacak SFX.")]
	public AudioClip crownTransferArrivalClip;

	[Header("Fresh - Blessed SFX")]
	[Tooltip("Bir pad Blessed olduğu anda (Add Pad veya Enhance Pads ile) çalınacak SFX.")]
	public AudioClip freshBlessedClip;

	[Header("Seviyeye Göre Değişen Parametreler")]
	public List<float> multiplierK;

	public List<float> intervalT;

	public List<int> hitLimitN;

	public List<float> discountD;

	public List<float> maxDiscountM;

	public List<float> chanceX;

	public override string GetFormattedDescription(int level, bool includeNextLevel = true)
	{
		return null;
	}

	public string GetNextLevelBonusDescription(int currentLevel)
	{
		return null;
	}

	public string GetUpcomingChangeDescription(int currentLevel, out int changeLevel)
	{
		changeLevel = default;
		return null;
	}

	private string BuildLevelChangeDescription(int currentLevel, int targetLevel)
	{
		return null;
	}

	public void ApplyRemoteAbilityOverride(PadAbilityRemoteEntry remote)
	{
	}
}
