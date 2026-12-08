using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeDetailPopupUI : MonoBehaviour
{
	[Header("UI Elemanları")]
	[SerializeField]
	private RectTransform popupPanelRect;

	[SerializeField]
	private CanvasGroup popupCanvasGroup;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI detailsText;

	[SerializeField]
	private TextMeshProUGUI costText;

	[SerializeField]
	private Button purchaseButton;

	[SerializeField]
	private AudioClip purchaseSound;

	[SerializeField]
	private GameObject purchaseButtonActiveBg;

	[SerializeField]
	private GameObject purchaseButtonInactiveBg;

	[SerializeField]
	private GameObject ownedLabelObj;

	[Header("Pozisyon Ayarları")]
	[SerializeField]
	private Vector2 positionOffset;

	private UpgradeNodeData currentNodeData;

	private string currentAutoId;

	private string currentRequiredNodeId;

	private Action onPurchaseSuccessCallback;

	public static UpgradeDetailPopupUI Instance { get; private set; }

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private bool IsPointerOverPopup()
	{
		return false;
	}

	public void OpenPopupAtWorldPosition(UpgradeNodeData data, string autoId, string requiredNodeId, Vector3 targetWorldPos, Action onPurchaseSuccess)
	{
	}

	private void OnPurchaseClicked()
	{
	}

	private static string GetTierSuffix(StatType stat, string autoId)
	{
		return null;
	}

	private static string ToRoman(int number)
	{
		return null;
	}

	public void ClosePopup()
	{
	}
}
