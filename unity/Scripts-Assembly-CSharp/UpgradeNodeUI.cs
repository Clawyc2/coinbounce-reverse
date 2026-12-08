using System;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeNodeUI : MonoBehaviour
{
	[Header("UI Elemanları")]
	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private Button button;

	[SerializeField]
	private Image bgImage;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private GameObject lockedOverlayObj;

	[Header("Durum Renk Ayarları")]
	[SerializeField]
	private Color unlockedBgColor;

	[SerializeField]
	private Color purchasableBgColor;

	private Action<UpgradeNodeUI> onClickCallback;

	public UpgradeNodeData Data { get; private set; }

	public string AutoId { get; private set; }

	public string RequiredNodeId { get; private set; }

	public RectTransform RectTr => null;

	private void Awake()
	{
	}

	public void Setup(UpgradeNodeData data, string autoId, string requiredNodeId, Action<UpgradeNodeUI> onClick)
	{
	}

	public void RefreshUI()
	{
	}

	private void OnClicked()
	{
	}
}
